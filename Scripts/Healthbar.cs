using Godot;
using System;

public partial class Healthbar : Control
{
    private int idx = 4;
    private Sprite2D[] _bars = new Sprite2D[9];
	
	
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        InitBars();
        GameManager.Instance.SetHealthbar(this);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    private void InitBars()
    {
        var spriteArray = GetChildren();
        if (spriteArray.Count != 9)
        {
            GD.Print(spriteArray);
            return;
        }
        for (int i = 0; i < 9; i++)
        {
            _bars[i] = spriteArray[i] as Sprite2D;
        }
    }

    public void ChangeHp(int dmg)
    {
        Color temp = (idx > idx + dmg) ? Colors.Blue : Colors.Red;
        int start = (idx > idx + dmg) ? idx + dmg : idx;
        int end = (idx > idx + dmg) ? idx : idx + dmg;

        if (end < 0) end = 0;
        if (end > 9) end = 9;

        for (; start <= end; start++)
            _bars[start].Modulate = temp;
        idx += dmg;
        GameManager.Instance.HasPlayerWon((idx == 9)); 
    }
}