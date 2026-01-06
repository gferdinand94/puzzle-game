using Godot;
using System;

public partial class CollisionGlassAndMirrors : Node2D
{
	[Export]
	public Godot.Collections.Array<CollisionShape2D> collisionGlassAndMirrors { get; set; }

	[Signal]
	public delegate void getCollisionGlassAndMirrorsEventHandler();

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		EmitSignal(SignalName.getCollisionGlassAndMirrors, collisionGlassAndMirrors);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}


//public partial class Sharpy : Node2D
//{

//    public override void _Ready()
//    {
//        //GET THE SCENE
//        Node currentScene = GetTree().CurrentScene;
//        //CONNECT THE NODE
//        Error err = currentScene.GetChild(0).Connect("pressed", new Callable(this, nameof(testing)));
//        //CHECK CONNECTION
//        if (err != Error.Ok) { GD.PrintErr("Signal connection failed: ", err); }
//        else { GD.Print("Signal successfully connected!"); }

//        connect_custom_signal();
//    }
//    public void connect_custom_signal()
//    {
//        Node currentScene = GetTree().CurrentScene;
//        //CONNECT THE NODE
//        Error err = currentScene.Connect("custom_signal", new Callable(this, nameof(custom_signal_testing)));
//        //CHECK CONNECTION
//        if (err != Error.Ok) { GD.PrintErr("Signal connection failed: ", err); }
//        else { GD.Print("Signal successfully connected!"); }

//    }
//    //FUNCTION GETTING CALLED WITH THE SIGNAL
//    public void testing()
//    {
//        GD.Print("The button has been presseds");
//    }

//    public void custom_signal_testing(Node bossman_sprite)
//    {
//        GD.Print("We have the Bossman", bossman_sprite.Get("texture"));
//    }
//}