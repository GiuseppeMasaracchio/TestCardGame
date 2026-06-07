using Godot;
using System;

public partial class TurnTimer : Control
{
	[Export] private Timer _timer;
	[Export] private Label _label;
	[Export] private Control barsContainer;
	
	private Sprite2D[] _bars = new Sprite2D[9];
	private int time = 60;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_timer.Timeout += RemoveBar;
		
		GameManager.Instance.SetTurnTimer(this);
	}
	

	public override void _Input(InputEvent @event)
	{
		if (@event is not InputEventMouseButton mb) return;
		
		if(!GameManager.Instance.GetTurn()) return;
		
		if (mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			GameManager.Instance.EndTurn();
		}
	}

	private void InitBars()
	{
		var tempBars = barsContainer.GetChildren();

		for (int i = 0; i < tempBars.Count - 1; i++)
		{
			_bars[i] = tempBars[i] as  Sprite2D;
		}
	}

	public void ChangeWaitTime(float newTime)
	{
		_timer.WaitTime = newTime;
	}


	private void RemoveBar()
	{
		if (_bars.Length <= 0) return;
		
		_bars[_bars.Length].SetVisible(false);
		ChangeLabel();
	}
	
	private void ChangeLabel()
	{
		if (time <= 0) return;
		
		time -= 10;
		_label.Text = time.ToString();
	}

	public void ResetTimer()
	{
		_timer.Stop();
		ResetBars();
		_timer.Start();

	}

	private void ResetBars()
	{
		foreach(Sprite2D bar in _bars)
			bar.SetVisible(true);
	}

	public void StopTimer()
	{
		_timer.Stop();
	}
}
