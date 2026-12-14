#nullable enable
using ActionKit.Weapons;
using Godot;

namespace ActionKit.UI;

/// <summary>
/// Shows the state of its weapon (Weapon if set, else the one of the nearest ancestor
/// IWeaponView), typed out letter by letter whenever the text changes. Typing uses
/// VisibleCharacters, so Text is only assigned when the status itself changes.
/// </summary>
[GlobalClass]
public partial class WeaponStatusLabel : Label
{
	[Export] public float LettersPerSecond { get; set; } = 40.0f;

	[ExportGroup("Texts")]
	[Export] public string ReadyText { get; set; } = "ONLINE";
	[Export] public string FiringText { get; set; } = "FIRING";
	[Export] public string ReloadingText { get; set; } = "RELOADING";
	[Export] public string ReleasedText { get; set; } = "ONLINE";
	[Export] public string DisabledText { get; set; } = "OFFLINE";

	public Weapon? Weapon { get; set; }

	private string _status = "";
	private float _letterIndex;

	public override void _Ready()
	{
		Weapon ??= this.FindViewedWeapon();
	}

	public override void _Process(double delta)
	{
		if (!IsInstanceValid(Weapon)) return;

		var status = StatusText(Weapon!.State);
		if (status != _status)
		{
			_status = status;
			_letterIndex = 0.0f;
			Text = status;
			VisibleCharacters = 0;
		}

		if (_letterIndex >= _status.Length) return;

		_letterIndex = Mathf.Min(_letterIndex + LettersPerSecond * (float)delta, _status.Length);
		if ((int)_letterIndex != VisibleCharacters) VisibleCharacters = (int)_letterIndex;
	}

	private string StatusText(Weapon.WeaponState state) => state switch
	{
		Weapon.WeaponState.Ready => ReadyText,
		Weapon.WeaponState.Firing => FiringText,
		Weapon.WeaponState.Reloading => ReloadingText,
		Weapon.WeaponState.Released => ReleasedText,
		Weapon.WeaponState.Disabled => DisabledText,
		_ => "",
	};
}
