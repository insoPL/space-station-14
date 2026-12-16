using Content.Client.Atmos.Overlays;
using JetBrains.Annotations;
using Robust.Client.Graphics;

namespace Content.Client.Reflection;

/// <summary>
/// TODO: write summary
/// </summary>
[UsedImplicitly]
public sealed partial class ReflectionOverlaySystem : EntitySystem
{
    [Dependency] private IOverlayManager _overlayMan = default!;

    private ReflectionOverlay _reflectionOverlay = default!;

    public override void Initialize()
    {
        base.Initialize();

        _reflectionOverlay = new ReflectionOverlay();
        _overlayMan.AddOverlay(_reflectionOverlay);
    }

    public override void Shutdown()
    {
        base.Shutdown();
        _overlayMan.RemoveOverlay<ReflectionOverlay>();
    }
}
