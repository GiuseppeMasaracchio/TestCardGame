using Godot;
using System;

public partial class OpponentManager : Node
{
	public static OpponentManager Instance;
	
	private Deck _opponentDeck;
	private Deck _opponentSacrificesDeck;
	private Deck _opponentRemovedDeck;
	private Deck _opponentFusionsDeck;
	public TestHand _opponentHand;
	public CreatureSlot[] _opponentSlots = new CreatureSlot[5];

	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void SetOpponentDeck(Deck deck)
	{
		_opponentDeck = deck;
	}
	
	public void SetOpponentSacrificesDeck(Deck deck)
	{
		_opponentSacrificesDeck = deck;
	}
	
	public void SetOpponentFusionsDeck(Deck deck)
	{
		_opponentFusionsDeck = deck;
	}

	public void SetOpponentRemovedDeck(Deck deck)
	{
		_opponentRemovedDeck = deck;
	}
	public void SetOpponentHand(TestHand hand)
	{
		_opponentHand = hand;
	}
	
	
	/* Deck Methods */
	
	public void DrawFromOpponentsCreaturesDeck()
	{
		if(_opponentDeck == null || _opponentDeck.deck.Count <= 0) return;
		_opponentHand.AddCard(_opponentDeck.DrawCard());
	}

	
	public void DrawFromOpponentsSacrificesDeck()
	{
		if (_opponentSacrificesDeck == null || _opponentSacrificesDeck.deck.Count <= 0) return;
		_opponentHand.AddCard(_opponentSacrificesDeck.DrawCard());
	}
}
