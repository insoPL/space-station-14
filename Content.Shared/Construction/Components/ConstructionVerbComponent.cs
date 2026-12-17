using Robust.Shared.GameStates;

namespace Content.Shared.Construction.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ConstructionVerbComponent : Component
{
    [DataField, AutoNetworkedField]
    public bool DeconstructionVerbShow = true;
}
