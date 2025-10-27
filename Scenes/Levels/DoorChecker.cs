using Godot;
using System;

public partial class DoorChecker : Area2D
{
	[Signal] public delegate void OnChangeDoorEventHandler(Vector2I gridCoords, bool open);

	// public static void EmitOnChangeDoor(Vector2I gridCoords,bool open)
	// {
	// 	Instance.EmitSignal(SignalName.OnChangeDoor,gridCoords,open);
	// }
	public Vector2I DoorCoords;

	public override void _Ready()
	{
		AddToGroup(nameof(DoorChecker));
		BodyEntered += OnPlayerEntered;
		BodyExited += OnPlayerExited;
	}

	public override void _ExitTree()
	{
		BodyEntered -= OnPlayerEntered;
		BodyExited -= OnPlayerExited;
	}

	public void Setup(Vector2I pos)
	{
		DoorCoords = pos;
		Position = new Vector2(pos.X * UtilManager.TILE_SIZE + UtilManager.TILE_SIZE / 2, pos.Y * UtilManager.TILE_SIZE + UtilManager.TILE_SIZE / 2);
	}


	private void OnPlayerEntered(Node2D body)
	{
		EmitSignal(SignalName.OnChangeDoor, DoorCoords,true);
	}

	private void OnPlayerExited(Node2D body)
	{
		EmitSignal(SignalName.OnChangeDoor, DoorCoords,false);
	}

}
