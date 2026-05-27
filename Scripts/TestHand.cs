using Godot;
using System;
using System.Collections.Generic;

public partial class TestHand : Area2D
{
	private List<Card> hand = new List<Card>();
	[Export] private float offset = 150f;

	public override void _Ready()
	{
		if(GetParent().IsInGroup("Player")) PlayerManager.Instance.SetPlayerHand(this);
		if(GetParent().IsInGroup("Opponent")) OpponentManager.Instance.SetOpponentHand(this);
	}
	
	private void ResizeHand()
	{
		float posX;
		int sign;
		for (int i = 0; i < hand.Count; i++)
		{
			sign = (i % 2 == 0) ? 1 : -1;
			posX = GlobalPosition.X + (i * offset * sign);
			hand[i].SetGlobalPosition(new Vector2(posX, GlobalPosition.Y));
		}
		GD.Print(hand.Count);
	}
	public void AddCard(Card card)
	{
		//card.Owner = this;
		card.ShowFront();
		hand.Add(card);
		ResizeHand();
	}
}
