using Godot;
using System;

public partial class BuildOverlay : Node2D
{
	[Export] private Vector2I _startGridOffset = new Vector2I(2, 0);

	[Signal] public delegate void OnBuildEventHandler(Vector2I pos, UtilManager.Objects objects);

	// public static void EmitOnBuild(Vector2I pos,UtilManager.Objects objects)
	// {
	// 	Instance.EmitSignal(SignalName.OnBuild,pos, objects);
	// }

	[Signal] public delegate void OnDeleteEventHandler(Vector2I pos);

	// public static void EmitOnDelete(Vector2I pos)
	// {
	// 	Instance.EmitSignal(SignalName.OnDelete,pos);
	// }

	private Sprite2D _sprite2D;

	private Vector2I _currentGridCoords;
	private UtilManager.Objects _currentObject=0;

	private Player _player;

	private float cooldown = .2f; // 每次触发的间隔（秒）
	private float lastTriggerTime = 0f;

	public override void _Ready()
	{
		_player = (Player)GetTree().GetFirstNodeInGroup(nameof(Player));
		_sprite2D = GetNode<Sprite2D>("PreviewSprite");
		_sprite2D.Frame = (int)_currentObject;
		RelocateSprite(_currentObject);
	}

	public override void _Input(InputEvent @event)
	{
		if (_player.Building)
		{
			Vector2I direction = (Vector2I)InputManager.GetInputVector(UtilManager.ControlScheme.P1);

			float currentTime = (float)Time.GetTicksMsec() / 1000f;

			// 如果有方向输入 且 冷却时间已过
			if (direction != Vector2.Zero && currentTime - lastTriggerTime >= cooldown)
			{
				_currentGridCoords += direction;
				Position = _currentGridCoords * UtilManager.TILE_SIZE;
				lastTriggerTime = currentTime;
			}


			if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.ACTION))
			{
				if(_player.ResourcesDict[UtilManager.Resources.WOOD]>=1)
                {
					EmitSignal(SignalName.OnBuild, _currentGridCoords, (int)_currentObject);
					_player.GetResource(UtilManager.Resources.WOOD,-1);
                }
				
			}
			if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.UI_TEXT_BACKSPACE))
			{
				EmitSignal(SignalName.OnDelete, _currentGridCoords);
			}
			if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.TOOL_FORWARD) || InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.TOOL_BACKWARD))
            {
				var toggleDir = InputManager.GetToolAxis(UtilManager.ControlScheme.P1);
				_currentObject = (UtilManager.Objects)Mathf.PosMod((int)_currentObject + toggleDir, Enum.GetValues(typeof(UtilManager.Objects)).Length);
				_sprite2D.Frame = (int)_currentObject;
				RelocateSprite(_currentObject);
            }
			if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.UI_CANCEL))
			{
				_player.Building = false;
				_player.CanMove = true;
				Hide();
				((ResourceUi)GetTree().GetFirstNodeInGroup(nameof(ResourceUi))).TweenAnimation(1.2f);
			}

		}
	}

	public void Reveal(Vector2 pos)
	{
		Show();
		_currentGridCoords = new Vector2I((int)pos.X / UtilManager.TILE_SIZE, (int)pos.Y / UtilManager.TILE_SIZE) + _startGridOffset;
		Position = _currentGridCoords * UtilManager.TILE_SIZE;
	}

	private void RelocateSprite(UtilManager.Objects objects)
    {
		if (objects == UtilManager.Objects.WALLS || objects == UtilManager.Objects.DOOR)
		{
			_sprite2D.Offset = new Vector2(8, 8);
		}
		else
        {
            _sprite2D.Offset = new Vector2(16, 16);
        }
    }


}
