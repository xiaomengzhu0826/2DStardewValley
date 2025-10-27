using Godot;
using System;

public partial class FishGame : Control
{
	private TextureRect _fishRect;
	private Player _player;

	public override void _Ready()
	{
		_fishRect = GetNode<TextureRect>("FishRect");
		GetTree().CreateTimer(0).Timeout+= () =>
		{
			_player = (Player)GetTree().GetFirstNodeInGroup("Player");
		};
		var tween = GetTree().CreateTween();
		tween.SetLoops();
		tween.TweenProperty(_fishRect, "offset_left", 80, 1);
		tween.TweenProperty(_fishRect, "offset_left", 0, .5);
		tween.TweenProperty(_fishRect, "offset_right", -80, 1);
		tween.TweenProperty(_fishRect, "offset_right", 0, .5);


	}
	
	
	public bool GetFish()
    {
		if (_fishRect.OffsetLeft < 20 && _fishRect.OffsetRight > -20)
		{
			_player.GetResource(UtilManager.Resources.FISH);
			return true;
		}
		else
        {
			return false;
        }
    }


}
