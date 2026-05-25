using Godot;
using System;

public partial class CreatureSlot : Area2D
{
	[Export] public int id;
	[Export] public Sprite2D _background;
	
	
	public override void _Ready()
	{
		InitSlots();
		
		AreaEntered += OnAreaEntered;
		AreaExited += OnAreaExited;
	}

	public override void _Process(double delta)
	{ 
		
	}
	
	private void OnAreaEntered(Node2D other)
	{
		
		_background.Modulate = Colors.Blue;
		
		GameManager.Instance.SelectSlot(this);
	}

	private void OnAreaExited(Area2D other)
	{
		GameManager.Instance.UnselectSlot();
		
		InitSlots();		
	}
	
	
	private void InitSlots()
	{
		if(IsInGroup("Player"))
			_background.Modulate = Colors.LightBlue;
		if (IsInGroup("Opponent"))
			_background.Modulate = Colors.OrangeRed;

	}
}
