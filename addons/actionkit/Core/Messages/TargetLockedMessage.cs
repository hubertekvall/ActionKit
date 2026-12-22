#nullable enable
namespace ActionKit;

/// <summary>
/// Sent to an actor when something gets its sights on it: a Weapon in Auto mode picking it as
/// Target, or MouseAim snapping onto it. Sent once per lock, not every frame. Sender is the
/// Weapon or the MouseAim component that locked on. ShowWhenTargeted listens for it.
/// </summary>
public class TargetLockedMessage : ActorMessage
{
}
