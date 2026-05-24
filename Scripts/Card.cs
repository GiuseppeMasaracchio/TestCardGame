using Godot;
using System;

public partial class Card : Area2D
{
	[Export] public Sprite2D _background;
	[Export] private Texture2D _cardBack, _cardFront;
	[Export] public CardLayout _layout;
	
	
	public Vector2 stats;
	[Export] public GameManager.cardState state;
	private Vector2 startPosition;
	private float startRotation;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startPosition = GlobalPosition;
		startRotation = GlobalRotationDegrees;
		
		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
	}

	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
			
	private void OnMouseEntered()
	{
		//temp
		if (state != GameManager.cardState.inHand) return;
		
		if (GameManager.Instance.GetCurrentSelectedCard() != null) return;

		GameManager.Instance.SelectCard(this);
		GameManager.Instance.OnLMBPress += GetDragged;
		
		SetScale(Vector2.One * 1.2f);
	}

	private void OnMouseExited()
	{
		if(GameManager.Instance.GetCurrentSelectedCard() == null) return;
		
		GameManager.Instance.FreeSelectedCard();
		GameManager.Instance.OnLMBPress -= GetDragged;
		
		SetScale(Vector2.One);
	}
	
	public void GetDragged()
	{
		SetScale(Vector2.One);
		GlobalRotation = 0;
		TopLevel = true;
		Position = GetGlobalMousePosition();
	}

	public void ChangePosition(Vector2 newPosition)
	{
		Position = newPosition;
	}

	public void ReturnToStartPosition()
	{
		GlobalPosition = startPosition;
	}

	public void RotateBack()
	{
		if (GlobalRotationDegrees == startRotation) return;
		GlobalRotationDegrees = startRotation;
	}
	
	public void ShowBack()
	{
		_layout.Visible = false;
		_background.Texture = _cardBack;
	}
}
