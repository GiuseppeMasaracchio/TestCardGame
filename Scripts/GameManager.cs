using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{
	public static GameManager Instance;

	[Signal] public delegate void OnLMBReleaseEventHandler();

	[Signal] public delegate void OnLMBPressEventHandler();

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
		if(_currentSelectedCard == null) return;
		
		if (_currentSelectedCard.state == cardState.inHand)
		{
			if (Input.IsActionPressed("LeftClick"))
				EmitSignalOnLMBPress();			
			
			if (
				Input.IsActionJustReleased("LeftClick") ||
			    (Input.IsActionJustPressed("LeftClick") && Input.IsActionPressed("RightClick"))
				)
				DropCard();
		}
	}
	
	/* Slots Methods */

	public void SelectSlot(CreatureSlot slot)
	{
		if (slot.IsInGroup("Player"))
		{
			if (slot.stats != Vector2.Zero) return;
			slot._background.Modulate = Colors.LightGreen;
			_currentSelectedSlot = slot;
		}
	}

	public void FreeSelectedSlot()
	{
		_currentSelectedSlot = null;
	}

	/* Cards Methods */ 
	
	private void DropCard()
	{
		if (_currentSelectedSlot != null)
		{
			if (_currentSelectedSlot == null) return;
			
			_currentSelectedCard.TopLevel = true;
			_currentSelectedCard.state = cardState.onBoard;
			_currentSelectedCard.ChangePosition(_currentSelectedSlot.GlobalPosition);
		}
		if(_currentSelectedSlot == null)
		{
			_currentSelectedCard.RotateBack();
			_currentSelectedCard.TopLevel = false;
			_currentSelectedCard.ReturnToStartPosition();
		}
		_currentSelectedCard = null;
		_currentSelectedSlot = null;
	}
	
	public void SelectCard(Card sel)
	{
		//temp
		if (sel.state != cardState.inHand) return;
		
		if (_currentSelectedCard == sel) return;
		
		_currentSelectedCard?.SetScale(Vector2.One);
		_currentSelectedCard = sel;
	}

	public void FreeSelectedCard()
	{
		_currentSelectedCard = null;
	}

	public Card GetCurrentSelectedCard()
	{
		return _currentSelectedCard;
	}
	

	 /* Init Methods */

	 public void AddSlot(CreatureSlot slot)
	 {
		 if (slot.IsInGroup("Player"))
			 _playerSlots[slot.id] = slot;
		 if (slot.IsInGroup("Opponent"))
			 _opponentSlots[slot.id] = slot;
	 }
}
