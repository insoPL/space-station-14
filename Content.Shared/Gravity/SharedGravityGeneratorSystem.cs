using Content.Shared.Popups;
using Content.Shared.Construction.Components;

namespace Content.Shared.Gravity;

public abstract partial class SharedGravityGeneratorSystem : EntitySystem
{
    [Dependency] private SharedPopupSystem _popupSystem = default!;

    /// <summary>
    /// Prevent unanchoring when gravity is active
    /// </summary>
    [SubscribeLocalEvent]
    private void OnUnanchorAttempt(Entity<GravityGeneratorComponent> ent, ref UnanchorAttemptEvent args)
    {
        if (!ent.Comp.GravityActive)
            return;

        _popupSystem.PopupEntity(Loc.GetString("gravity-generator-unanchoring-failed"), ent.Owner, args.User, PopupType.Medium);

        args.Cancel();
    }
}
