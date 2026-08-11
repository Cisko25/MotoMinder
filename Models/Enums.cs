namespace MotoMinder.Models;

public enum MaintenanceCategory
{
    EngineOil,
    OilFilter,
    AirFilter,
    SparkPlug,
    Chain,
    FinalDrive,
    TiresFront,
    TiresRear,
    BrakePadsFront,
    BrakePadsRear,
    BrakeFluid,
    Coolant,
    ValveClearance,
    Battery,
    ClutchFluid,
    ForkOil,
    General,
    TransmissionOil,
    ReductionGearOil,
    Carburetor,
    TopEndRebuild,
    Piston,
    HighVoltageCheck,
    MotorCoolant,
    ChargingSystem,
    ThrottleCable,
    ClutchCable,
    Bearings,
    Suspension,
    Custom
}

public enum ServiceStatus
{
    OnTrack,
    DueSoon,
    Overdue
}

public enum DriveType
{
    Chain,
    Belt,
    Shaft,
    CvtScooter,
    DirectDrive
}

public enum BikeCategory
{
    Sport,
    Naked,
    Cruiser,
    Touring,
    Adventure,
    DualSport,
    Motocross,
    Enduro,
    ScooterCvt,
    Underbone,
    Cafe,
    Vintage,
    Electric,
    Mini,
    Trike,
    Custom
}

public enum TrackingMode
{
    Kilometers,
    Hours
}
