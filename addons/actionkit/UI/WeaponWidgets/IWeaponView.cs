#nullable enable
using ActionKit.Utilities;
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// A UI node that shows one weapon (WeaponMarker, or your own HUD card/row root). The weapon
/// widgets in this folder look up the nearest ancestor implementing it to find their weapon,
/// so one scene of widgets works for whatever weapon its root is given. Return null once the
/// weapon is freed.
/// </summary>
public interface IWeaponView
{
	Weapon? Weapon { get; }
}

public static class WeaponViewExtensions
{
	/// <summary>The weapon of the nearest ancestor IWeaponView, or null.</summary>
	public static Weapon? FindViewedWeapon(this Node node) => node.FindAncestorOfType<IWeaponView>()?.Weapon;
}
