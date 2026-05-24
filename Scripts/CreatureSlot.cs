using Godot;
using System;

public partial class CreatureSlot : Area2D
{
	[Export] public int id;
	[Export] public Sprite2D _background;
	
	public Vector2 stats;
	
	public override void _Ready()
	{
		InitSlots();
		GameManager.Instance.AddSlot(this);
	}

	private void AreaEntered(Node2D other)
	{
		GameManager.Instance.SelectSlot(this);
	}

	private void AreaExited(Node2D other)
	{
		GameManager.Instance.FreeSelectedSlot();
	}

	private void InitSlots()
	{
		if(IsInGroup("Player"))
			_background.Modulate = Colors.LightBlue;
		if (IsInGroup("Opponent"))
			_background.Modulate = Colors.OrangeRed;

	}
}
