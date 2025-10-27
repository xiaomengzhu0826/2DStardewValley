using Godot;
using System;

public partial class ResourceUi : Control
{
	private Player _player;
	private HBoxContainer _hBoxContainer;
	private Timer _timer;

	public override void _Ready()
	{
		AddToGroup(nameof(ResourceUi));
		_player = (Player)GetTree().GetFirstNodeInGroup(nameof(Player));
		_hBoxContainer = GetNode<HBoxContainer>("HBoxContainer");
		_timer = GetNode<Timer>("Timer");
		_hBoxContainer.AnchorBottom = 1.2f;
		_hBoxContainer.AnchorTop = 1.2f;
		UpdateResources();
		_timer.Timeout += OnTimeOut;
	}

    private void OnTimeOut()
    {
		TweenAnimation(1.2f);
    }

	public void UpdateResources()
	{
		_timer.Stop();
		foreach (var resource in _player.ResourcesDict.Keys)
		{
			Label label = (Label)_hBoxContainer.GetChild((int)resource).GetChild(0);
			label.Text = _player.ResourcesDict[resource].ToString();
		}
		TweenAnimation(1.0f);
		_timer.Start();
	}

	public void TweenAnimation(float target)
	{
		var tween = GetTree().CreateTween();
		tween.SetParallel();
		tween.TweenProperty(_hBoxContainer, "anchor_bottom", target, 0.5f).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
		tween.TweenProperty(_hBoxContainer, "anchor_top", target, 0.5f).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
	}
	
	public void StopTimer()
    {
        _timer.Stop(); 
    }


}
