using Godot;
using System;

public partial class Card : Area2D
{
	[Export] public Sprite2D _background;
	[Export] private Texture2D _cardBack, _cardFront;
	[Export] public CardLayout _layout;
	
	[Export] private bool isSlot = false;
	
	public Vector2 stats;
	public Vector2 lastPosition;
	[Export] public GameManager.cardState state;
	public float lastRotation;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		lastPosition = Position;
		lastRotation = RotationDegrees;
		
		MouseEntered += OnMouseHover;
		MouseExited += GameManager.Instance.MouseExit;

		AreaEntered += OnCardEntered;
		AreaExited += OnCardExited;
	}

	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
	
	private void OnMouseHover()
	{
		if (isSlot) return;
		if (GameManager.Instance.GetCurrentSelectedCard() != null) return;
		
		GameManager.Instance.SelectCard(this);
		SetScale(Vector2.One * 1.2f);
		
	}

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
	}
	
	public void GetDragged()
	{
		Position = GetGlobalMousePosition();
	}

	public void Drop()
	{
		if (Position == lastPosition) return;
		Position = lastPosition;
	}

	public void RotateBack()
	{
		if (RotationDegrees == lastRotation) return;
		RotationDegrees = lastRotation;
	}
	
	public void ShowBack()
	{
		_layout.Visible = false;
		_background.Texture = _cardBack;
	}
}
