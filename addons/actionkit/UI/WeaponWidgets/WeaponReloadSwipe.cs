#nullable enable
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// A draining reload bar. Put it (with Clip Contents on) in a plain Control that fills the
/// view. Each frame it cuts itself to the part of the reload still left: the whole parent
/// when the reload starts, nothing when it's done. Bar is kept at the parent's full size
/// inside it, so the bar and any text on it get cut off cleanly instead of squashed. The
/// weapon is Weapon if set, else the one of the nearest ancestor IWeaponView.
/// </summary>
[GlobalClass]
public partial class WeaponReloadSwipe : Control
{
	[Export] public Control? Bar { get; set; }

	public Weapon? Weapon { get; set; }

	public override void _Ready()
	{
		Weapon ??= this.FindViewedWeapon();
	}

	public override void _Process(double delta)
	{
		if (GetParent() is not Control parent) return;

		// Progress counts down from 1 to 0 over ReloadTime.
		var left = IsInstanceValid(Weapon) && Weapon!.State == Weapon.WeaponState.Reloading ? (float)Weapon.Progress : 0.0f;

		var fullSize = parent.Size;
		Size = new Vector2(fullSize.X * left, fullSize.Y);
		if (Bar != null) Bar.Size = fullSize;
	}
}
