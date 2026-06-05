using Godot;
using System;

public partial class CreatureSlot : Area2D
{
	[Export] public int id;
	[Export] public Sprite2D _background;
	public Vector2 cardStats;
	public Card summonedCard;
	
	
	public override void _Ready()
	{
		RecolorSlots();
		
		AreaEntered += OnAreaEntered;
		AreaExited += OnAreaExited;
	}

	public override void _Process(double delta)
	{ 
		
	}
	
	private void OnAreaEntered(Node2D other)
	{
		if (cardStats != Vector2.Zero) return;
		
		_background.Modulate = Colors.Blue;
		
		GameManager.Instance.SelectSlot(this);
	}

	private void OnAreaExited(Area2D other)
	{
		if(cardStats != Vector2.Zero) return;
		
		GameManager.Instance.UnselectSlot();
		
		RecolorSlots();		
	}
	
	
	private void RecolorSlots()
	{
		if(IsInGroup("Player"))
			_background.Modulate = Colors.LightBlue;
		if (IsInGroup("Opponent"))
			_background.Modulate = Colors.OrangeRed;

	}

	public void Summon(Card card)
	{
		if(summonedCard != null)return;
		summonedCard = card;
	}

	public void RefreshStats()
	{
		if (summonedCard == null) return;
		
		summonedCard._layout.ChangeStats(cardStats);
		if (cardStats.Y == 0) summonedCard = null; //PIPO MUERE
	}
}
