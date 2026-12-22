#nullable enable
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// A circle outline fitted to the control's rect (half the shorter side) that pops out by
/// PulseRadius each time its weapon fires and eases back, blending from RestColor to
/// PulseColor along the way. The weapon is Weapon if set, else the one of the nearest
/// ancestor IWeaponView (e.g. a WeaponMarker).
/// </summary>
[Tool]
[GlobalClass]
public partial class WeaponFirePulse : Control
{
	[Export] public float PulseRadius { get; set; } = 10.0f;
	[Export] public float EasingSpeed { get; set; } = 10.0f;
	[Export] public float StrokeWidth { get; set; } = 2.0f;
	[Export] public Color RestColor { get; set; } = new(1.0f, 1.0f, 1.0f, 0.4f);
	[Export] public Color PulseColor { get; set; } = Colors.White;
	[Export] public bool AntiAliased { get; set; } = true;

	public Weapon? Weapon { get; set; }

	// 0 = at rest, 1 = fully pulsed.
	private float _pulse;

	public override void _Ready()
	{
		if (Engine.IsEditorHint()) return;
		Weapon ??= this.FindViewedWeapon();
		if (Weapon == null) return;

		Weapon.Fired += Pulse;
		// A view spawned by the shot that starts a burst comes in after its Fired went out.
		if (Weapon.State == Weapon.WeaponState.Firing) Pulse();
	}

	public override void _ExitTree()
	{
		if (IsInstanceValid(Weapon)) Weapon!.Fired -= Pulse;
	}

	public void Pulse() => _pulse = 1.0f;

	public override void _Process(double delta)
	{
		// Redraw every frame in the editor so inspector tweaks show up immediately.
		if (Engine.IsEditorHint()) QueueRedraw();
		if (_pulse <= 0.0f) return;

		_pulse = Mathf.Lerp(_pulse, 0.0f, Mathf.Clamp(EasingSpeed * (float)delta, 0.0f, 1.0f));
		if (_pulse < 0.001f) _pulse = 0.0f;
		QueueRedraw();
	}

	public override void _Draw()
	{
		var radius = Mathf.Max(Mathf.Min(Size.X, Size.Y) / 2.0f - StrokeWidth / 2.0f, 0.0f);
		DrawArc(Size / 2.0f, radius + PulseRadius * _pulse, 0.0f, Mathf.Tau, 65,
			RestColor.Lerp(PulseColor, _pulse), StrokeWidth, AntiAliased);
	}
}
