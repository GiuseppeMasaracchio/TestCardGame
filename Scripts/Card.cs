using Godot;
using System;

public partial class Card : Area2D
{
	[Export] public Sprite2D _background;
	[Export] private Texture2D _cardBack, _cardFront;
	[Export] public CardLayout _layout;
	[Export]private CollisionShape2D _cs;
	
	
	[Export] public GameManager.cardState state;
	private Vector2 returnPosition;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		MouseEntered += OnMouseEntered;
		MouseExited += () => { SetScale(Vector2.One); };
	}

	public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
	{
		if (@event is not InputEventMouseButton mb) return;
		
		if(mb.ButtonIndex == MouseButton.Left && mb.Pressed)
			GameManager.Instance.SelectCard(this);
	}

	private void OnMouseEntered()
	{
		if (GameManager.Instance.GetSelectedCard() != null) return;
		
		SetScale(Vector2.One * 1.2f);
	}

	private void OnMouseExited()
	{
		SetScale(Vector2.One);
	}

	public void GetDragged()
	{
		GlobalPosition = GetGlobalMousePosition();
		SetScale(Vector2.One);
		_cs.SetScale(_cs.Scale / 2f);		

		ZAsRelative = false;
		ZIndex = 10;
	}

	public void SetReturnPosition(Vector2 position)
	{
		returnPosition = position;
	}

	public void ReturnToPosition()
	{
		SetScale(Vector2.One);
		_cs.SetScale(_cs.Scale * 2f);
		GlobalPosition = returnPosition;
		
		ZAsRelative = true;
		ZIndex = 0;
	}

	public void ShowBack()
	{
		_layout.SetVisible(false);
		_background.Texture = _cardBack;
	}

	public void ShowFront()
	{
		_background.Texture = _cardFront;
		if (GetParent().IsInGroup("Player")) _background.Modulate = Colors.Blue;
		if(GetParent().IsInGroup("Opponent")) _background.Modulate = Colors.Red;
		_background.SetScale(new Vector2(1.3f, 1.8f));
		_layout.SetVisible(true);
	}
}
