using Godot;
using System;
using System.Collections.Generic;

public partial class WorldData : Node
{
    [Export]
	public Godot.Collections.Array<CollisionShape2D> colliders { get; set; }

    [Export]
    public Godot.Collections.Array<Sprite2D> sprites { get; set; }

    public static WorldData Instance { get; private set; }

	public List<CollisionShape2D> Colliders = new();
	public List<Sprite2D> Sprites = new();
    public List<Rid> PlatformRids = new();

	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		WorldData.Instance.Colliders.Clear();
		WorldData.Instance.Sprites.Clear();

        if (colliders != null)
		{
			foreach (CollisionShape2D col in colliders)
			{
				WorldData.Instance.Colliders.Add(col);
			}
		}

		if (sprites != null)
		{
			foreach (Sprite2D sprite in sprites)
			{
				WorldData.Instance.Sprites.Add(sprite);
			}
		}



		//if (Sprites != null)
		//{
		//	if (Sprites[0].Material != null && Sprites[0].Material is ShaderMaterial shaderMaterial)
		//	{
		//		shaderMaterial.SetShaderParameter("color", new Vector4(0.0f, 1.0f, 1.0f, 1.0f));
		//	}
		//}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
