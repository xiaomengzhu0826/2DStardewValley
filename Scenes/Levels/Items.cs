using Godot;
using System;
using System.Collections.Generic;

public partial class Items : StaticBody2D
{
	[Export] private Sprite2D _sprite2D;
	[Export] private CollisionShape2D _collision;

	public static readonly Dictionary<UtilManager.Objects, Vector2> _collisionDict = new()
	{
		{ UtilManager.Objects.PLANT, new Vector2(32,60) },
		{ UtilManager.Objects.BED, new Vector2(64,48) },
		{ UtilManager.Objects.SHELF, new Vector2(116,44) },
		{ UtilManager.Objects.TABLE, new Vector2(116,44) },
		{ UtilManager.Objects.CARPET, new Vector2(128,128) },
	};
	
	public override void _Ready()
	{
		AddToGroup(nameof(Items));
	}

	public void Setup(UtilManager.Objects objects)
	{
		_sprite2D.Frame = (int)objects;
		var collisionShape = new RectangleShape2D();
		collisionShape.Size = _collisionDict[objects];
		_collision.Shape = collisionShape;
		if (objects == UtilManager.Objects.CARPET)
		{
			_collision.Disabled = true;
		}
	}
	
	public bool CanDelete(Vector2I pos)
    {
		var shape = new Rect2(Position, ((RectangleShape2D)_collision.Shape).Size);
		return shape.HasPoint(pos * UtilManager.TILE_SIZE + new Vector2I(0, 0));
    }


}
