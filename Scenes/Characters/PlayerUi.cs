using Godot;
using System;

public partial class PlayerUi : Node2D
{
	private Node2D _tools;
	private Sprite2D _mainSprite;
	private Sprite2D _leftSprite;
	private Sprite2D _rightSprite;
	private Sprite2D _seeds;
	private Timer _timer;

	public override void _Ready()
	{
		_tools = GetNode<Node2D>("Tools");
		_mainSprite = GetNode<Sprite2D>("Tools/Main");
		_leftSprite = GetNode<Sprite2D>("Tools/Left");
		_rightSprite = GetNode<Sprite2D>("Tools/Right");
		_seeds = GetNode<Sprite2D>("Seed");
		_timer = GetNode<Timer>("Timer");
		_timer.Timeout += OnTimeOut;
		_tools.Hide();
		_seeds.Hide();
	}

    private void OnTimeOut()
    {
		_tools.Hide();
		_seeds.Hide();
    }

	public void Reveal(UtilManager.Tools tool)
	{
		_timer.Stop();
		_timer.Start();
		_seeds.Hide();
		_mainSprite.Frame = (int)tool;
		_leftSprite.Frame = Mathf.PosMod((int)tool - 1, Enum.GetValues(typeof(UtilManager.Tools)).Length);
		_rightSprite.Frame = Mathf.PosMod((int)tool + 1, Enum.GetValues(typeof(UtilManager.Tools)).Length);
		_tools.Show();
	}
	
	public void ShowSeed(UtilManager.Seeds seeds)
	{
		_seeds.Show();
		_tools.Hide();
		_timer.Start();
		_seeds.Frame = (int)seeds;
    }


}
