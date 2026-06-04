using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{
	public static GameManager Instance;

	public enum cardState
	{
		canBeSelected,
		canBeInspected,
		canBeActivated
	};

	private PlayerManager _pManager;
	private OpponentManager _oManager;


	private bool isPlayerTurn = true;

	private Healthbar _healthbar;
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
		if (!isPlayerTurn) return;
		
		if(Input.IsActionPressed("LeftClick") && _currentSelectedCard.state == cardState.canBeSelected)
			_currentSelectedCard.GetDragged();
		
		if (Input.IsActionPressed("LeftClick") && Input.IsActionJustPressed("RightClick")
		    || Input.IsActionJustReleased("LeftClick"))
		{
			DropCard();
		}
	}

	private void EndTurn()
	{
		for (int i = 0; i <= _pManager._playerSlots.Length; i++)
		{
			
		}
	}


	public void InitHealthbar(Healthbar hb)
	{
		_healthbar = hb;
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
	private void DropCard()
	{
		if (_currentSelectedCard == null) return;

		if (_currentSelectedSlot != null)
		{
			_currentSelectedCard.SetGlobalPosition(_currentSelectedSlot.GlobalPosition);
			_currentSelectedCard.state = cardState.canBeActivated;
		}
		if(_currentSelectedSlot == null)
		{
			_currentSelectedCard.ReturnToPosition();
		}
			
		UnselectCard();
		UnselectSlot();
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
	
	//Managers Methods
	public void SetPlayerManager(PlayerManager pManager)
	{
		_pManager = pManager;
	}

	public void SetOpponentManager(OpponentManager pManager)
	{
		_oManager = pManager;
	}
	
}
