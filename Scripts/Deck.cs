using Godot;
using System;

public partial class Deck : Area2D
{
	[Export] private bool isCreatureDeck = false;
	[Export] private bool isSacrificesDeck = false;
	[Export] private bool isFusionsDeck = false;
	[Export] private bool isRemovedDeck = false;
	
	public Godot.Collections.Array<Card> deck = new();
	[Export] private PackedScene cardScene;
	[Export] private TestHand _hand;
	private string parentGroup;
	private bool hasDrawn = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		parentGroup = GetParent().GetGroups()[0];
		InitDeck();
	}

	private void InitDeck()
	{
		if (parentGroup == "Player")
		{
			if(isCreatureDeck) PlayerManager.Instance.SetPlayerDeck(this);
			if(isSacrificesDeck) PlayerManager.Instance.SetPlayerSacrificesDeck(this);
			if(isRemovedDeck) PlayerManager.Instance.SetPlayerRemovedDeck(this);
		}

		if (parentGroup == "Opponent")
		{
			if(isCreatureDeck) OpponentManager.Instance.SetOpponentDeck(this);
			if(isSacrificesDeck) OpponentManager.Instance.SetOpponentSacrificesDeck(this);
			if(isRemovedDeck) OpponentManager.Instance.SetOpponentRemovedDeck(this);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIndx)
	{
		if (@event is not InputEventMouseButton mb) return;

		if (hasDrawn) return;
		
		if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		{
			if (parentGroup == "Player")
			{
				if(isCreatureDeck) PlayerManager.Instance.DrawFromPlayersCreaturesDeck();
				if(isSacrificesDeck) PlayerManager.Instance.DrawFromPlayersSacrificesDeck();
			}

			if (parentGroup == "Opponent")
			{
				if(isCreatureDeck) OpponentManager.Instance.DrawFromOpponentsCreaturesDeck();
				if(isSacrificesDeck) OpponentManager.Instance.DrawFromOpponentsSacrificesDeck();
			}

			hasDrawn = true;
		}
	}


	//to do inserire carte diverse
	private void InitCreaturesDeck()
	{
		for (int i = 0; i < 8; i++)
		{
			Card c = cardScene.Instantiate<Card>();
			c._background.Modulate = Colors.Gray;
			c._background.SetScale(Vector2.One * 1.5f);
			
			Vector2 stats = new Vector2(GD.RandRange(1, 3), GD.RandRange(1, 3));
			
			c._layout.ChangeStats(stats);
			c.ShowBack();
			c.Position += new Vector2(0, 1f * i);
			if (IsInGroup("Opponent")) c.Modulate = Colors.DarkRed;
			deck.Add(c);
			AddChild(c);
		}

		deck.Shuffle();
	}

	private void InitSacrificesDeck()
	{
		for (int i = 0; i < 30; i++)
		{
			Card c =  cardScene.Instantiate<Card>();
			c._background.Modulate = Colors.White;
			c._background.SetScale(Vector2.One * 1.5f);
			c.ShowBack();
			c._layout.ChangeStats(Vector2.One);
			if(i < 10) c.Position += new Vector2(0, 0.1f * i);
			if(IsInGroup("Opponent")) c.Modulate = Colors.DarkRed;
			deck.Add(c);
			AddChild(c);
		}
	}

	public Card DrawCard()
	{
		Card first = deck[0];
		deck.RemoveAt(0);
		return first;
	}

	public void AddCardToDeck(Card card)
	{
		deck.Add(card);
	}

	public void PermitDraw()
	{
		hasDrawn = false;
	}
}
