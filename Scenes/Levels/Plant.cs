using Godot;
using System;
using System.Collections.Generic;

public partial class Plant : StaticBody2D
{
	public class PlantData
	{
    	public Texture2D Texture { get; set; }
    	public float GrowSpeed { get; set; }
		public float MaxAge { get; set; }
		public UtilManager.Resources Resource { get; set; }
	}
	public Vector2I SoilGridCell;

	private Sprite2D _sprite;
	private Area2D _area2D;

	private Player _player;

	private float _age;
	private float _maxAge;
	private float _growSpeed;
	private UtilManager.Resources _plantResource;

	private static readonly Dictionary<UtilManager.Seeds, PlantData> _plantDataDict = new()
	{
		{
			UtilManager.Seeds.CORN, new PlantData
			{
				Texture = GD.Load<Texture2D>("res://Assets/plants/corn.png"),
				GrowSpeed = 0.6f,
				MaxAge=3,
				Resource=UtilManager.Resources.CORN
			}
		},
		{
			UtilManager.Seeds.TOMATO, new PlantData
			{
				Texture = GD.Load<Texture2D>("res://Assets/plants/tomatoes.png"),
				GrowSpeed = 0.6f,
				MaxAge= 3,
				Resource=UtilManager.Resources.TOMATO
			}
		},
		{
			UtilManager.Seeds.PUMPKIN, new PlantData
			{
				Texture = GD.Load<Texture2D>("res://Assets/plants/pumpkin.png"),
				GrowSpeed = 0.4f,
				MaxAge=3,
				Resource=UtilManager.Resources.PUMPKIN
			}
		},
	};

	public override void _Ready()
	{
		AddToGroup(nameof(Plant));
		_sprite = GetNode<Sprite2D>("Sprite2D");
		_area2D = GetNode<Area2D>("Area2D");

		_player = (Player)GetTree().GetFirstNodeInGroup(nameof(Player));

		_area2D.BodyEntered += OnPlayerEntered;
    }

    private void OnPlayerEntered(Node2D body)
    {
        if(_age==_maxAge)
		{
			_player.GetResource(_plantResource);
			QueueFree();
        }
    }

    public void Setup(UtilManager.Seeds seeds,Vector2I gridCoord)
    {
		SoilGridCell = gridCoord;
		_sprite.Texture = _plantDataDict[seeds].Texture;
		_maxAge = _plantDataDict[seeds].MaxAge;
		_growSpeed = _plantDataDict[seeds].GrowSpeed;
		_plantResource = _plantDataDict[seeds].Resource;
    }

	public void Grow(bool watered)
    {
        if(watered)
        {
			_age = Mathf.Min(_age + _growSpeed, _maxAge);
			_sprite.Frame = (int)_age;
        }
    }
}
