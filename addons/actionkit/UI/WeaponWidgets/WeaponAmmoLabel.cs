#nullable enable
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// Shows the remaining ammo of its weapon: Weapon if set, else the one of the nearest
/// ancestor IWeaponView (e.g. a WeaponMarker). Padded with zeros to Digits (0 = no padding).
/// </summary>
[GlobalClass]
public partial class WeaponAmmoLabel : Label
{
	[Export] public int Digits { get; set; }

	public Weapon? Weapon { get; set; }

	private int _shownAmmo = -1;

	public override void _Ready()
	{
		Weapon ??= this.FindViewedWeapon();
	}

	public override void _Process(double delta)
	{
		if (!IsInstanceValid(Weapon) || Weapon!.Ammo == _shownAmmo) return;

		_shownAmmo = Weapon.Ammo;
		Text = Digits > 0 ? _shownAmmo.ToString().PadZeros(Digits) : _shownAmmo.ToString();
	}
}
