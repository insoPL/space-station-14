using Robust.Shared.GameStates;
using System.Numerics;

namespace Content.Shared.Reflection;

/// <summary>
/// TODO
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class ReflectionComponent : Component
{
    [DataField]
    public Box2 ReflectBounds = Box2.CenteredAround(Vector2.Zero, new Vector2(1f, 1f));

    [DataField]
    public Vector2 ReflectionNormal = new(0f, -5f);

    [DataField]
    public Color Tint = Color.White;
}
