using Godot;
using System;
using System.Threading.Tasks;

public partial class Blob : CharacterBody2D
{
	private Vector2 _direction;
	private float _speed=60;
	private float _health=3;
	public float Health
	{
		get{return _health;}
		set
		{
			_health = value;
			if(_health<=0)
            {
				Death();
            }
		}
	}



    private Vector2 _pushDirection;
	private int _pushDistance = 520;

	private Sprite2D _sprite;
	private AnimationPlayer _animationPlayer;
	private Area2D _area2D;

	private Player _player;

	public override void _Ready()
	{
		AddToGroup(nameof(Blob));

		_sprite = GetNode<Sprite2D>("Sprite2D");
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_area2D = GetNode<Area2D>("Area2D");

		GetTree().CreateTimer(0).Timeout += () =>
		{
			_player = (Player)GetTree().GetFirstNodeInGroup(nameof(Player));
		};

		_area2D.BodyEntered += OnBodyEntered;
		 _animationPlayer.AnimationFinished += OnAnimationFinished;
	}



    public override void _PhysicsProcess(double delta)
	{
		if (_player != null)
		{
			_direction = (_player.Position - Position).Normalized();
		}

		Velocity = _direction * _speed+_pushDirection;
		MoveAndSlide();
	}

	public void Flash()
	{
		var tween = GetTree().CreateTween();
		tween.TweenProperty(_sprite.Material, "shader_parameter/progress", 1.0, 0.2f);
		tween.TweenProperty(_sprite.Material, "shader_parameter/progress", 0.0, 0.4f);
	}

	public void Push()
	{
		var tween = GetTree().CreateTween();
		var target = (_player.Position - Position).Normalized() * -1 * _pushDistance;
		tween.TweenProperty(this, "_pushDirection", target, 0.1f);
		tween.TweenProperty(this, "_pushDirection", Vector2.Zero, 0.2f);
	}

	private void Death()
	{
		_speed = 0;
		_animationPlayer.CurrentAnimation = "explode";
			
	}
	
	private void OnAnimationFinished(StringName animName)
	{
		if(animName=="explode")
		{
			if (Position.DistanceTo(_player.Position) < 100)
			{
				_player.Stun();
			}
            QueueFree();
        }
        
    }
	
    private void OnBodyEntered(Node2D body)
    {
		Death();
    }

}
