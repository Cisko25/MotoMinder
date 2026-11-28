using MotoMinder.Models;
#if WINDOWS
using Microsoft.Toolkit.Uwp.Notifications;
#else
using Plugin.LocalNotification;
#endif

namespace MotoMinder.Services;

public class NotificationService
{
    private readonly MotoMinderDatabase _db;
    private readonly ScheduleService _schedule;

    private const int ReminderHour = 9;
    private const int AdvanceWarningDays = 7;
    private const int ScheduleWindowDays = 30;

    private const string EnabledPrefKey = "notifications_enabled";

    public NotificationService(MotoMinderDatabase db, ScheduleService schedule)
    {
        _db = db;
        _schedule = schedule;
    }

    public bool IsEnabled
    {
        get => Preferences.Get(EnabledPrefKey, true);
        set
        {
            Preferences.Set(EnabledPrefKey, value);
            if (!value)
                CancelAll();
        }
    }

    public async Task<bool> RequestPermissionAsync()
    {
#if WINDOWS
        await Task.CompletedTask;
        return true;
#else
        if (await LocalNotificationCenter.Current.AreNotificationsEnabled())
            return true;

        return await LocalNotificationCenter.Current.RequestNotificationPermission();
#endif
    }

    /// <summary>
    /// Sends an immediate notification when a new motorcycle is added to the garage.
    /// </summary>
    public async Task NotifyBikeAddedAsync(Motorcycle bike)
    {
        if (!IsEnabled)
            return;

        try
        {
            await RequestPermissionAsync();

            var title = "\ud83c\udfcd\ufe0f New Motorcycle Added!";
            var description = $"{bike.DisplayName} ({bike.Year}) is ready in your garage. Maintenance schedule is active!";

#if WINDOWS
            var content = new ToastContentBuilder()
                .AddText(title)
                .AddText(description)
                .GetToastContent();
            ToastNotificationManagerCompat.CreateToastNotifier().Show(new Windows.UI.Notifications.ToastNotification(content.GetXml()));
#else
            var notification = new NotificationRequest
            {
                NotificationId = 99999,
                Title = title,
                Description = description,
                CategoryType = NotificationCategoryType.Event,
                Android = new Plugin.LocalNotification.AndroidOption.AndroidOptions
                {
                    Priority = Plugin.LocalNotification.AndroidOption.AndroidPriority.High,
                    AutoCancel = true
                }
            };
            await LocalNotificationCenter.Current.Show(notification);
#endif
        }
        catch
        {
        }
    }

    /// <summary>
    /// Sends an immediate notification when a motorcycle is deleted from the garage.
    /// </summary>
    public async Task NotifyBikeDeletedAsync(Motorcycle bike)
    {
        if (!IsEnabled)
            return;

        try
        {
            await RequestPermissionAsync();

            var title = "\ud83d\uddd1\ufe0f Motorcycle Removed";
            var description = $"{bike.DisplayName} ({bike.Year}) and its maintenance schedule were removed from your garage.";

#if WINDOWS
            var content = new ToastContentBuilder()
                .AddText(title)
                .AddText(description)
                .GetToastContent();
            ToastNotificationManagerCompat.CreateToastNotifier().Show(new Windows.UI.Notifications.ToastNotification(content.GetXml()));
#else
            var notification = new NotificationRequest
            {
                NotificationId = 99998,
                Title = title,
                Description = description,
                CategoryType = NotificationCategoryType.Event,
                Android = new Plugin.LocalNotification.AndroidOption.AndroidOptions
                {
                    Priority = Plugin.LocalNotification.AndroidOption.AndroidPriority.High,
                    AutoCancel = true
                }
            };
            await LocalNotificationCenter.Current.Show(notification);
#endif
        }
        catch
        {
        }
    }

    /// <summary>
    /// Cancels all pending notifications and reschedules based on current maintenance state.
    /// </summary>
    public async Task RescheduleAllAsync()
    {
        if (!IsEnabled)
            return;

        CancelAll();

        var bikes = await _db.GetMotorcyclesAsync();
        if (bikes.Count == 0)
            return;

        var notificationId = 1000;

        foreach (var bike in bikes)
        {
            var items = await _schedule.BuildScheduleAsync(bike);
            var overdueItems = items.Where(i => i.Status == ServiceStatus.Overdue).ToList();
            var dueSoonItems = items.Where(i => i.Status == ServiceStatus.DueSoon).ToList();

            if (overdueItems.Count > 0 || dueSoonItems.Count > 0)
                ScheduleBikeSummary(bike, overdueItems.Count, dueSoonItems.Count, ref notificationId);

            ScheduleDateBasedAlerts(bike, items, ref notificationId);
        }
    }

