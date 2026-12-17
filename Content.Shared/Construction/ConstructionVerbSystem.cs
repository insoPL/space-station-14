using Content.Shared.Construction.Components;
using Content.Shared.Popups;
using Content.Shared.Verbs;
using Robust.Shared.Utility;

namespace Content.Shared.Construction
{
    public partial class ConstructionVerbSystem : EntitySystem
    {
        [Dependency] protected SharedTransformSystem TransformSystem = default!;
        [Dependency] private SharedPopupSystem _popupSystem = default!;

        [SubscribeLocalEvent]
        private void AddDeconstructVerb(EntityUid uid, ConstructionVerbComponent component, GetVerbsEvent<Verb> args)
        {
            if (!args.CanAccess || !args.CanInteract || args.Hands == null || !component.DeconstructionVerbShow)
                return;

            Verb verb = new();

            verb.Text = Loc.GetString("deconstructible-verb-begin-deconstruct");
            verb.Icon = new SpriteSpecifier.Texture(
                new("/Textures/Interface/hammer_scaled.svg.192dpi.png"));

            verb.Act = () =>
            {
                _popupSystem.PopupEntity(Loc.GetString("deconstructible-verb-activate-text"), args.User, args.User);
                var ev = new StartDeconstructionVerbEvent();
                RaiseLocalEvent(uid, ref ev);
            };

            args.Verbs.Add(verb);
        }
    }

    [ByRefEvent]
    public record struct StartDeconstructionVerbEvent;
}
