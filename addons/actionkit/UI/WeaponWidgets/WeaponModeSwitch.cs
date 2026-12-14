#nullable enable
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// Shows a fresh instance of the scene for its weapon's Mode as its only child, and swaps it
/// whenever the mode changes. Put it on a container (e.g. a MarginContainer) so the instance
/// is stretched to fill it. A mode without a scene shows nothing. The weapon is Weapon if set,
/// else the one of the nearest ancestor IWeaponView (e.g. a WeaponMarker).
/// </summary>
[GlobalClass]
public partial class WeaponModeSwitch : Control
{
	[Export] public PackedScene? AutoScene { get; set; }
	[Export] public PackedScene? ManualScene { get; set; }
	[Export] public PackedScene? OffScene { get; set; }

	public Weapon? Weapon { get; set; }

	private Node? _shown;

	public override void _Ready()
	{
		Weapon ??= this.FindViewedWeapon();
		if (Weapon == null) return;

		Weapon.ModeChanged += ShowMode;
		ShowMode(Weapon.Mode);
	}

	public override void _ExitTree()
	{
		if (IsInstanceValid(Weapon)) Weapon!.ModeChanged -= ShowMode;
	}

	private void ShowMode(Weapon.WeaponMode mode)
	{
		if (IsInstanceValid(_shown)) _shown!.QueueFree();
		var scene = mode switch
		{
			Weapon.WeaponMode.Auto => AutoScene,
			Weapon.WeaponMode.Manual => ManualScene,
			_ => OffScene,
		};
		_shown = scene?.Instantiate();
		if (_shown != null) AddChild(_shown);
	}
}
