using Godot;
using System;

public partial class PlayerManager : Node
{
	public static PlayerManager Instance;
	
	private Deck _playerDeck;
	private Deck _playerSacrificesDeck;
	private Deck _playerRemovedDeck;
	private Deck _playerFusionsDeck;
	public TestHand _playerHand;
	public CreatureSlot[] _playerSlots = new CreatureSlot[5];
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void SetPlayerDeck(Deck deck)
	{
		_playerDeck = deck;
	}
	
	public void SetPlayerSacrificesDeck(Deck deck)
	{
		_playerSacrificesDeck = deck;
	}

	public void SetPlayerRemovedDeck(Deck deck)
	{
		_playerRemovedDeck = deck;
	}
	
	public void SetPlayerFusionsDeck(Deck deck)
	{
		_playerFusionsDeck = deck;
	}
	
	public void SetPlayerHand(TestHand hand)
	{
		_playerHand = hand;
	}
	
	public void DrawFromPlayersCreaturesDeck()
	{
		if (_playerDeck == null || _playerDeck.deck.Count <= 0) return;

		Card temp = _playerDeck.DrawCard();
		
		temp.SetReturnPosition(_playerHand.GetGlobalPosition());
		temp.state = GameManager.cardState.canBeSelected;
		_playerHand.AddCard(temp);
	}
	
	public void DrawFromPlayersSacrificesDeck()
	{
		if (_playerSacrificesDeck == null || _playerSacrificesDeck.deck.Count <= 0) return;
		
		Card temp = _playerSacrificesDeck.DrawCard();

		temp.SetReturnPosition(_playerHand.GetGlobalPosition());
		temp.state = GameManager.cardState.canBeSelected;
		_playerHand.AddCard(temp);
	}

}
