#nullable enable
using System;
using Godot;

namespace ActionKit.Utilities;

/// <summary>
/// Copies the chosen axes of TargetNode's global position onto its parent every frame. With
/// TargetGroup set, TargetNode is (re)picked as the first node in that group whenever it's
/// missing or freed, e.g. to follow a player that spawns late or respawns.
/// </summary>
[GlobalClass]
public partial class CopyPosition : Node
{
	[Flags]
	public enum Dimensions : uint
	{
		X = 1,
		Y = 2,
		Z = 4,
	}

	[Export(PropertyHint.Flags)] public Dimensions CopyDimensions { get; set; }
	[Export] public Node3D? TargetNode { get; set; }

	/// <summary>Group to pick TargetNode from when it's unset or freed. Empty = only use TargetNode.</summary>
	[Export] public StringName TargetGroup { get; set; } = "";

	private Node3D? _parent;

	public override void _Ready()
	{
		_parent = GetParentOrNull<Node3D>();
	}

	public override void _Process(double delta)
	{
		if (!IsInstanceValid(TargetNode) && !TargetGroup.IsEmpty)
			TargetNode = GetTree().GetFirstNodeInGroup(TargetGroup) as Node3D;
		if (_parent == null || !IsInstanceValid(TargetNode)) return;

		var position = _parent.GlobalPosition;

		if ((CopyDimensions & Dimensions.X) != 0) position.X = TargetNode.GlobalPosition.X;
		if ((CopyDimensions & Dimensions.Y) != 0) position.Y = TargetNode.GlobalPosition.Y;
		if ((CopyDimensions & Dimensions.Z) != 0) position.Z = TargetNode.GlobalPosition.Z;

		_parent.GlobalPosition = position;
	}
}
