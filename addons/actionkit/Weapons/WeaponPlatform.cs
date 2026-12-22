#nullable enable
using ActionKit.Utilities;
using Godot;

namespace ActionKit.Weapons;

/// <summary>
/// A slot a weapon sits in. Place it where the weapon should go and put the weapon scene
/// under it as a child; SetWeapon swaps that child at runtime (loadout screens, pickups).
/// MaxSize is the biggest Weapon.Size the slot takes; smaller weapons fit too.
///
/// Hotkey is the number key that WeaponHotkeys binds to the weapon's mode; 0 means no key.
/// With AutoHotkey on (the default) it's numbered for you: the actor's platforms count 1, 2,
/// 3... in scene tree order, so move a platform up or down in the tree to change its number.
/// Platforms past 9 get no usable key. SortOrder is free for UI to sort weapon displays by.
/// </summary>
[GlobalClass]
public partial class WeaponPlatform : Node3D
{
	[Export] public int SortOrder { get; set; }

	/// <summary>Number the platform by its place among the actor's platforms. Off: use Hotkey as set.</summary>
	[Export] public bool AutoHotkey { get; set; } = true;

	[Export(PropertyHint.Range, "0,9")] public int Hotkey { get; set; }

	/// <summary>The biggest weapon this slot takes.</summary>
	[Export] public Weapon.WeaponSize MaxSize { get; set; } = Weapon.WeaponSize.Capital;

	public Weapon? Weapon { get; private set; }

	// _EnterTree, not _Ready: the weapon under this platform is ready (and may already show its
	// HUD marker) before the platform's own _Ready runs.
	public override void _EnterTree()
	{
		if (!AutoHotkey || Engine.IsEditorHint()) return;
		var actor = this.FindAncestorOfType<Actor>();
		Hotkey = actor == null ? 0 : actor.FindDescendantsOfType<WeaponPlatform>().IndexOf(this) + 1;
	}

	public override void _Ready()
	{
		foreach (var child in GetChildren())
			if (child is Weapon weapon)
				Weapon = weapon;
	}

	public bool Fits(Weapon weapon) => weapon.Size <= MaxSize;

	/// <summary>
	/// Frees the current weapon and mounts the new one (null leaves the platform empty).
	/// Returns false and changes nothing if the weapon is too big for this slot.
	/// </summary>
	public bool SetWeapon(Weapon? weapon)
	{
		if (weapon != null && !Fits(weapon)) return false;

		var actor = this.FindAncestorOfType<Actor>();

		if (Weapon != null)
		{
			actor?.Weapons.Remove(Weapon);
			RemoveChild(Weapon);
			Weapon.QueueFree();
		}

		Weapon = weapon;
		if (weapon == null) return true;

		weapon.Spawner ??= actor;
		AddChild(weapon);
		actor?.Weapons.Add(weapon);
		return true;
	}
}
