#nullable enable
using Godot;
using ActionKit.Weapons;

namespace ActionKit.UI;

// Ammo gauge for a weapon (Weapon if set, else the one of the nearest ancestor IWeaponView,
// e.g. a WeaponMarker): one row of pips that always shows the
// WHOLE magazine across whatever rect the parent gives it, draining right to left.
//
// Each slot is an EmptyPip (the back) with a FullPip on top while the slot has rounds left. Pips
// are always whole: when the magazine has more rounds than fit at MinPipWidth, each pip holds
// several rounds and stays lit until its last one is fired. All pips share one whole-pixel width. At or below
// LowAmmoFraction the fills become LowPip. Each shot also drops a SpentPip over the slot it
// came from (a one-shot effect scene; it's freed after SpentLifetime).
//
// It's a Container, so it sizes like any Godot control: the parent decides the rect (use expand
// flags / custom_minimum_size on this node), and the pip scenes are only looks: their size is
// set here. [Tool] so the editor previews PreviewAmmo of PreviewMagazine.
[Tool]
[GlobalClass]
public partial class WeaponAmmoPips : Container
{
	[Export] public PackedScene? EmptyPip { get; set; }
	[Export] public PackedScene? FullPip { get; set; }
	// Optional: replaces FullPip while ammo is low.
	[Export] public PackedScene? LowPip { get; set; }
	// Optional: one-shot effect dropped over the slot of each spent round.
	[Export] public PackedScene? SpentPip { get; set; }

	[Export] public float MinPipWidth { get; set; } = 4.0f;
	[Export] public float Gap { get; set; } = 2.0f;
	[Export(PropertyHint.Range, "0,1,0.01")] public float LowAmmoFraction { get; set; } = 0.25f;
	[Export] public double SpentLifetime { get; set; } = 0.4;

	[ExportGroup("Editor preview")]
	[Export] public int PreviewMagazine { get => _previewMagazine; set { _previewMagazine = value; ForceRebuild(); } }
	[Export] public int PreviewAmmo { get => _previewAmmo; set { _previewAmmo = value; ForceRebuild(); } }

	private int _previewMagazine = 30;
	private int _previewAmmo = 20;

	public Weapon? Weapon { get => _weapon; set => _weapon = value; }

	private Weapon? _weapon;
	private int _roundsPerPip = 1;
	private Control[] _backs = [];
	private Control?[] _fills = [];
	private bool _low;

	private int Magazine => IsInstanceValid(_weapon) ? _weapon!.MagazineSize : _previewMagazine;
	private int Ammo => IsInstanceValid(_weapon) ? _weapon!.Ammo : _previewAmmo;
	private bool CanShow => EmptyPip != null && FullPip != null && (IsInstanceValid(_weapon) || Engine.IsEditorHint());

	public override void _Ready()
	{
		if (Engine.IsEditorHint()) return;

		_weapon ??= this.FindViewedWeapon();
		if (_weapon != null) _weapon.Fired += OnFired;
	}

	public override void _ExitTree()
	{
		if (IsInstanceValid(_weapon)) _weapon!.Fired -= OnFired;
	}

	public override void _Notification(int what)
	{
		if (what == NotificationSortChildren) Layout();
	}

	private void OnFired()
	{
		// Weapon decrements Ammo before Fired, so Ammo is the index of the round just spent.
		var slot = _weapon!.Ammo / _roundsPerPip;
		RefreshFills();

		if (SpentPip == null || slot >= _backs.Length) return;
		var rect = SlotRect(slot);
		var spent = SpentPip.Instantiate<Control>();
		spent.Position = rect.Position;
		spent.Size = rect.Size;
		spent.PivotOffset = rect.Size / 2.0f;
		AddChild(spent);
		// Bound to this node, so it goes away with the card too.
		CreateTween().TweenCallback(Callable.From(spent.QueueFree)).SetDelay(SpentLifetime);
	}

	// Called on every sort (resize, children added). Rebuilds only when the pip count changes.
	private void Layout()
	{
		if (!CanShow) return;

		var count = PipCount();
		if (count != _backs.Length) Rebuild(count);

		for (var i = 0; i < _backs.Length; i++)
		{
			var rect = SlotRect(i);
			FitChildInRect(_backs[i], rect);
			if (_fills[i] != null) FitChildInRect(_fills[i]!, rect);
		}
	}

	// As many pips as fit at MinPipWidth, but never more than one per round.
	private int PipCount()
	{
		if (Magazine <= 0 || Size.X <= 0.0f) return 0;
		var fit = Mathf.Max(1, (int)((Size.X + Gap) / (MinPipWidth + Gap)));
		_roundsPerPip = Mathf.Max(1, Mathf.CeilToInt(Magazine / (float)fit));
		return Mathf.CeilToInt(Magazine / (float)_roundsPerPip);
	}

	// Every pip gets the same whole-pixel width. The few pixels that don't divide evenly are
	// split as equal margins on both ends instead of making some pips wider.
	private Rect2 SlotRect(int i)
	{
		var count = _backs.Length;
		var gap = Mathf.Round(Gap);
		var width = Mathf.Max(Mathf.Floor((Size.X - gap * (count - 1)) / count), 1.0f);
		var margin = Mathf.Floor((Size.X - (width * count + gap * (count - 1))) / 2.0f);
		return new Rect2(margin + i * (width + gap), 0.0f, width, Mathf.Round(Size.Y));
	}

	// Slot i is lit while any of its rounds are left.
	private bool HasRounds(int i) => Ammo > i * _roundsPerPip;

	private void Rebuild(int count)
	{
		foreach (var child in GetChildren())
		{
			RemoveChild(child);
			child.QueueFree();
		}

		_backs = new Control[count];
		_fills = new Control?[count];
		for (var i = 0; i < count; i++)
		{
			_backs[i] = EmptyPip!.Instantiate<Control>();
			AddChild(_backs[i]);
		}
		_low = false;
		RefreshFills();
	}

	// Frees fills that ran out, adds missing ones, and swaps them all when crossing the low mark.
	private void RefreshFills()
	{
		var low = LowPip != null && Ammo <= Magazine * LowAmmoFraction;
		for (var i = 0; i < _fills.Length; i++)
		{
			var keep = HasRounds(i) && low == _low;
			if (!keep && _fills[i] != null)
			{
				RemoveChild(_fills[i]);
				_fills[i]!.QueueFree();
				_fills[i] = null;
			}

			if (HasRounds(i) && _fills[i] == null)
			{
				_fills[i] = (low ? LowPip! : FullPip!).Instantiate<Control>();
				AddChild(_fills[i]);
			}
		}
		_low = low;
		QueueSort();
	}

	private void ForceRebuild()
	{
		_backs = [];
		_fills = [];
		if (IsInsideTree()) QueueSort();
	}
}
