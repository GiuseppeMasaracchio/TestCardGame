using Godot;
using System;

public partial class Card : Area2D
{
	[Export] public Sprite2D _background;
	[Export] private Texture2D _cardBack, _cardFront;
	[Export] public CardLayout _layout;
	
	[Export] private bool isSlot = false;
	
	public Vector2 stats;
	[Export] public GameManager.cardState state;
	public Vector2 startPosition;
	public float startRotation;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		startPosition = GlobalPosition;
		startRotation = GlobalRotationDegrees;
		
		MouseEntered += OnMouseEntered;
		MouseExited += GameManager.Instance.MouseExit;

		AreaEntered += OnCardEntered;
		AreaExited += OnCardExited;
	}

	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
			/* Slot Methos */
	
	
	private void OnCardEntered(Area2D other)
	{
		if(!isSlot) return;
		if(other is Card c) GameManager.Instance.SelectSlot(this);		
	}

	private void OnCardExited(Area2D other)
	{
		if (!isSlot) return;
		if (IsInGroup("Player")) _background.Modulate = Colors.LightBlue;
		if(IsInGroup("Opponent")) _background.Modulate = Colors.OrangeRed;
		
		GameManager.Instance.FreeSlot();
	}
	
			/* Card Methods */
			
	private void OnMouseEntered()
	{
		if (isSlot) return;
		if (GameManager.Instance.GetCurrentSelectedCard() != null) return;

		GameManager.Instance.SelectCard(this);
		SetScale(Vector2.One * 1.2f);
	}

	private void OnMouseExited()
	{
		if(GameManager.Instance.GetCurrentSelectedCard() != null) return;
		SetScale(Vector2.One);
	}
	
	public void GetDragged()
	{
		GlobalPosition = GetGlobalMousePosition();
	}

	public void ChangePosition(Vector2 newPosition)
	{
		GlobalPosition = newPosition;
	}

	public void ReturnToStartPosition()
	{
		GlobalPosition = startPosition;
	}

	public void RotateBack()
	{
		if (RotationDegrees == startRotation) return;
		GlobalRotationDegrees = startRotation;
	}
	
	public void ShowBack()
	{
		_layout.Visible = false;
		_background.Texture = _cardBack;
	}
}
