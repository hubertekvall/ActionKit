#nullable enable
using Godot;

namespace ActionKit.Components;

/// <summary>
/// Shows Scene on the actor's body (a lock-on bracket, a health bar, a name tag) and frees it
/// HideAfter seconds later. A TargetLockedMessage (a weapon or MouseAim locking onto this
/// actor) shows it again and restarts the timer. ShowOnReady shows it once when the actor
/// appears; HideAfter 0 keeps it up for good once shown.
/// </summary>
[GlobalClass]
public partial class ShowWhenTargeted : ActorComponent
{
	[Export] public PackedScene? Scene { get; set; }

	/// <summary>Seconds the scene stays up after it was last shown. 0 = never hide.</summary>
	[Export] public double HideAfter { get; set; } = 3.0;

	[Export] public bool ShowOnReady { get; set; } = true;

	private Node? _instance;
	private double _timer;

	public override void OnActorReady()
	{
		if (ShowOnReady) ShowScene();
	}

	public override void OnMessage(ActorMessage message)
	{
		if (message is TargetLockedMessage) ShowScene();
	}

	public override void ProcessTick(double delta)
	{
		if (_instance == null || HideAfter <= 0.0) return;
		_timer -= delta;
		if (_timer <= 0.0) HideScene();
	}

	public override void OnActorDetached() => HideScene();

	private void ShowScene()
	{
		_timer = HideAfter;
		if (IsInstanceValid(_instance) || Scene == null) return;
		_instance = Scene.Instantiate();
		(ActorOwner.Body ?? ActorOwner).AddChild(_instance);
	}

	private void HideScene()
	{
		if (IsInstanceValid(_instance)) _instance!.QueueFree();
		_instance = null;
	}
}
