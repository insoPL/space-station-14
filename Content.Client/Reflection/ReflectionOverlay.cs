using System.Numerics;
using Content.Shared.Reflection;
using Robust.Client.Graphics;
using Robust.Shared.Enums;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Client.Reflection;

/// <summary>
/// TODO SUMMARY
/// </summary>
public sealed partial class ReflectionOverlay : Overlay
{
    private static readonly ProtoId<ShaderPrototype> ReflectionShader = "Reflection";

    [Dependency] private IEntityManager _entManager = default!;
    [Dependency] private IPrototypeManager _proto = default!;

    private readonly EntityLookupSystem _lookup;
    private readonly SharedTransformSystem _xformSys;
    private readonly EntityQuery<TransformComponent> _xformQuery;
    private readonly ShaderInstance _baseShader;

    private readonly HashSet<Entity<ReflectionComponent>> _visibleMirrors = new();
    private readonly List<ShaderInstance> _shaderPool = new();

    public override OverlaySpace Space => OverlaySpace.WorldSpace;
    public override bool RequestScreenTexture => true;

    public ReflectionOverlay()
    {
        IoCManager.InjectDependencies(this);
        _lookup = _entManager.System<EntityLookupSystem>();
        _xformSys = _entManager.System<SharedTransformSystem>();
        _xformQuery = _entManager.GetEntityQuery<TransformComponent>();
        _baseShader = _proto.Index(ReflectionShader).InstanceUnique();
    }

    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        if (args.MapId == MapId.Nullspace)
            return false;

        _visibleMirrors.Clear();
        _lookup.GetEntitiesIntersecting(args.MapId, args.WorldAABB, _visibleMirrors);

        return _visibleMirrors.Count > 0;
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        if (ScreenTexture is null)
            return;

        var worldHandle = args.WorldHandle;
        var viewport = args.Viewport;
        var viewportSize = (Vector2)viewport.Size;
        var shaderIndex = 0;

        foreach (var mirror in _visibleMirrors)
        {
            if (!_xformQuery.TryGetComponent(mirror.Owner, out var xform))
                continue;

            var (worldPos, worldRot, worldMatrix) = _xformSys.GetWorldPositionRotationMatrix(xform);

            var worldNormal = worldRot.RotateVec(mirror.Comp.ReflectionNormal);
            var topEdgeLocal = new Vector2(0f, mirror.Comp.ReflectBounds.Top);
            var planeOrigin = worldPos + worldRot.RotateVec(topEdgeLocal);

            var localPos = viewport.WorldToLocal(planeOrigin);
            var mirrorUv = new Vector2(
                localPos.X / viewportSize.X,
                1f - localPos.Y / viewportSize.Y);

            var localTip = viewport.WorldToLocal(planeOrigin + worldNormal);
            var normalUv = Vector2.Normalize(new Vector2(
                (localTip.X - localPos.X) / viewportSize.X,
                -(localTip.Y - localPos.Y) / viewportSize.Y));

            var shader = GetPooledShader(shaderIndex++);
            shader.SetParameter("SCREEN_TEXTURE", ScreenTexture);
            shader.SetParameter("MIRROR_UV", mirrorUv);
            shader.SetParameter("MIRROR_NORMAL", normalUv);

            worldHandle.UseShader(shader);
            worldHandle.SetTransform(worldMatrix);
            worldHandle.DrawRect(mirror.Comp.ReflectBounds, mirror.Comp.Tint);
        }

        worldHandle.SetTransform(Matrix3x2.Identity);
        worldHandle.UseShader(null);
    }

    private ShaderInstance GetPooledShader(int index)
    {
        while (_shaderPool.Count <= index)
        {
            _shaderPool.Add(_baseShader.Duplicate());
        }

        return _shaderPool[index];
    }

    protected override void DisposeBehavior()
    {
        foreach (var shader in _shaderPool)
        {
            shader.Dispose();
        }

        _shaderPool.Clear();
        _baseShader.Dispose();
        base.DisposeBehavior();
    }
}
