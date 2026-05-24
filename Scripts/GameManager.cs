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
	private Card[] _playerSlots = new Card[5];
	
	private Card[] _opponentDeck = new Card[16];
	private Card[] _opponentHand = new Card[5];
	private Card[] _opponentSlots = new Card[5];
	
	private bool isCardDragging = false;
	private bool isCardOnSlot = false;

	private Card _currentSelectedCard;
	private Card _currentSelectedSlot;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(_currentSelectedCard == null) return;
		
		if (_currentSelectedCard.state == cardState.inHand)
		{
			if (Input.IsActionPressed("LeftClick"))
				DragCard();
			
			
			if (
				Input.IsActionJustReleased("LeftClick") ||
			    (Input.IsActionJustPressed("LeftClick") && Input.IsActionPressed("RightClick"))
				)
				DropCard();
		}
	}
	
				/* Slots Methods */

	public void SelectSlot(Card slot)
	{
		if (slot.IsInGroup("Player"))
		{
			if (slot.stats != Vector2.Zero) return;
			slot._background.Modulate = Colors.LightGreen;
			isCardOnSlot = true;
			_currentSelectedSlot = slot;
		}
	}

	public void FreeSlot()
	{
		if(!isCardOnSlot) _currentSelectedSlot = null;
	}

				/* Cards Methods */ 
	
	private void DropCard()
	{
		isCardDragging = false;

		if (isCardOnSlot)
		{
			_currentSelectedCard.TopLevel = true;
			_currentSelectedCard.state = cardState.onBoard;
			_currentSelectedCard.ChangePosition(_currentSelectedSlot.GlobalPosition);
		}
		if(!isCardOnSlot)
		{
			_currentSelectedCard.RotateBack();
			_currentSelectedCard.TopLevel = false;
			_currentSelectedCard.ReturnToStartPosition();
		}
		_currentSelectedCard = null;
		_currentSelectedSlot = null;
	}
	
	private void DragCard()
	{
		isCardDragging = true;
		
		_currentSelectedCard.SetScale(Vector2.One);
		_currentSelectedCard.Rotation = 0;
		_currentSelectedCard.TopLevel = true;
		_currentSelectedCard.GetDragged();
	}
	public void SelectCard(Card sel)
	{
		//temp
		if (sel.state != cardState.inHand) return;
		
		if (_currentSelectedCard == sel) return;
		
		_currentSelectedCard?.SetScale(Vector2.One);
		_currentSelectedCard = sel;
	}

	

	public Card GetCurrentSelectedCard()
	{
		return _currentSelectedCard;
	}
	
	public void MouseExit()
	{
		if (_currentSelectedCard == null) return;
		
		_currentSelectedCard.SetScale(Vector2.One);
		//if(isCardDragging) DropCard();
	}
	
    
					 /* Init Methods */

	public void InitPlayerSlots(Card[] slots)
	{
		foreach (Card c in slots)
		{
			c._background.Modulate = Colors.LightBlue;
			c._layout.Visible = false;
		}
		_playerSlots = slots;
	}

	public void InitOpponentSlots(Card[] slots)
	{
		foreach (Card c in slots)
		{
			c._background.Modulate = Colors.OrangeRed;
			c._layout.Visible = false;
		}
		_opponentSlots = slots;
	}
}
