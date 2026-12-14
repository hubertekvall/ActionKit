#nullable enable
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// A DeltaPieControl filled to the remaining-ammo fraction of its weapon: Weapon if set, else
/// the one of the nearest ancestor IWeaponView (e.g. a WeaponMarker). [Tool] only so the pie
/// keeps drawing in the editor like PieControl does.
/// </summary>
[Tool]
[GlobalClass]
public partial class WeaponAmmoPie : DeltaPieControl
{
	public Weapon? Weapon { get; set; }

	public override void _Ready()
	{
		if (!Engine.IsEditorHint()) Weapon ??= this.FindViewedWeapon();
		SyncValue();
		base._Ready();
	}

	public override void _Process(double delta)
	{
		SyncValue();
		base._Process(delta);
	}

	private void SyncValue()
	{
		if (!IsInstanceValid(Weapon) || Weapon!.MagazineSize <= 0) return;

		var fraction = Weapon.AmmoFraction;
		if (!Mathf.IsEqualApprox(Value, fraction)) Value = fraction;
	}
}
