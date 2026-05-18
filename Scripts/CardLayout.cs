using Godot;
using System;

public partial class CardLayout : Node2D
{
	private enum labels
	{
		name,
		dmg,
		hp
	};
	[Export] private Label[] _allLabels;
	[Export] private GridContainer _effectsContainer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ChangeNameLabel(string newName)
	{
		_allLabels[(int)labels.name].Text = newName;
	}

	public void ChangeStats(Vector2 newStats)
	{
		_allLabels[(int)labels.dmg].Text = $"{newStats.X}";
		_allLabels[(int)labels.hp].Text = $"{newStats.Y}";
	}


	public void ChangeEffects()
	{
		return;
	}
}
