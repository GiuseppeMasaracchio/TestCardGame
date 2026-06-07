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


	private bool isPlayerTurn = true;
	
	private Button _endTurnButton;
	private Healthbar _healthbar;
	private TurnTimer _turnTimer;
	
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

	
	private void DropCard()
	{
		if (_currentSelectedCard == null) return;

		if (_currentSelectedSlot != null)
		{
			_currentSelectedCard.SetGlobalPosition(_currentSelectedSlot.GlobalPosition);
			_currentSelectedCard.state = cardState.canBeActivated;
			PlayerManager.Instance._playerHand.RemoveCard(_currentSelectedCard);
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
		if (c.state != cardState.canBeSelected) return;
		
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


	//Board Methods
	public void SetHealthbar(Healthbar healthbar)
	{
		_healthbar = healthbar;
	}
	
	public void SetTurnTimer(TurnTimer timer)
	{
		_turnTimer = timer;
	}

	
	//Turn Methods
	public void EndTurn()
	{
		if (isPlayerTurn) PlayerAttacks();
		else OpponentAttacks();
		
		isPlayerTurn = !isPlayerTurn;

		_turnTimer.ResetTimer();
	}

	public bool GetTurn()
	{
		return isPlayerTurn;
	}

	private void PlayerAttacks()
	{
		for (int i = 0; i < 9; i++)
		{
			if (OpponentManager.Instance._opponentSlots[i].cardStats.Y == 0) //Go Face
				_healthbar.ChangeHp((int)PlayerManager.Instance._playerSlots[i].cardStats.X);
			
			
			
			if (OpponentManager.Instance._opponentSlots[i].cardStats.Y -
			    PlayerManager.Instance._playerSlots[i].cardStats.X < 0)
				OpponentManager.Instance._opponentSlots[i].cardStats.Y = 0f;
			else 
				OpponentManager.Instance._opponentSlots[i].cardStats.Y -= PlayerManager.Instance._playerSlots[i].cardStats.X;
				
			OpponentManager.Instance._opponentSlots[i].RefreshStats();
		}
	}

	private void OpponentAttacks()
	{
		for (int i = 0; i < 9; i++)
		{
			if(PlayerManager.Instance._playerSlots[i].cardStats.Y == 0) //Go face
				_healthbar.ChangeHp(-(int)OpponentManager.Instance._opponentSlots[i].cardStats.X);
			
			if(PlayerManager.Instance._playerSlots[i].cardStats.Y - 
			   OpponentManager.Instance._opponentSlots[i].cardStats.X < 0)
				PlayerManager.Instance._playerSlots[i].cardStats.Y = 0f;
			else
				PlayerManager.Instance._playerSlots[i].cardStats.Y -= PlayerManager.Instance._playerSlots[i].cardStats.X;
			
			PlayerManager.Instance._playerSlots[i].RefreshStats();
		}
	}

	public void HasPlayerWon(bool b)
	{
		_turnTimer.StopTimer();
		
		if (b)
		{
			
		}
	}
}