    private void CancelAll()
    {
#if WINDOWS
        ToastNotificationManagerCompat.History.Clear();
#else
        // Cancel only scheduled reminder IDs (1000..1200)
        // Do NOT call CancelAll(), which wipes active drawer notifications like "New Motorcycle Added"
        for (int i = 1000; i < 1200; i++)
        {
            LocalNotificationCenter.Current.Cancel(i);
        }
#endif
    }

    private void ScheduleBikeSummary(Motorcycle bike, int overdueCount, int dueSoonCount, ref int notificationId)
    {
        var tomorrow9am = DateTime.Today.AddDays(1).AddHours(ReminderHour);

        string description;
        if (overdueCount > 0 && dueSoonCount > 0)
            description = $"{overdueCount} overdue and {dueSoonCount} due soon \u2014 open MotoMinder to review.";
        else if (overdueCount > 0)
            description = $"{overdueCount} service {(overdueCount == 1 ? "item is" : "items are")} overdue \u2014 don\u2019t put it off!";
        else
            description = $"{dueSoonCount} service {(dueSoonCount == 1 ? "item is" : "items are")} due soon \u2014 plan ahead.";

        var title = $"\ud83d\udee0\ufe0f {bike.DisplayName}";

#if WINDOWS
        ScheduleWindowsToast(title, description, tomorrow9am, $"bike-summary-{notificationId++}");
#else
        var notification = new NotificationRequest
        {
            NotificationId = notificationId++,
            Title = title,
            Description = description,
            CategoryType = NotificationCategoryType.Reminder,
            Schedule = new NotificationRequestSchedule { NotifyTime = tomorrow9am }
        };
        LocalNotificationCenter.Current.Show(notification);
#endif
    }

    private void ScheduleDateBasedAlerts(Motorcycle bike, List<ScheduleItem> items, ref int notificationId)
    {
        var now = DateTime.Now;
        var windowEnd = DateTime.Today.AddDays(ScheduleWindowDays);

        foreach (var item in items)
        {
            if (!item.NextDueOn.HasValue)
                continue;

            var dueDate = item.NextDueOn.Value;
            if (dueDate <= DateTime.Today || dueDate > windowEnd)
                continue;

            var warningDate = dueDate.AddDays(-AdvanceWarningDays).AddHours(ReminderHour);
            if (warningDate > now)
            {
                var title = $"\ud83d\udcc5 {item.Title} \u2014 {bike.DisplayName}";
                var desc = $"Due on {dueDate:MMM dd, yyyy}. Schedule your service.";

#if WINDOWS
                ScheduleWindowsToast(title, desc, warningDate, $"advance-{notificationId++}");
#else
                var warning = new NotificationRequest
                {
                    NotificationId = notificationId++,
                    Title = title,
                    Description = desc,
                    CategoryType = NotificationCategoryType.Reminder,
                    Schedule = new NotificationRequestSchedule { NotifyTime = warningDate }
                };
                LocalNotificationCenter.Current.Show(warning);
#endif
            }

            var dueDateNotify = dueDate.AddHours(ReminderHour);
            if (dueDateNotify > now)
            {
                var title = $"\u26a0\ufe0f {item.Title} due today \u2014 {bike.DisplayName}";
                var desc = "This service is due today. Tap to view details.";

#if WINDOWS
                ScheduleWindowsToast(title, desc, dueDateNotify, $"dueday-{notificationId++}");
#else
                var dueNotification = new NotificationRequest
                {
                    NotificationId = notificationId++,
                    Title = title,
                    Description = desc,
                    CategoryType = NotificationCategoryType.Reminder,
                    Schedule = new NotificationRequestSchedule { NotifyTime = dueDateNotify }
                };
                LocalNotificationCenter.Current.Show(dueNotification);
#endif
            }
        }
    }

#if WINDOWS
    private static void ScheduleWindowsToast(string title, string description, DateTime deliveryTime, string tag)
    {
        var content = new ToastContentBuilder()
            .AddText(title)
            .AddText(description)
            .GetToastContent();

        var scheduled = new Windows.UI.Notifications.ScheduledToastNotification(content.GetXml(), new DateTimeOffset(deliveryTime))
        {
            Tag = tag.Length > 16 ? tag[..16] : tag
        };

        ToastNotificationManagerCompat.CreateToastNotifier().AddToSchedule(scheduled);
    }
#endif
}
