using MotoMinder.Models;
using SQLite;

namespace MotoMinder.Services;

public class MotoMinderDatabase
{
    private SQLiteAsyncConnection? _connection;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, "motominder.db3");

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null) return _connection;

        _connection = new SQLiteAsyncConnection(DatabasePath, Flags);
        await _connection.CreateTableAsync<Motorcycle>();
        await _connection.CreateTableAsync<ServiceLog>();
        await _connection.CreateTableAsync<CustomReminder>();
        await _connection.CreateTableAsync<ServiceManual>();
        return _connection;
    }

    public async Task<List<Motorcycle>> GetMotorcyclesAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Motorcycle>().OrderByDescending(m => m.Id).ToListAsync();
    }

    public async Task<Motorcycle?> GetMotorcycleAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Motorcycle>().Where(m => m.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveMotorcycleAsync(Motorcycle bike)
    {
        var db = await GetConnectionAsync();
        if (bike.Id == 0) return await db.InsertAsync(bike);
        return await db.UpdateAsync(bike);
    }

    public async Task<int> DeleteMotorcycleAsync(Motorcycle bike)
    {
        var db = await GetConnectionAsync();
        await db.Table<ServiceLog>().DeleteAsync(l => l.MotorcycleId == bike.Id);
        await db.Table<CustomReminder>().DeleteAsync(r => r.MotorcycleId == bike.Id);
        await db.Table<ServiceManual>().DeleteAsync(m => m.MotorcycleId == bike.Id);
        return await db.DeleteAsync(bike);
    }

    public async Task<List<ServiceManual>> GetManualsAsync(int motorcycleId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ServiceManual>()
            .Where(m => m.MotorcycleId == motorcycleId)
            .OrderBy(m => m.Kind)
            .ToListAsync();
    }

    public async Task<ServiceManual?> GetManualAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ServiceManual>().Where(m => m.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveManualAsync(ServiceManual manual)
    {
        var db = await GetConnectionAsync();
        if (manual.Id == 0) return await db.InsertAsync(manual);
        return await db.UpdateAsync(manual);
    }

    public async Task<int> DeleteManualAsync(ServiceManual manual)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(manual);
    }

    public async Task<List<ServiceLog>> GetServiceLogsAsync(int motorcycleId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ServiceLog>()
            .Where(l => l.MotorcycleId == motorcycleId)
            .OrderByDescending(l => l.PerformedOn)
            .ToListAsync();
    }

    public async Task<int> SaveServiceLogAsync(ServiceLog log)
    {
        var db = await GetConnectionAsync();
        if (log.Id == 0) return await db.InsertAsync(log);
        return await db.UpdateAsync(log);
    }

    public async Task<int> DeleteServiceLogAsync(ServiceLog log)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(log);
    }

    public async Task<List<CustomReminder>> GetCustomRemindersAsync(int motorcycleId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<CustomReminder>()
            .Where(r => r.MotorcycleId == motorcycleId)
            .ToListAsync();
    }

    public async Task<int> SaveCustomReminderAsync(CustomReminder reminder)
    {
        var db = await GetConnectionAsync();
        if (reminder.Id == 0) return await db.InsertAsync(reminder);
        return await db.UpdateAsync(reminder);
    }

    public async Task<int> DeleteCustomReminderAsync(CustomReminder reminder)
    {
        var db = await GetConnectionAsync();
        await db.Table<ServiceLog>()
            .DeleteAsync(l => l.CustomReminderId == reminder.Id);
        return await db.DeleteAsync(reminder);
    }
}
