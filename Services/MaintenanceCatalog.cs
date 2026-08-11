using MotoMinder.Models;

namespace MotoMinder.Services;

/// <summary>
/// Curated maintenance intervals derived from typical OEM service manuals.
/// Values reflect published intervals for common markets; always cross-check
/// with the exact service manual for the specific model year and region.
/// </summary>
public static class MaintenanceCatalog
{
    public static IReadOnlyList<string> Brands { get; } = new[]
    {
        "Honda", "Yamaha", "Kawasaki", "Suzuki",
        "KTM", "BMW", "Ducati", "Royal Enfield",
        "Triumph", "Aprilia", "Harley-Davidson",
        "Vespa", "Piaggio",
        "TVS", "Bajaj", "Hero",
        "CFMoto", "Zontes", "Benelli", "QJMotor", "Lifan",
        "Zero", "LiveWire", "Energica",
        "Can-Am",
        "Other / Custom"
    };

    public static IReadOnlyList<BikeCategory> Categories { get; } =
        Enum.GetValues<BikeCategory>();

    public static IReadOnlyList<string> DriveTypes { get; } = new[]
    {
        "Chain", "Belt", "Shaft", "CVT (scooter)", "Direct drive"
    };

    private static readonly IReadOnlyDictionary<string, string[]> ModelsByBrand =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Honda"] = new[]
            {
                "CBR150R", "CBR250RR", "CBR500R", "CBR650R", "CBR1000RR-R Fireblade",
                "CB150R", "CB300R", "CB500F", "CB650R", "CB1000R",
                "CB500X", "NC750X", "Africa Twin CRF1100L",
                "Rebel 300", "Rebel 500", "Rebel 1100",
                "Gold Wing", "NT1100",
                "PCX 160", "ADV 160", "Click 160", "Vario 160", "Beat", "Wave 110",
                "XR150L", "CRF250L", "CRF300L", "CRF300 Rally",
                "CRF250R", "CRF450R",
                "Grom (MSX125)", "Monkey 125", "Super Cub C125"
            },
            ["Yamaha"] = new[]
            {
                "MT-03", "MT-07", "MT-09", "MT-10",
                "YZF-R3", "YZF-R7", "YZF-R15", "YZF-R125", "YZF-R1",
                "XSR700", "XSR900",
                "Tenere 700", "Tracer 9 GT", "Super Tenere 1200",
                "FJR1300",
                "NMAX 155", "Aerox 155", "Sniper 155", "Mio i 125", "Mio Sporty",
                "WR155R", "XT250", "TW200",
                "YZ125", "YZ250F", "YZ450F", "WR250F"
            },
            ["Kawasaki"] = new[]
            {
                "Ninja 400", "Ninja 650", "Ninja ZX-4RR", "Ninja ZX-6R", "Ninja ZX-10R", "Ninja H2",
                "Z400", "Z650", "Z650RS", "Z900", "Z900RS", "Z H2",
                "Versys 650", "Versys-X 300", "Versys 1000",
                "Concours 14",
                "KLX150", "KLX230", "KLX300", "W175", "W800", "Eliminator 500",
                "KX250", "KX450"
            },
            ["Suzuki"] = new[]
            {
                "GSX-R150", "GSX-S150", "GSX-8S", "GSX-8R", "GSX-R600", "GSX-R750", "GSX-R1000",
                "V-Strom 650", "V-Strom 800DE", "V-Strom 1050",
                "SV650", "Raider R150 Fi", "Address 125", "Burgman Street", "Skydrive Sport",
                "DR-Z400S", "DR200S",
                "RM-Z250", "RM-Z450"
            },
            ["KTM"] = new[]
            {
                "125 Duke", "200 Duke", "250 Duke", "390 Duke", "790 Duke", "890 Duke", "1290 Super Duke",
                "RC 200", "RC 390",
                "390 Adventure", "890 Adventure", "1290 Super Adventure",
                "250 EXC-F", "350 EXC-F", "450 EXC-F", "250 SX-F", "450 SX-F"
            },
            ["BMW"] = new[]
            {
                "G 310 R", "G 310 GS", "F 750 GS", "F 850 GS", "F 900 R", "F 900 XR",
                "R 1250 GS", "R 1300 GS", "S 1000 RR", "S 1000 R",
                "K 1600 GT", "K 1600 Grand America"
            },
            ["Ducati"] = new[]
            {
                "Monster", "Monster SP", "Panigale V2", "Panigale V4",
                "Streetfighter V2", "Streetfighter V4", "Multistrada V2", "Multistrada V4",
                "DesertX", "Scrambler Icon", "Diavel V4"
            },
            ["Royal Enfield"] = new[]
            {
                "Meteor 350", "Classic 350", "Hunter 350", "Bullet 350",
                "Himalayan 411", "Himalayan 450",
                "Interceptor 650", "Continental GT 650", "Super Meteor 650", "Shotgun 650"
            },
            ["Triumph"] = new[]
            {
                "Speed 400", "Scrambler 400 X",
                "Trident 660", "Tiger Sport 660",
                "Street Triple", "Speed Triple 1200 RS", "Daytona 660",
                "Tiger 900", "Tiger 1200",
                "Bonneville T100", "Bonneville T120", "Rocket 3"
            },
            ["Aprilia"] = new[]
            {
                "RS 457", "RS 660", "RSV4",
                "Tuono 660", "Tuono V4",
                "Tuareg 660", "SR GT 200"
            },
            ["Harley-Davidson"] = new[]
            {
                "Nightster", "Sportster S", "Iron 883",
                "Street Bob", "Fat Bob", "Low Rider",
                "Road King", "Street Glide", "Road Glide", "Pan America 1250"
            },
            ["Vespa"] = new[]
            {
                "Primavera 150", "Sprint 150", "GTS 300", "GTS Super 300", "Elettrica"
            },
            ["Piaggio"] = new[]
            {
                "Beverly 300", "Beverly 400", "Liberty 150", "MP3 400", "MP3 530"
            },
            ["TVS"] = new[]
            {
                "Apache RTR 160", "Apache RTR 200", "Apache RR 310",
                "Ronin", "Raider 125", "Ntorq 125"
            },
            ["Bajaj"] = new[]
            {
                "Pulsar NS200", "Pulsar N250", "Pulsar RS200",
                "Dominar 250", "Dominar 400", "Avenger Cruise 220"
            },
            ["Hero"] = new[]
            {
                "Xpulse 200", "Xtreme 160R", "Xtreme 200S", "Karizma XMR", "Splendor Plus"
            },
            ["CFMoto"] = new[]
            {
                "300NK", "300SR", "450NK", "450SR", "650NK", "700CL-X", "800NK", "800MT", "1250TR-G"
            },
            ["Zontes"] = new[]
            {
                "155-G1", "155-U", "310T", "350T", "350X", "703F"
            },
            ["Benelli"] = new[]
            {
                "TNT 135", "TNT 150", "TNT 300", "302S", "502C", "TRK 502X", "Leoncino 500"
            },
            ["QJMotor"] = new[]
            {
                "SRK 250", "SRK 400", "SRK 600", "SRT 700", "SRT 800", "SRV 550"
            },
            ["Lifan"] = new[]
            {
                "KP150", "KP200", "KPT200", "KPR200"
            },
            ["Zero"] = new[]
            {
                "FX", "FXE", "S", "SR/F", "SR/S", "DSR", "DSR/X"
            },
            ["LiveWire"] = new[]
            {
                "One", "S2 Del Mar", "S2 Mulholland"
            },
            ["Energica"] = new[]
            {
                "Eva Ribelle", "Ego", "Experia"
            },
            ["Can-Am"] = new[]
            {
                "Ryker 600", "Ryker 900", "Spyder F3", "Spyder RT", "Origin (electric)", "Pulse (electric)"
            },
            ["Other / Custom"] = new[] { "Custom entry" }
        };

    public static IReadOnlyList<string> ModelsFor(string brand)
    {
        if (string.IsNullOrWhiteSpace(brand)) return Array.Empty<string>();
        return ModelsByBrand.TryGetValue(brand, out var list) ? list : Array.Empty<string>();
    }

    // ---------------------------------------------------------------------
    // Type-aware generic rule sets
    // ---------------------------------------------------------------------

    private static MaintenanceRule Rule(
        MaintenanceCategory cat, string title, string icon,
        int? km = null, int? mo = null, int? hr = null,
        int? firstKm = null, int? firstMo = null, int? firstHr = null,
        string? notes = null) => new()
        {
            Category = cat,
            Title = title,
            IconAsset = icon,
            EveryKm = km,
            EveryMonths = mo,
            EveryHours = hr,
            FirstAtKm = firstKm,
            FirstAtMonths = firstMo,
            FirstAtHours = firstHr,
            Notes = notes
        };

    private static IReadOnlyList<MaintenanceRule> StreetGenericRules(string driveType)
    {
        var isChain = driveType.Equals("Chain", StringComparison.OrdinalIgnoreCase);
        var driveRule = isChain
            ? Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 800,
                notes: "Clean and lube every ~500-1000 km; adjust slack every 3000-6000 km.")
            : Rule(MaintenanceCategory.FinalDrive, "Final drive (belt/shaft)", "mm_chain.png", km: 20000, mo: 24);

        return new[]
        {
            Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 5000, mo: 12, firstKm: 1000,
                notes: "Use manufacturer-recommended viscosity (usually 10W-40 MA2)."),
            Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 10000, mo: 24, firstKm: 1000),
            Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 20000, mo: 24),
            Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000,
                notes: "Iridium plugs typically go 24,000 km."),
            Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 20000),
            Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 25000),
            Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
            Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", km: 40000, mo: 36,
                notes: "Applies to liquid-cooled engines only."),
            Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000, firstKm: 1000),
            Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
            Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 15000,
                notes: "Check pressure weekly; replace at legal tread depth or 5 years old."),
            Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 10000),
            driveRule,
            Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 6000, mo: 12,
                notes: "Fasteners, cables, lights, controls, wheels and bearings.")
        };
    }

    private static IReadOnlyList<MaintenanceRule> SportGenericRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 6000, mo: 12, firstKm: 1000),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 12000, firstKm: 1000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 18000, mo: 24),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug (iridium)", "mm_spark.png", km: 24000),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 800),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 15000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 20000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", km: 40000, mo: 36),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
        Rule(MaintenanceCategory.Suspension, "Suspension service", "mm_wrench.png", km: 30000, mo: 36,
            notes: "Fork oil change and rear shock service."),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 12000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 8000),
        Rule(MaintenanceCategory.General, "Track prep / inspection", "mm_wrench.png", km: 6000, mo: 6)
    };

    private static IReadOnlyList<MaintenanceRule> CruiserTouringRules(bool isBelt) => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 8000, mo: 12, firstKm: 1600),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 16000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 20000, mo: 24),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 20000),
        Rule(MaintenanceCategory.FinalDrive, isBelt ? "Belt tension & inspection" : "Final drive", "mm_chain.png", km: 15000, mo: 24),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 25000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 30000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.ClutchFluid, "Clutch fluid (if hydraulic)", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 60,
            notes: "Most Harleys are air- or oil-cooled; skip if applicable."),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 20000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 15000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 8000, mo: 12)
    };

    private static IReadOnlyList<MaintenanceRule> AdventureRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 10000, mo: 12, firstKm: 1000),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 20000, firstKm: 1000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 20000,
            notes: "Inspect more often after dusty rides."),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 20000),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 500,
            notes: "Off-road use accelerates chain wear."),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 18000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 22000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", km: 40000, mo: 36),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
        Rule(MaintenanceCategory.ForkOil, "Fork oil", "mm_wrench.png", km: 30000, mo: 36),
        Rule(MaintenanceCategory.Bearings, "Wheel & steering bearings", "mm_wrench.png", km: 30000),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 12000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 8000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 6000, mo: 12)
    };

    private static IReadOnlyList<MaintenanceRule> ScooterCvtRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 3000, mo: 6, firstKm: 1000,
            notes: "Small-displacement scooters need frequent oil changes."),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 10000),
        Rule(MaintenanceCategory.TransmissionOil, "Gear oil (rear hub)", "mm_oil.png", km: 10000, mo: 12),
        Rule(MaintenanceCategory.FinalDrive, "V-belt & rollers/weights", "mm_chain.png", km: 20000,
            notes: "CVT belt and weight rollers wear together."),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 12000),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 10000),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 15000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 20000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 24, km: 40000,
            notes: "Only for liquid-cooled scooters."),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 24),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 12000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 10000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 3000, mo: 6)
    };

    private static IReadOnlyList<MaintenanceRule> UnderboneRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 2000, mo: 3, firstKm: 500,
            notes: "Underbones share engine + gearbox oil; change often."),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 6000),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 8000),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 500),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 12000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake shoes", "mm_brake.png", km: 15000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid (if disc)", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 12000),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 24),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 10000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 8000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 2000, mo: 6)
    };

    private static IReadOnlyList<MaintenanceRule> MotocrossRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", hr: 5, firstHr: 1,
            notes: "MX 4-strokes need oil every 3-8 riding hours."),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", hr: 10),
        Rule(MaintenanceCategory.TransmissionOil, "Transmission oil", "mm_oil.png", hr: 10),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", hr: 3,
            notes: "Clean or replace every ride day for dusty tracks."),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", hr: 15),
        Rule(MaintenanceCategory.Piston, "Piston & rings", "mm_valve.png", hr: 30,
            notes: "Race engines: check top-end every 15-30 hours."),
        Rule(MaintenanceCategory.TopEndRebuild, "Top-end rebuild", "mm_valve.png", hr: 60,
            notes: "Head service, valves, cam, timing chain guide."),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", hr: 15),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", hr: 2),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 12),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", hr: 20),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", hr: 20),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 12),
        Rule(MaintenanceCategory.ForkOil, "Fork oil", "mm_wrench.png", hr: 25),
        Rule(MaintenanceCategory.Suspension, "Rear shock service", "mm_wrench.png", hr: 40),
        Rule(MaintenanceCategory.Bearings, "Wheel & linkage bearings", "mm_wrench.png", hr: 30),
        Rule(MaintenanceCategory.General, "Bolt-check inspection", "mm_wrench.png", hr: 1,
            notes: "Torque-check critical fasteners every ride.")
    };

    private static IReadOnlyList<MaintenanceRule> DualSportRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 3000, mo: 6, firstKm: 1000,
            notes: "Reduce interval significantly for off-road use."),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 6000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 3000,
            notes: "Foam filters need cleaning after every dusty ride."),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 400),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 15000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 18000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", km: 30000, mo: 24),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 12000),
        Rule(MaintenanceCategory.ForkOil, "Fork oil", "mm_wrench.png", km: 20000, mo: 24),
        Rule(MaintenanceCategory.Bearings, "Wheel & steering bearings", "mm_wrench.png", km: 20000),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 8000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 6000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 3000, mo: 6)
    };

    private static IReadOnlyList<MaintenanceRule> ElectricRules(string driveType)
    {
        var driveRule = driveType.Equals("Belt", StringComparison.OrdinalIgnoreCase)
            ? Rule(MaintenanceCategory.FinalDrive, "Drive belt", "mm_chain.png", km: 40000, mo: 60,
                notes: "Most electric bikes use a maintenance-free belt.")
            : Rule(MaintenanceCategory.Chain, "Drive chain", "mm_chain.png", km: 800);

        return new[]
        {
            Rule(MaintenanceCategory.HighVoltageCheck, "HV system inspection", "mm_warn.png", mo: 12,
                notes: "Dealer-level check of high-voltage components and insulation."),
            Rule(MaintenanceCategory.MotorCoolant, "Motor / battery coolant", "mm_coolant.png", mo: 24, km: 30000,
                notes: "Liquid-cooled EVs (SR/F, LiveWire) only."),
            Rule(MaintenanceCategory.ChargingSystem, "Charger firmware & cable check", "mm_battery.png", mo: 12),
            Rule(MaintenanceCategory.Battery, "12V accessory battery", "mm_battery.png", mo: 36),
            driveRule,
            Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 20000),
            Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 25000),
            Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
            Rule(MaintenanceCategory.ForkOil, "Fork oil", "mm_wrench.png", km: 30000, mo: 48),
            Rule(MaintenanceCategory.Bearings, "Wheel & steering bearings", "mm_wrench.png", km: 30000),
            Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 15000),
            Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 8000,
                notes: "EV torque wears rear tires faster than combustion bikes."),
            Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 8000, mo: 12)
        };
    }

    private static IReadOnlyList<MaintenanceRule> VintageRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 3000, mo: 6, firstKm: 500,
            notes: "Older engines benefit from more frequent, higher-viscosity oil changes."),
        Rule(MaintenanceCategory.OilFilter, "Oil filter (if fitted)", "mm_oil.png", km: 6000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 5000),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 6000,
            notes: "Set gap by manual; older engines rarely use iridium."),
        Rule(MaintenanceCategory.Carburetor, "Carburetor clean & sync", "mm_wrench.png", mo: 12, km: 8000),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 8000),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 500),
        Rule(MaintenanceCategory.ThrottleCable, "Throttle cable", "mm_wrench.png", mo: 24, km: 20000,
            notes: "Lubricate and inspect for fraying."),
        Rule(MaintenanceCategory.ClutchCable, "Clutch cable", "mm_wrench.png", mo: 24, km: 20000),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads / shoes", "mm_brake.png", km: 12000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake shoes", "mm_brake.png", km: 15000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid (if hydraulic)", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.ForkOil, "Fork oil", "mm_wrench.png", km: 15000, mo: 24),
        Rule(MaintenanceCategory.Bearings, "Wheel & steering bearings", "mm_wrench.png", km: 15000),
        Rule(MaintenanceCategory.Battery, "Battery (often lead-acid)", "mm_battery.png", mo: 24),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 3000, mo: 6)
    };

    private static IReadOnlyList<MaintenanceRule> MiniBikeRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 4000, mo: 12, firstKm: 1000),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 8000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 12000),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000),
        Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 800),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads", "mm_brake.png", km: 15000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 18000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
        Rule(MaintenanceCategory.TiresFront, "Front tire", "mm_tire.png", km: 12000),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 10000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 4000, mo: 12)
    };

    private static IReadOnlyList<MaintenanceRule> TrikeRules() => new[]
    {
        Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 15000, mo: 12, firstKm: 1000),
        Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 15000),
        Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 24000),
        Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 30000),
        Rule(MaintenanceCategory.FinalDrive, "Belt drive", "mm_chain.png", km: 30000),
        Rule(MaintenanceCategory.BrakePadsFront, "Front brake pads (both)", "mm_brake.png", km: 25000),
        Rule(MaintenanceCategory.BrakePadsRear, "Rear brake pads", "mm_brake.png", km: 30000),
        Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
        Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", km: 40000, mo: 60),
        Rule(MaintenanceCategory.Battery, "Battery", "mm_battery.png", mo: 36),
        Rule(MaintenanceCategory.TiresFront, "Front tires", "mm_tire.png", km: 15000,
            notes: "Trikes wear front tires faster due to steering geometry."),
        Rule(MaintenanceCategory.TiresRear, "Rear tire", "mm_tire.png", km: 15000),
        Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 8000, mo: 12)
    };

    // ---------------------------------------------------------------------
    // Curated model-specific overrides
    // ---------------------------------------------------------------------

    private static readonly IReadOnlyList<ModelSpec> Specs = new List<ModelSpec>
    {
        new()
        {
            Brand = "Yamaha", Model = "MT-07", DriveType = "Chain", Category = BikeCategory.Naked,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 10000, mo: 12, firstKm: 1000),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 20000, firstKm: 1000),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 40000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 40000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug (iridium)", "mm_spark.png", km: 24000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 36),
                Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 1000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 10000, mo: 12)
            }
        },
        new()
        {
            Brand = "Yamaha", Model = "NMAX 155", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 3000, mo: 6, firstKm: 1000),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 10000),
                Rule(MaintenanceCategory.TransmissionOil, "Gear oil", "mm_oil.png", km: 10000, mo: 12),
                Rule(MaintenanceCategory.FinalDrive, "V-belt & rollers", "mm_chain.png", km: 20000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 15000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 10000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 36, km: 40000),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 3000, mo: 6)
            }
        },
        new()
        {
            Brand = "Yamaha", Model = "Sniper 155", DriveType = "Chain", Category = BikeCategory.Underbone,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 2000, mo: 3, firstKm: 500),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 6000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 8000),
                Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 500),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 12000),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 36, km: 40000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 2000, mo: 6)
            }
        },
        new()
        {
            Brand = "Yamaha", Model = "Mio i 125", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 2500, mo: 6, firstKm: 1000),
                Rule(MaintenanceCategory.TransmissionOil, "Gear oil", "mm_oil.png", km: 10000, mo: 12),
                Rule(MaintenanceCategory.FinalDrive, "V-belt & rollers", "mm_chain.png", km: 20000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 8000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 8000),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 2500, mo: 6)
            }
        },
        new()
        {
            Brand = "Yamaha", Model = "YZ250F", DriveType = "Chain", Category = BikeCategory.Motocross,
            Rules = MotocrossRules()
        },
        new()
        {
            Brand = "Yamaha", Model = "YZ450F", DriveType = "Chain", Category = BikeCategory.Motocross,
            Rules = MotocrossRules()
        },
        new()
        {
            Brand = "Honda", Model = "PCX 160", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 4000, mo: 12, firstKm: 1000),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 12000),
                Rule(MaintenanceCategory.FinalDrive, "V-belt & rollers", "mm_chain.png", km: 24000),
                Rule(MaintenanceCategory.TransmissionOil, "Gear oil", "mm_oil.png", km: 12000, mo: 24),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 12000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 24, km: 48000),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 4000, mo: 12)
            }
        },
        new()
        {
            Brand = "Honda", Model = "CBR150R", DriveType = "Chain", Category = BikeCategory.Sport,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 4000, mo: 12, firstKm: 1000),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 12000),
                Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 1000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 12000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 24, km: 48000),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 4000, mo: 12)
            }
        },
        new()
        {
            Brand = "Honda", Model = "Click 160", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = ScooterCvtRules()
        },
        new()
        {
            Brand = "Honda", Model = "ADV 160", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = ScooterCvtRules()
        },
        new()
        {
            Brand = "Honda", Model = "Beat", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = ScooterCvtRules()
        },
        new()
        {
            Brand = "Honda", Model = "Wave 110", DriveType = "Chain", Category = BikeCategory.Underbone,
            Rules = UnderboneRules()
        },
        new()
        {
            Brand = "Honda", Model = "Super Cub C125", DriveType = "Chain", Category = BikeCategory.Underbone,
            Rules = UnderboneRules()
        },
        new()
        {
            Brand = "Honda", Model = "Grom (MSX125)", DriveType = "Chain", Category = BikeCategory.Mini,
            Rules = MiniBikeRules()
        },
        new()
        {
            Brand = "Honda", Model = "Monkey 125", DriveType = "Chain", Category = BikeCategory.Mini,
            Rules = MiniBikeRules()
        },
        new()
        {
            Brand = "Honda", Model = "Gold Wing", DriveType = "Shaft", Category = BikeCategory.Touring,
            Rules = CruiserTouringRules(isBelt: false)
        },
        new()
        {
            Brand = "Honda", Model = "Africa Twin CRF1100L", DriveType = "Chain", Category = BikeCategory.Adventure,
            Rules = AdventureRules()
        },
        new()
        {
            Brand = "Honda", Model = "CRF250R", DriveType = "Chain", Category = BikeCategory.Motocross,
            Rules = MotocrossRules()
        },
        new()
        {
            Brand = "Kawasaki", Model = "Ninja 400", DriveType = "Chain", Category = BikeCategory.Sport,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 6000, mo: 12, firstKm: 1000),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 12000),
                Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 1000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 18000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 36),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 24000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 6000, mo: 12)
            }
        },
        new()
        {
            Brand = "Kawasaki", Model = "KLX150", DriveType = "Chain", Category = BikeCategory.DualSport,
            Rules = DualSportRules()
        },
        new()
        {
            Brand = "Kawasaki", Model = "KX250", DriveType = "Chain", Category = BikeCategory.Motocross,
            Rules = MotocrossRules()
        },
        new()
        {
            Brand = "Suzuki", Model = "Raider R150 Fi", DriveType = "Chain", Category = BikeCategory.Underbone,
            Rules = UnderboneRules()
        },
        new()
        {
            Brand = "Suzuki", Model = "DR-Z400S", DriveType = "Chain", Category = BikeCategory.DualSport,
            Rules = DualSportRules()
        },
        new()
        {
            Brand = "Suzuki", Model = "RM-Z250", DriveType = "Chain", Category = BikeCategory.Motocross,
            Rules = MotocrossRules()
        },
        new()
        {
            Brand = "KTM", Model = "390 Duke", DriveType = "Chain", Category = BikeCategory.Naked,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 7500, mo: 12, firstKm: 1000),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 15000),
                Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 1000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 15000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 15000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.Coolant, "Coolant", "mm_coolant.png", mo: 24),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 15000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 7500, mo: 12)
            }
        },
        new()
        {
            Brand = "KTM", Model = "450 EXC-F", DriveType = "Chain", Category = BikeCategory.Enduro,
            Rules = MotocrossRules()
        },
        new()
        {
            Brand = "Royal Enfield", Model = "Meteor 350", DriveType = "Chain", Category = BikeCategory.Cruiser,
            Rules = new List<MaintenanceRule>
            {
                Rule(MaintenanceCategory.EngineOil, "Engine oil", "mm_oil.png", km: 6000, mo: 12, firstKm: 500),
                Rule(MaintenanceCategory.OilFilter, "Oil filter", "mm_oil.png", km: 12000),
                Rule(MaintenanceCategory.Chain, "Chain clean & lube", "mm_chain.png", km: 1000),
                Rule(MaintenanceCategory.AirFilter, "Air filter", "mm_air.png", km: 12000),
                Rule(MaintenanceCategory.SparkPlug, "Spark plug", "mm_spark.png", km: 12000),
                Rule(MaintenanceCategory.BrakeFluid, "Brake fluid", "mm_brake.png", mo: 24),
                Rule(MaintenanceCategory.ValveClearance, "Valve clearance", "mm_valve.png", km: 12000),
                Rule(MaintenanceCategory.General, "General inspection", "mm_wrench.png", km: 6000, mo: 12)
            }
        },
        new()
        {
            Brand = "Royal Enfield", Model = "Himalayan 450", DriveType = "Chain", Category = BikeCategory.Adventure,
            Rules = AdventureRules()
        },
        new()
        {
            Brand = "Harley-Davidson", Model = "Iron 883", DriveType = "Belt", Category = BikeCategory.Cruiser,
            Rules = CruiserTouringRules(isBelt: true)
        },
        new()
        {
            Brand = "Harley-Davidson", Model = "Street Glide", DriveType = "Belt", Category = BikeCategory.Touring,
            Rules = CruiserTouringRules(isBelt: true)
        },
        new()
        {
            Brand = "Vespa", Model = "GTS 300", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = ScooterCvtRules()
        },
        new()
        {
            Brand = "Vespa", Model = "Primavera 150", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = ScooterCvtRules()
        },
        new()
        {
            Brand = "Piaggio", Model = "Beverly 300", DriveType = "CVT (scooter)", Category = BikeCategory.ScooterCvt,
            Rules = ScooterCvtRules()
        },
        new()
        {
            Brand = "TVS", Model = "Apache RTR 200", DriveType = "Chain", Category = BikeCategory.Sport,
            Rules = SportGenericRules()
        },
        new()
        {
            Brand = "Bajaj", Model = "Pulsar NS200", DriveType = "Chain", Category = BikeCategory.Naked,
            Rules = SportGenericRules()
        },
        new()
        {
            Brand = "Bajaj", Model = "Dominar 400", DriveType = "Chain", Category = BikeCategory.Naked,
            Rules = SportGenericRules()
        },
        new()
        {
            Brand = "Hero", Model = "Xpulse 200", DriveType = "Chain", Category = BikeCategory.DualSport,
            Rules = DualSportRules()
        },
        new()
        {
            Brand = "CFMoto", Model = "300NK", DriveType = "Chain", Category = BikeCategory.Naked,
            Rules = SportGenericRules()
        },
        new()
        {
            Brand = "CFMoto", Model = "650NK", DriveType = "Chain", Category = BikeCategory.Naked,
            Rules = SportGenericRules()
        },
        new()
        {
            Brand = "CFMoto", Model = "800MT", DriveType = "Chain", Category = BikeCategory.Adventure,
            Rules = AdventureRules()
        },
        new()
        {
            Brand = "Zontes", Model = "310T", DriveType = "Chain", Category = BikeCategory.Adventure,
            Rules = AdventureRules()
        },
        new()
        {
            Brand = "Benelli", Model = "TRK 502X", DriveType = "Chain", Category = BikeCategory.Adventure,
            Rules = AdventureRules()
        },
        new()
        {
            Brand = "Zero", Model = "SR/F", DriveType = "Belt", Category = BikeCategory.Electric,
            Rules = ElectricRules("Belt")
        },
        new()
        {
            Brand = "Zero", Model = "DSR", DriveType = "Belt", Category = BikeCategory.Electric,
            Rules = ElectricRules("Belt")
        },
        new()
        {
            Brand = "LiveWire", Model = "S2 Del Mar", DriveType = "Belt", Category = BikeCategory.Electric,
            Rules = ElectricRules("Belt")
        },
        new()
        {
            Brand = "LiveWire", Model = "One", DriveType = "Belt", Category = BikeCategory.Electric,
            Rules = ElectricRules("Belt")
        },
        new()
        {
            Brand = "Energica", Model = "Ego", DriveType = "Chain", Category = BikeCategory.Electric,
            Rules = ElectricRules("Chain")
        },
        new()
        {
            Brand = "Can-Am", Model = "Ryker 600", DriveType = "Belt", Category = BikeCategory.Trike,
            Rules = TrikeRules()
        },
        new()
        {
            Brand = "Can-Am", Model = "Spyder RT", DriveType = "Belt", Category = BikeCategory.Trike,
            Rules = TrikeRules()
        }
    };

    public static IReadOnlyList<MaintenanceRule> RulesFor(Motorcycle bike)
    {
        var spec = Specs.FirstOrDefault(s => s.Matches(bike.Brand, bike.Model, bike.Year));
        if (spec is not null && spec.Rules.Count > 0)
        {
            return spec.Rules;
        }

        return bike.Category switch
        {
            BikeCategory.Sport => SportGenericRules(),
            BikeCategory.Naked => StreetGenericRules(bike.DriveType),
            BikeCategory.Cafe => StreetGenericRules(bike.DriveType),
            BikeCategory.Cruiser => CruiserTouringRules(isBelt: bike.DriveType.StartsWith("Belt", StringComparison.OrdinalIgnoreCase)),
            BikeCategory.Touring => CruiserTouringRules(isBelt: bike.DriveType.StartsWith("Belt", StringComparison.OrdinalIgnoreCase)),
            BikeCategory.Adventure => AdventureRules(),
            BikeCategory.DualSport => DualSportRules(),
            BikeCategory.Motocross => MotocrossRules(),
            BikeCategory.Enduro => MotocrossRules(),
            BikeCategory.ScooterCvt => ScooterCvtRules(),
            BikeCategory.Underbone => UnderboneRules(),
            BikeCategory.Electric => ElectricRules(bike.DriveType),
            BikeCategory.Vintage => VintageRules(),
            BikeCategory.Mini => MiniBikeRules(),
            BikeCategory.Trike => TrikeRules(),
            BikeCategory.Custom => StreetGenericRules(bike.DriveType),
            _ => StreetGenericRules(bike.DriveType)
        };
    }

    public static BikeCategory GuessCategoryFor(string brand, string model)
    {
        var spec = Specs.FirstOrDefault(s =>
            string.Equals(s.Brand, brand, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(s.Model, model, StringComparison.OrdinalIgnoreCase));
        return spec?.Category ?? BikeCategory.Naked;
    }

    public static string GuessDriveTypeFor(string brand, string model)
    {
        var spec = Specs.FirstOrDefault(s =>
            string.Equals(s.Brand, brand, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(s.Model, model, StringComparison.OrdinalIgnoreCase));
        return spec?.DriveType ?? "Chain";
    }
}
