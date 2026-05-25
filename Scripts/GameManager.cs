using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{
	public static GameManager Instance;

	public enum cardState
	{
		inDeck,
		inHand,
		onBoard,
		removed
	};
	
	private Card[] _playerDeck = new Card[16];
	private Card[] _playerHand = new Card[5];
	private CreatureSlot[] _playerSlots = new CreatureSlot[5];
	
	private Card[] _opponentDeck = new Card[16];
	private Card[] _opponentHand = new Card[5];
	private CreatureSlot[] _opponentSlots = new CreatureSlot[5];
	
	private Card _currentSelectedCard;
	private CreatureSlot _currentSelectedSlot;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_currentSelectedCard == null) return;
		
		if(Input.IsActionPressed("LeftClick"))
			_currentSelectedCard.GetDragged();
		
		if (Input.IsActionPressed("LeftClick") && Input.IsActionJustPressed("RightClick")
		    || Input.IsActionJustReleased("LeftClick"))
		{
			DropCard();
		}
	}

	private void DropCard()
	{
		if (_currentSelectedCard == null) return;

		if (_currentSelectedSlot != null)
		{
			_currentSelectedCard.SetGlobalPosition(_currentSelectedSlot.GlobalPosition);
			_currentSelectedCard.state = cardState.onBoard;
		}
		if(_currentSelectedSlot == null)
		{
			_currentSelectedCard.ReturnToPosition();
		}
			
		UnselectCard();
		UnselectSlot();
	}
	
	/* Slots Methods */

	public void SelectSlot(CreatureSlot s)
	{
		if (_currentSelectedSlot != null || _currentSelectedSlot == s) return;
		_currentSelectedSlot = s;
	}

	public void UnselectSlot()
	{
		_currentSelectedSlot = null;
	}

	/* Cards Methods */
	public void SelectCard(Card c)
	{
		if (_currentSelectedCard != null ||_currentSelectedCard == c ) return;
		_currentSelectedCard = c;
	}

	public void UnselectCard()
	{
		_currentSelectedCard = null;
	}

	
	//Evita la multiselezione dello script Card
	public Card GetSelectedCard()
	{
		return _currentSelectedCard;
	}
}
