using Content.Server.Power.EntitySystems;
using Content.Shared.Gravity;
using Content.Shared.Power.Components;

namespace Content.Server.Gravity;

public sealed partial class GravityGeneratorSystem : SharedGravityGeneratorSystem
{
    [Dependency] private GravitySystem _gravitySystem = default!;
    [Dependency] private SharedPointLightSystem _lights = default!;

    [Dependency] private EntityQuery<PowerChargeComponent> _powerChargeQuery;

    [SubscribeLocalEvent]
    private void OnChargeChanged(Entity<GravityGeneratorComponent> ent, ref ChargedMachineChargeLevelChangedEvent args)
    {

        if (!_lights.TryGetLight(ent, out var pointLight) || !_powerChargeQuery.TryComp(ent, out var powerCharge))
            return;

        _lights.SetEnabled(ent, powerCharge.Charge > 0, pointLight);
        _lights.SetRadius(ent, MathHelper.Lerp(ent.Comp.LightRadiusMin, ent.Comp.LightRadiusMax, powerCharge.Charge),
            pointLight);
    }

    [SubscribeLocalEvent]
    private void OnActivated(Entity<GravityGeneratorComponent> ent, ref ChargedMachineActivatedEvent args)
    {
        ent.Comp.GravityActive = true;
        Dirty(ent, ent.Comp);

        var xform = Transform(ent);

        _gravitySystem.EnableGravity(xform.ParentUid);
    }

    [SubscribeLocalEvent]
    private void OnDeactivated(Entity<GravityGeneratorComponent> ent, ref ChargedMachineDeactivatedEvent args)
    {
        ent.Comp.GravityActive = false;
        Dirty(ent, ent.Comp);

        var xform = Transform(ent);

        _gravitySystem.RefreshGravity(xform.ParentUid);
    }

    [SubscribeLocalEvent]
    private void OnParentChanged(EntityUid uid, GravityGeneratorComponent component, ref EntParentChangedMessage args)
    {
        if (component.GravityActive && args.OldParent != null)
        {
            _gravitySystem.RefreshGravity(args.OldParent.Value);
        }
    }
}
