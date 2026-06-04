using Godot;
using System;
using System.Collections.Generic;

public partial class TestHand : Area2D
{
	private List<Card> hand = new List<Card>();
	[Export] private float offset = 145f;

	[Export] private PlayerManager _pManager;
	[Export] private OpponentManager _oManager;

	public override void _Ready()
	{
		_pManager?.SetPlayerHand(this);
		_oManager?.SetOpponentHand(this);
		//if(GetParent().IsInGroup("Player")) PlayerManager.Instance.SetPlayerHand(this);
		//if(GetParent().IsInGroup("Opponent")) OpponentManager.Instance.SetOpponentHand(this);
	}
	
	private void ResizeHand()
	{
		float posX;
		int sign = 1;
		int count = 0;
		for (int i = 0; i < hand.Count; i++)
		{
			if (i % 2 != 0)
			{
				sign = 1;
				count++;
			}
			if (i % 2 == 0) sign = -1;
			
			posX = GlobalPosition.X + (count * offset * sign);
			hand[i].SetGlobalPosition(new Vector2(posX, GlobalPosition.Y));
		}
		if (hand.Count > 0 && hand.Count % 2 != 0) GlobalPosition += Vector2.Left * 25;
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
