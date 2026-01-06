using Godot;
using System;

public partial class ShootLaser : Line2D
{
	[Export]
	Vector2 reflectionPoint = new Vector2();

    [Export] 
    Vector2 reflectionDirection = new Vector2(1, 0);
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        this.AddPoint(reflectionPoint);
		this.AddPoint(reflectionPoint);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
        Vector2 incomingVector =  reflectionPoint - GetGlobalMousePosition();
        Vector2 reflectedVector = incomingVector.Reflect(reflectionDirection);
        //reflectedVector = reflectedVector.Normalized();

        Vector2 thirdPoint = reflectionPoint + reflectedVector * 50.0f;
        //Vector2 reflectedVector = incomingVector.Reflect(reflectionDirection);

        //GD.Print("Incoming Vector: " + incomingVector);
        //GD.Print("Reflected Vector: " + reflectedVector);

        if (Input.IsActionJustPressed("left_mouse") && this.Points.Length < 3)
            this.AddPoint(thirdPoint);

        if (Input.IsActionPressed("left_mouse"))
        {
            this.SetPointPosition(0, GetGlobalMousePosition());
            this.SetPointPosition(1, reflectionPoint);
            this.SetPointPosition(2, thirdPoint);
        }

        //if (this.Points.Length == 0)
        //if (Input.IsActionPressed("left_mouse"))
        //	AddPoint(GetGlobalMousePosition());
    }
}