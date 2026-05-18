using Godot;
using System;

public partial class CreatureSlot : Control
{
	[Export] private Card[] _slots;
	public override void _Ready()
	{
		if(IsInGroup("Player")) GameManager.Instance.InitPlayerSlots(_slots);
		
		if(IsInGroup("Opponent")) GameManager.Instance.InitOpponentSlots(_slots);
	}

	public override void _Process(double delta)
	{ 
		
	}
	
}
