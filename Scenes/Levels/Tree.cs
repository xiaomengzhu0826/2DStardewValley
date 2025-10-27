using Godot;
using System;

public partial class Tree : StaticBody2D
{
	private static readonly Texture2D _appleTextrue= GD.Load<Texture2D>("res://Assets/plants/apple.png");

	private Sprite2D _sprite;
	private Sprite2D _stump;
	private Sprite2D _shadow;
	private CollisionShape2D _collisionShape2D;
	private Node2D _applesPositions;
	private Node2D _apples;

	private Player _player;

	private float _health = 3;
	public float Health
	{
		get { return _health; }
		set
		{
			_health = value;
			if (_health <= 0)
			{
				_sprite.Hide();
				_stump.Show();
				_shadow.Hide();
				var shape = new RectangleShape2D();
				shape.Size = new Vector2(48, 24);
				_collisionShape2D.Shape = shape;
				_player.GetResource(UtilManager.Resources.WOOD, GD.RandRange(2, 4));
				//_collisionShape2D.Position = new Vector2(0, 0);
			}
		}
	}

	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		_stump = GetNode<Sprite2D>("Stump");
		_shadow = GetNode<Sprite2D>("Shadows");
		_collisionShape2D = GetNode<CollisionShape2D>("CollisionShape2D");
		_applesPositions = GetNode<Node2D>("ApplePositions");
		_apples = GetNode<Node2D>("Apples");

		_sprite.Frame = GD.RandRange(0, 1);
		AddToGroup(nameof(Tree));
		_stump.Hide();
		CreateApples(GD.RandRange(0, 2));
		_player = (Player)GetTree().GetFirstNodeInGroup(nameof(Player));
	}
	
	public void GetApple()
    {
        if(_apples.GetChildren().Count>0)
        {
			_apples.GetChildren().PickRandom().QueueFree();
			_player.GetResource(UtilManager.Resources.APPLE);
        }
    }

	public void Flash()
	{
		var tween = GetTree().CreateTween();
		tween.TweenProperty(_sprite.Material, "shader_parameter/progress", 1.0, 0.2f);
		tween.TweenProperty(_sprite.Material, "shader_parameter/progress", 0.0, 0.4f);
	}

	private void CreateApples(int num)
	{
		if (_health > 0)
		{
			var appleMarkers = _applesPositions.GetChildren().Duplicate(true);
			for (int i = 0; i < num; i++)
			{
				int index = GD.RandRange(0, appleMarkers.Count - 1);
				Node2D posMarker = (Node2D)appleMarkers[index];
				appleMarkers.RemoveAt(index);
				var sprite = new Sprite2D();
				sprite.Texture = _appleTextrue;
				sprite.Scale = new Vector2(4, 4);
				_apples.AddChild(sprite);
				sprite.Position = posMarker.Position;
			}
		}
	}
	
	public void Reset()
	{
		foreach (var apple in _apples.GetChildren())
		{
			apple.QueueFree();
		}
        CreateApples(GD.RandRange(0, 2));
    }
}
