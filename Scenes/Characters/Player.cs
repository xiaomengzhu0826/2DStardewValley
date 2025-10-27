using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
	[Export] private float _speed = 200f;

	[Signal] public delegate void OnToolInteractEventHandler(UtilManager.Tools tool, Vector2 position);

	// public static void EmitOnToolInteract(UtilManager.Tools tool)
	// {
	// 	Instance.EmitSignal(SignalName.OnToolInteract,tool);
	// }
	[Signal] public delegate void OnSeedInteractEventHandler(UtilManager.Seeds seed, Vector2 position);

	// public static void EmitOnSeedInteract(UtilManager.Seeds seed,Vector2 position)
	// {
	// 	Instance.EmitSignal(SignalName.OnSeedInteract,seed,position);
	// }

	[Signal] public delegate void OnBuildModeEventHandler();

	// public static void EmitOnBuildMode()
	// {
	// 	Instance.EmitSignal(SignalName.OnBuildMode);
	// }
	public bool Building;
	public bool CanMove = true;

	private AnimationTree _animationTree;
	private AnimationNodeStateMachinePlayback _moveStateMachine;
	private AnimationNodeStateMachinePlayback _toolStateMachine;

	private Vector2 _direction;
	private Vector2 _lastDirection;
	private UtilManager.Tools _currentTool = UtilManager.Tools.HOE;
	private UtilManager.Seeds _currentSeed = UtilManager.Seeds.CORN;
	private float _toolOffset = 64f;
	private bool _fishing = false;

	public readonly Dictionary<UtilManager.Tools, string> ToolsDict = new()
	{
		{ UtilManager.Tools.HOE, "hoe"},
		{ UtilManager.Tools.AXE, "axe"},
		{ UtilManager.Tools.WATER, "water"},
		{ UtilManager.Tools.SWORD, "sword"},
		{ UtilManager.Tools.FISH, "fish"},
	};

	public readonly Dictionary<UtilManager.Resources, int> ResourcesDict = new()
	{
		{ UtilManager.Resources.APPLE, 20},
		{ UtilManager.Resources.WOOD, 100},
		{ UtilManager.Resources.FISH, 2},
		{ UtilManager.Resources.TOMATO, 2},
		{ UtilManager.Resources.CORN, 3},
		{ UtilManager.Resources.PUMPKIN, 4},
	};

	private PlayerUi _playerUi;
	private Timer _walkTimer;
	private Timer _stunTimer;
	private Timer _fishDelayTimer;
	private FishGame _fishGame;
	private ResourceUi _resourceUi;

	public override void _Ready()
	{
		AddToGroup(nameof(Player));
		_animationTree = GetNode<AnimationTree>("AnimationTree");
		_moveStateMachine = (AnimationNodeStateMachinePlayback)_animationTree.Get("parameters/MoveStateMachine/playback");
		_toolStateMachine = (AnimationNodeStateMachinePlayback)_animationTree.Get("parameters/ToolStateMachine/playback");

		_playerUi = GetNode<PlayerUi>("PlayerUI");
		_walkTimer = GetNode<Timer>("%WalkTimer");
		_stunTimer = GetNode<Timer>("%StunTimer");
		_fishDelayTimer = GetNode<Timer>("%FishDelayTimer");
		_fishGame = GetNode<FishGame>("%FishGame");
		GetTree().CreateTimer(0).Timeout+= () =>
		{
			_resourceUi = (ResourceUi)GetTree().GetFirstNodeInGroup(nameof(ResourceUi));
		};
		

		_walkTimer.Timeout += OnWalkTimerTimeout;
		_stunTimer.Timeout += OnStunTimerTimeout;
		_animationTree.AnimationFinished += OnAnimationTreeFinished;
		_fishGame.Hide();
	}

	private void OnStunTimerTimeout()
	{
		CanMove = true;
	}

	private void OnWalkTimerTimeout()
	{
		AudioManager.Instance.PlaySpecialSFX(AudioManager.Sound.STEP);
	}

	private void OnAnimationTreeFinished(StringName animName)
	{
		if (!_fishing)
		{
			CanMove = true;
		}
		else
		{
			_animationTree.Set("parameters/FishBlend/blend_amount", 1);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_direction != Vector2.Zero)
		{
			_lastDirection = _direction;
		}
		if(Building)
        {
			return;
        }
		if (CanMove)
		{
			SetAnimation();
			_direction = InputManager.GetInputVector(UtilManager.ControlScheme.P1);
		}
		else if (_fishing)
		{
			GetFishingInput();
			return;
		}
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.TOOL_FORWARD) || InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.TOOL_BACKWARD))
		{
			var toggleDir = InputManager.GetToolAxis(UtilManager.ControlScheme.P1);
			_currentTool = (UtilManager.Tools)Mathf.PosMod((int)_currentTool + toggleDir, Enum.GetValues(typeof(UtilManager.Tools)).Length);
			_playerUi.Reveal(_currentTool);

		}
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.SEED_TOGGLE))
		{
			_currentSeed = (UtilManager.Seeds)Mathf.PosMod((int)_currentSeed + 1, Enum.GetValues(typeof(UtilManager.Seeds)).Length);
			_playerUi.ShowSeed(_currentSeed);

		}
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.PLANT))
		{
			EmitSignal(SignalName.OnSeedInteract, (int)_currentSeed, GlobalPosition );
			CanMove = false;
			_direction = Vector2.Zero;
			GetTree().CreateTimer(0.5f).Timeout += () =>
			{
				CanMove = true;
			};
		}
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.ACTION))
		{
			_animationTree.Set("parameters/OneShot/request", Variant.From(AnimationNodeOneShot.OneShotRequest.Fire));
			_toolStateMachine.Travel(ToolsDict[_currentTool]);
			CanMove = false;
			if (_currentTool == UtilManager.Tools.HOE || _currentTool == UtilManager.Tools.WATER)
			{
				var _ = ((Func<Task>)(async () =>
				{
					await ToSignal(_animationTree, AnimationPlayer.SignalName.AnimationFinished);
					//EmitSignal(SignalName.OnToolInteract, (int)_currentTool, GlobalPosition + _lastDirection * _toolOffset);
					EmitSignal(SignalName.OnToolInteract, (int)_currentTool, GlobalPosition);
				}))();

			}
			else if (_currentTool == UtilManager.Tools.FISH && _fishing == false)
			{
				_fishing = true;
				_fishDelayTimer.Start();
				// 			_animationTree.AnimationFinished += (name) => {
				// // 动画播放完的逻辑
				// 			};
				var _ = ((Func<Task>)(async () =>
				{
					await ToSignal(_animationTree, AnimationPlayer.SignalName.AnimationFinished);
					EmitSignal(SignalName.OnToolInteract, (int)_currentTool, GlobalPosition + _lastDirection * _toolOffset * 2);
					_fishGame.Show();
				}))();
			}
			if (_currentTool == UtilManager.Tools.HOE)
			{
				AudioManager.Instance.PlaySFX(AudioManager.Sound.HOE);
			}
			if (_currentTool == UtilManager.Tools.WATER)
			{
				AudioManager.Instance.PlaySFX(AudioManager.Sound.WATER);
			}

			if (_currentTool == UtilManager.Tools.FISH)
			{
				AudioManager.Instance.PlaySFX(AudioManager.Sound.FISH);
			}
		}
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.BUILD))
		{
			Building = true;
			CanMove = false;
			EmitSignal(SignalName.OnBuildMode);
			_direction = Vector2.Zero;
			_moveStateMachine.Travel("Idle");
			_animationTree.Set("parameters/MoveStateMachine/Idle/blend_position", Vector2.Down);
			
        }
		if (Velocity != Vector2.Zero)
		{
			if (_walkTimer.TimeLeft == 0)
			{
				_walkTimer.Start();
			}
		}
		else
		{
			_walkTimer.Stop();
		}
		Velocity = _direction * _speed * Convert.ToInt32(CanMove); ;
		MoveAndSlide();
	}

	private void GetFishingInput()
	{
		_direction = InputManager.GetInputVector(UtilManager.ControlScheme.P1);
		if (_direction != Vector2.Zero && _fishDelayTimer.TimeLeft == 0)
		{
			StopFishing();
		}
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.ACTION))
		{
			if (_fishGame.GetFish())
			{
				StopFishing();
			}
		}
	}

	private void SetAnimation()
	{
		if (_direction != Vector2.Zero)
		{
			_moveStateMachine.Travel("Move");
			Vector2 directionAnimation = new Vector2(Mathf.Round(_direction.X), Mathf.Round(_direction.Y));
			_animationTree.Set("parameters/MoveStateMachine/Idle/blend_position", directionAnimation);
			_animationTree.Set("parameters/MoveStateMachine/Move/blend_position", directionAnimation);
			foreach (var state in ToolsDict.Values)
			{
				_animationTree.Set("parameters/ToolStateMachine/" + state + "/blend_position", directionAnimation);
			}
			_animationTree.Set("parameters/FishingBlendSpace/blend_position", directionAnimation);
		}
		else
		{
			_moveStateMachine.Travel("Idle");
		}
	}

	public void AxeSwordSwing()
	{
		if (_currentTool == UtilManager.Tools.AXE || _currentTool == UtilManager.Tools.SWORD)
		{
			AudioManager.Instance.PlaySFX(AudioManager.Sound.AXE);
		}
		EmitSignal(SignalName.OnToolInteract, (int)_currentTool, GlobalPosition + _lastDirection * _toolOffset);
	}

	public void Stun()
	{
		GD.Print("Stun | Player");
		CanMove = false;
		_stunTimer.Start();
	}

	public void StopFishing()
	{
		_fishing = false;
		CanMove = true;
		_animationTree.Set("parameters/FishBlend/blend_amount", 0);
		_fishGame.Hide();
	}

	public void GetResource(UtilManager.Resources resource,int amount=1)
    {
		ResourcesDict[resource] += amount;
		_resourceUi.UpdateResources();
    }
}
