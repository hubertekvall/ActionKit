#nullable enable
using System.Collections.Generic;
using ActionKit.Components;
using ActionKit.Utilities;
using Godot;

namespace ActionKit.Weapons;

/// <summary>
/// Goes on the player's actor. Number keys 1-9 toggle the weapon on the WeaponPlatform with
/// that Hotkey between Auto and Manual, or cycle Auto → Manual → Off with IncludeOff.
/// </summary>
[GlobalClass]
public partial class WeaponHotkeys : ActorComponent
{
	/// <summary>Also step through Off (Auto → Manual → Off) instead of toggling Auto ↔ Manual.</summary>
	[Export] public bool IncludeOff { get; set; }

	private List<WeaponPlatform> _platforms = [];

	public override void OnActorReady()
	{
		_platforms = ActorOwner.FindDescendantsOfType<WeaponPlatform>();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Enabled || @event is not InputEventKey { Pressed: true, Echo: false } key) return;

		var number = (long)key.PhysicalKeycode - (long)Key.Key0;
		if (number < 1 || number > 9) return;

		foreach (var platform in _platforms)
		{
			if (platform.Hotkey != number || platform.Weapon is not { } weapon) continue;
			if (IncludeOff) weapon.CycleMode();
			else weapon.ToggleMode();
		}
	}
}
