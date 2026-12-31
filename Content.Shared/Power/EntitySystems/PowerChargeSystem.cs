namespace Content.Shared.Power.EntitySystems;

/// <summary>
/// Provides internal power storage to entity, it will charge itself from grid and power down when discharged.
/// It will turn itself back on when fully charged.
/// </summary>
public abstract class PowerChargeSystem : EntitySystem;
