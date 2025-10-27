using Godot;
using System;

//[Tool]
public partial class SimpleObject : StaticBody2D
{
	private Sprite2D _decoration;
	private CollisionShape2D _collision;

	private int _size;
	private int _style;

	public override void _Ready()
	{
		_decoration = GetNode<Sprite2D>("Decoration");
		_collision = GetNode<CollisionShape2D>("CollisionShape2D");
		_size = GD.RandRange(0, _decoration.Hframes - 1);
		_style = GD.RandRange(0, _decoration.Vframes - 1);
		_decoration.FrameCoords = new Vector2I(_size, _style);

		if(_size<2)
        {
			_collision.Disabled = true;
			ZIndex = -1;
        }
	}


}
