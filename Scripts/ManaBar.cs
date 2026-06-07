using Godot;
using System;

public partial class ManaBar : Control
{
	[Export] private Label _label;
	[Export] private Sprite2D[] _bars = new Sprite2D[4];

	private int currentMana = 1;
	private Color tempColor;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (GetParent().IsInGroup("Player")) tempColor = Colors.Blue;
		if(GetParent().IsInGroup("Opponent")) tempColor = Colors.Red;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void UpdateBarsNumber(int idx)
	{
		_label.Text = idx.ToString();
		
		for (int i = 0; i < _bars.Length; i++)
		{
			if (i < idx) _bars[i].SetVisible(true);
			else _bars[i].SetVisible(false);
		}
		
		currentMana = idx;
	}

	public void UseMana(int idx)
	{
		if (idx == 0 || idx > currentMana) return;
		
		for (; currentMana > idx; currentMana--)
		{
			_bars[currentMana].Modulate = Colors.DarkBlue;
		}
	}
}
