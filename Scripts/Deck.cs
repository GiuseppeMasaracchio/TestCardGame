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
	[Export] private PlayerManager _pManager;
	[Export] private OpponentManager _oManager;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if(isCreatureDeck)
		{
			InitCreaturesDeck();
			_pManager?.SetPlayerDeck(this);
			_oManager?.SetOpponentDeck(this);
			//if(GetParent().IsInGroup("Player")) PlayerManager.Instance.SetPlayerDeck(this);
			//if(GetParent().IsInGroup("Opponent")) OpponentManager.Instance.SetOpponentDeck(this);
		}
		if (isSacrificesDeck)
		{
			InitSacrificesDeck();
			_pManager?.SetPlayerSacrificesDeck(this);
			_oManager?.SetOpponentSacrificesDeck(this);
			//if(GetParent().IsInGroup("Player")) PlayerManager.Instance.SetPlayerSacrificesDeck(this);
			//if(GetParent().IsInGroup("Opponent")) OpponentManager.Instance.SetOpponentSacrificesDeck(this);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIndx)
	{
		if (@event is not InputEventMouseButton mb) return;
		if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		{
			if (isCreatureDeck)
			{
				_pManager?.DrawFromPlayersCreaturesDeck();
				_oManager?.DrawFromOpponentsCreaturesDeck();
				//if(GetParent().IsInGroup("Player")) PlayerManager.Instance.DrawFromPlayersCreaturesDeck();
				//if(GetParent().IsInGroup("Opponent")) OpponentManager.Instance.DrawFromOpponentsCreaturesDeck();
			}

			if (isSacrificesDeck)
			{
				_pManager?.DrawFromPlayersSacrificesDeck();
				_oManager?.DrawFromOpponentsSacrificesDeck();
				//if(GetParent().IsInGroup("Player")) PlayerManager.Instance.DrawFromPlayersSacrificesDeck();
				//if(GetParent().IsInGroup("Opponent")) OpponentManager.Instance.DrawFromOpponentsSacrificesDeck();
			}
		}
	}

	
	//to do inserire carte diverse
	private void InitCreaturesDeck()
	{
		for (int i = 0; i < 8; i++)
		{
			Card c = cardScene.Instantiate<Card>();
			c._layout.Modulate = Colors.Gray;
			c._layout.SetScale(Vector2.One * 1.5f);
			
			Vector2 stats = new Vector2(GD.RandRange(1, 3), GD.RandRange(1, 3));
			
			c._layout.ChangeStats(stats);
			c.ShowBack();
			c.Position += new Vector2(0, 5f * i);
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
			c._layout.Modulate = Colors.White;
			c._layout.SetScale(Vector2.One * 1.5f);
			c.ShowBack();
			c._layout.ChangeStats(Vector2.One);
			if(i < 10) c.Position += new Vector2(0, 5f * i);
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
}
