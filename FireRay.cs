using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

[Flags]
public enum CollisionLayers
{
    None = 0,

    World = 1 << 0,
    Glass = 1 << 1,
    Player = 1 << 2,
}

public partial class FireRay : Node2D
{

    CharacterBody2D playerCharacter;

    [Export]
    public CollisionLayers CollisionMasks { get; set; } = CollisionLayers.World | CollisionLayers.Player;
    uint CollisionMask;

    public PackedScene playerCopyScene;
    Node2D level;

    [Export] Line2D laser;
    [Export] Line2D seg1;
    [Export] Line2D seg2;
    [Export] Line2D seg3;
    [Export] Line2D seg4;
    [Export] Line2D seg5;

    Line2D segTemp1, segTemp2, segTemp3, segTemp4, segTemp5;

    Vector2 laserEnd;

    [Export]
    bool snappingEnabled = true;

    CharacterBody2D character;
    bool fireRay;

    //Line2D laser, seg1, seg2, seg3, seg4, seg5;
    ShaderMaterial seg1Mat, seg2Mat, seg3Mat, seg4Mat, seg5Mat;
    Line2D[] segments;
    Vector2[][] segmentVectors;
    Vector2[] laserPoints;
    List<Vector2> laserList;
    PhysicsDirectSpaceState2D spaceState;
    float maxDistance = 1000.0f;

    public float lineExtension { get; set; } = 200f;

    private Vector2 startPoint = new Vector2(160f, 80f);

    [Export]
    public Vector2 point;

    //[Export]
    //public Vector2 direction = new Vector2(1, 0);
    public Vector2 direction;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        CollisionMask = (uint)CollisionMasks;

        level = GetNode<Node2D>("/root/Main/SubViewportContainer/SubViewport/Node2D");
        playerCopyScene = GD.Load<PackedScene>("res://Player.tscn");
        GD.Print(level);
        GD.Print(playerCopyScene);

        foreach (CollisionShape2D posData in WorldData.Instance.Colliders)
        {
            GD.Print("position: ", posData.Position);
        }

        foreach (Sprite2D spriteData in WorldData.Instance.Sprites)
        {
            GD.Print("sprite: ", spriteData.Position);
        }
        //GD.Print("Platform positions", WorldData.Instance.PlatformPositions);

        character = this.GetParent<CharacterBody2D>();

        segmentVectors = new Vector2[5][];
        for (int i = 0; i < 5; i++)
        {
            segmentVectors[i] = new Vector2[2];
        }

        segments = new Line2D[] { seg1, seg2, seg3, seg4, seg5 };
        for (int i = 0; i < segments.Length; i++)
        {
            Random random = new Random();
            double randoR = random.NextDouble();
            double randoG = random.NextDouble();
            double randoB = random.NextDouble();
            if (segments[i].Material is ShaderMaterial segmentMaterial)
                segmentMaterial.SetShaderParameter("color", new Vector4((float)randoR, (float)randoG, (float)randoB, 1f));
        }

        spaceState = GetWorld2D().DirectSpaceState;
        direction = new Vector2(-1f, 0f);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.Pressed)
                fireRay = true;
            else fireRay = false;

            //InputEventMouseButton emb = (InputEventMouseButton)@event;
            //if (emb.IsPressed())
            //{
            //    if (emb.ButtonIndex == MouseButton.WheelUp)
            //    {

            //        if (startIncreaseX) direction.X += 0.1f;
            //        if (startDecreaseX) direction.X -= 0.1f;
            //        if (startIncreaseY) direction.Y += 0.1f;
            //        if (startDecreaseY) direction.Y -= 0.1f;
            //    }
            //}
            //if (emb.IsPressed())
            //{
            //	if (emb.ButtonIndex == (int)Button)
            //}
        }
    }

    public void castLaserWithEndPoint(Vector2 startPos, Vector2 endPos)
    {
        //PhysicsDirectSpaceState2D spaceState = GetWorld2D().DirectSpaceState;
        PhysicsRayQueryParameters2D query = PhysicsRayQueryParameters2D.Create(startPos, endPos);
        var result = spaceState.IntersectRay(query);

        if (result.Count > 0)
        {
            Vector2 hitPoint = (Vector2)result["position"];
            Vector2 normal = (Vector2)result["normal"];

            Vector2 incoming = (endPos - startPos).Normalized();

            if (normal.LengthSquared() > 0.00001f)
            {
                Vector2 reflected = incoming.Bounce(normal).Normalized();
                Vector2 reflectedPoint = hitPoint + reflected * 1000f;

                laser.Points = new Vector2[] { startPos, endPos, reflectedPoint };
            }
        }
    }

    public void castLaserWithDirection(Vector2 startPos, Vector2 startDir, int maxBounces = 5)
    {
        // Make a new list for holding the points for the line2D Node
        laserList = new List<Vector2>();
        Vector2 currentPos = startPos;
        Vector2 currentDir = startDir.Normalized();

        laserList.Add(startPos);

        for (int i = 0; i < maxBounces; i++)
        {
            //uint mask = 1u << 2;
            PhysicsRayQueryParameters2D query = PhysicsRayQueryParameters2D.Create(currentPos, currentPos + currentDir * maxDistance, CollisionMask);
            var result = spaceState.IntersectRay(query);

            if (result.Count > 0)
            {
                Vector2 hitPoint = (Vector2)result["position"];
                Vector2 normal = (Vector2)result["normal"];

                if (normal.LengthSquared() > 0.00001f)
                {
                    Vector2 reflected = currentDir.Bounce(normal).Normalized();

                    laserList.Add(hitPoint);

                    currentPos = hitPoint + reflected * 0.0001f; currentDir = reflected;
                }
                else
                {
                    currentPos = hitPoint; currentDir = hitPoint * maxDistance;
                }
            }

            else
            {
                laserList.Add(currentPos + currentDir * maxDistance);
                break;
            }
        }
        laser.Points = laserList.ToArray();
    }

    bool lineIntersectsSprite(Line2D line, Sprite2D sprite)
    {
        Vector2 rectPosition = sprite.GetRect().Position;
        Vector2 rectSize = sprite.GetRect().Size * sprite.Scale;
        Vector2 rect = sprite.ToGlobal(rectPosition);
        var pts = line.Points;

        if (pts.Length > 0)
        {
            Vector2 a = line.ToGlobal(pts[0]);
            Vector2 b = line.ToGlobal(pts[pts.Length - 1]);

            if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect, rect + new Vector2(rectSize.X, 0))))
                return true;
            // Left vertical
            if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect, rect + new Vector2(0, rectSize.Y))))
                return true;
            // Right vertical
            if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect + new Vector2(rectSize.X, 0), rect + new Vector2(0, rectSize.Y))))
                return true;
            // Bottom horizontal
            if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect + new Vector2(0, rectSize.Y), rect + new Vector2(rectSize.X, 0))))
                return true;
        }

        //for (int i = 0; i < pts.Length-1; i++)
        //{
        //    Vector2 a = line.ToGlobal(pts[i]);
        //    Vector2 b = line.ToGlobal(pts[i+1]);

        //    //GD.Print("a: ", a, "\nb: ", b, "\nrectPosition: ", rect, "\nrectSize", rectSize);

        //    // Top horizontal
        //    if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect, rect + new Vector2(rectSize.X, 0))))
        //        return true;
        //    // Left vertical
        //    if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect, rect + new Vector2(0, rectSize.Y))))
        //        return true;
        //    // Right vertical
        //    if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect + new Vector2(rectSize.X, 0), rect + new Vector2(0, rectSize.Y))))
        //        return true;
        //    // Bottom horizontal
        //    if ((bool)(Geometry2D.SegmentIntersectsSegment(a, b, rect + new Vector2(0, rectSize.Y), rect + new Vector2(rectSize.X, 0))))
        //        return true;


            //if ((bool)(Geometry2D.SegmentIntersectsSegment(a, rect + new Vector2(rectSize.X, 0), b, rect + new Vector2(rectSize.X, 0))))
            //    return true;
            //if ((bool)(Geometry2D.SegmentIntersectsSegment(a, rect + new Vector2(0, rectSize.Y), b, rect + new Vector2(0, rectSize.Y))))
            //    return true;
            //if ((bool)(Geometry2D.SegmentIntersectsSegment(a, rectPosition + rectSize, b, rectPosition+ rectSize)))
            //    return true;
        //}
        return false;
    }
    public void castLaserSegmentsWithDirection(Vector2 startPos, Vector2 startDir, int maxBounces = 5)
    {
        Vector2 currentPos = startPos;
        Vector2 currentDir = startDir.Normalized();
        int numBounces = 0;

        for (int i = 0; i < maxBounces; i++)
        {
            Vector2[] currentLaserSeg = new Vector2[2];

            PhysicsRayQueryParameters2D query = PhysicsRayQueryParameters2D.Create(currentPos, currentPos + currentDir * maxDistance, CollisionMask);
            var result = spaceState.IntersectRay(query);

            if (result.Count > 0)
            {
                Vector2 hitPoint = (Vector2)result["position"];
                Vector2 normal = (Vector2)result["normal"];
                var col_id = (Node)result["collider"];
                var col_rid = (Rid)result["rid"];

                if (normal.LengthSquared() > 0.00001f)
                {
                    numBounces++;
                    Vector2 reflected = currentDir.Bounce(normal).Normalized();

                    currentLaserSeg[0] = currentPos;
                    currentLaserSeg[1] = hitPoint;

                    //currentLaserSeg[1] = currentPos + currentDir;
                    //segments[i].Points = currentLaserSeg;
                    segmentVectors[i] = currentLaserSeg;

                    currentPos = hitPoint + reflected * 0.0001f; currentDir = reflected;
                }
                else
                {
                    currentPos = hitPoint; currentDir = hitPoint * maxDistance;
                }
            }

            else
            {
                currentLaserSeg[0] = currentPos;
                currentLaserSeg[1] = currentPos + currentDir * maxDistance;
                //segments[i].Points = currentLaserSeg;
                segmentVectors[i] = currentLaserSeg;

                //int j = i + 1;

                //while (j < segments.Length)
                //{
                //    segments[j].ClearPoints();
                //    j++;
                //}
                //break;
            }

            //if (numBounces > 1)
            //    break;
        }
        //laser.Points = laserList.ToArray();
    }

    public float roundToClosestAngle(Vector2 direction)
    {
        float angle;
        float directionInDegrees = direction.Angle() * (180f / (float)Math.PI);

        switch ((directionInDegrees, directionInDegrees))
        {
            case ( >= 0, < 15f):
                angle = 0f;
                break;
            case ( >= 15f, < 45f):
                angle = 30f;
                break;
            case ( >= 45f, < 75f):
                angle = 60f;
                break;
            case ( >= 75f, < 105f):
                angle = 90f;
                break;
            case ( >= 105f, < 135f):
                angle = 120f;
                break;
            case ( >= 135f, < 165f):
                angle = 150f;
                break;

            // 180 degrees
            case ( >= 165f, >= 165f):
                angle = 180f;
                break;
            case ( < -165f, < -165f):
                angle = 180f;
                break;
            //180 degrees

            case ( >= -165f, < -135f):
                angle = -150f;
                break;
            case ( >= -135f, < -105f):
                angle = -120f;
                break;
            case ( >= -105f, < -75f):
                angle = -90f;
                break;
            case ( >= -75f, < -45):
                angle = -60f;
                break;
            case ( >= -45f, < -15f):
                angle = -30f;
                break;
            case ( >= -15f, < 0f):
                angle = 0f;
                break;
            default: angle = 0f; break;

        }

        return angle;
    }

    public void controlLaserLength()
    {
        float remainingDistance = lineExtension;

        for (int i = 0; i < 5; i++)
        {

            if (segmentVectors[i] != null)
            {
                Vector2 originPoint = segmentVectors[i][0];
                Vector2 hitPoint = segmentVectors[i][1];
                float segmentLength = originPoint.DistanceTo(hitPoint);

                Vector2 segmentDirection = (hitPoint - originPoint).Normalized();

                // DRAW ALL LASER SEGMENTS SIMULTANEOUSLY

                //segments[i].Points = segmentVectors[i];

                //if (!bounceDetected)
                //{
                //    int j = i + 1;

                //    while (j < segments.Length)
                //    {
                //        segments[j].ClearPoints();
                //        j++;
                //    }
                //    //break;
                //}

                // DRAW ALL LASER SEGMENTS SIMULTANEOUSLY

                if (remainingDistance > segmentLength)
                {
                    segments[i].Points = segmentVectors[i];
                    remainingDistance -= segmentLength;
                }

                else
                {
                    Vector2[] partialLine = new Vector2[2];
                    partialLine[0] = originPoint;
                    partialLine[1] = originPoint + (segmentDirection * remainingDistance);

                    laserEnd = partialLine[1];

                    segments[i].Points = partialLine;

                    int j = i + 1;

                    while (j < segments.Length)
                    {
                        segments[j].ClearPoints();
                        j++;
                    }
                    break;
                }
            }
        }
    }

    public void makePlayerCopy()
    {
        playerCopyScene = GD.Load<PackedScene>("res://Player.tscn");
        Node playerCopyNode = playerCopyScene.Instantiate();

        if (laserEnd != new Vector2(0, 0))
        { 
            //if (playerCopyNode is Node2D node2Instance)
            //{
            //    node2Instance.Translate(laserEnd);
            //    //node2Instance.Position = laserEnd;
            //}
            level.AddChild(playerCopyNode);
            CharacterBody2D playerCopy = playerCopyNode.GetNode<CharacterBody2D>("CharacterBody2D2");
            FireRay laserCaster = playerCopy.GetNode<FireRay>("Laser caster");
            playerCopy.Position = laserEnd;
            laserCaster.lineExtension = lineExtension;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        //castLaserWithEndPoint(GetGlobalMousePosition(), point);

        //castLaserWithDirection(GetGlobalMousePosition(), direction);
        //castLaserWithDirection(startPoint, GetGlobalMousePosition() - startPoint);

        //castLaserSegmentsWithDirection(GetGlobalMousePosition(), direction);

        //castLaserSegmentsWithDirection(startPoint, GetGlobalMousePosition() - startPoint);
        int xRounded = ((int)GetGlobalMousePosition().X / 100) * 100;
        int yRounded = ((int)GetGlobalMousePosition().Y / 100) * 100;
        Vector2 roundedMousePosition = new Vector2(xRounded, yRounded);
        float snappedAngle = roundToClosestAngle(GetGlobalMousePosition() - character.Position) * ((float)Math.PI / 180f);  // Convert back to radians
        Vector2 snappedDirection = new Vector2((float)Math.Cos(snappedAngle), (float)Math.Sin(snappedAngle));

        //Vector2[] points = segments[0].Points;
        //GD.Print(points.Length);

        //for (var i = 0; i < points.Length; i++)
        //{
        //    GD.Print(points[i]);
        //}


        if (fireRay)
        {
            if (!snappingEnabled)
                castLaserSegmentsWithDirection(character.Position, GetGlobalMousePosition() - character.Position);
            else
                castLaserSegmentsWithDirection(character.Position, snappedDirection.Normalized());
            controlLaserLength();

        }
        else
        {
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i].ClearPoints();
            }
        }


    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        //Line2D line1 = GetNode<Line2D>("../LineSegment1");
        //Sprite2D spriteTest = GetNode<Sprite2D>("/root/Main/SubViewportContainer/SubViewport/Node2D/colored wall sprite");
        Sprite2D spriteTest = WorldData.Instance.Sprites[0];
        //GD.Print(lineIntersectsSprite(seg1, spriteTest));

        seg1.Modulate = new Color(1.0f, 1.0f, 1.0f, 1.0f);
        if (lineIntersectsSprite(seg1, spriteTest))
            seg1.Modulate = spriteTest.Modulate;
        //spriteTest.Modulate = new Color(0.6f, 1.0f, 0.8f, 1.0f);
        //GD.Print("R: ", spriteTest.Modulate.R, ", G: ", spriteTest.Modulate.G, ", B: ", spriteTest.Modulate.B);
        if (Input.IsKeyPressed(Key.W)) lineExtension += 5f;
        if (Input.IsKeyPressed(Key.S)) lineExtension -= 5f;

        if (Input.IsActionJustPressed("copy"))
        {
            makePlayerCopy();
            GetParent().GetParent().QueueFree();
        }

        //if (Input.IsKeyPressed(Key.W)) startPoint -= new Vector2(0.0f, 1.0f) * 15.0f * (float)delta;
        //if (Input.IsKeyPressed(Key.S)) startPoint += new Vector2(0.0f, 1.0f) * 15.0f * (float)delta;
        //if (Input.IsKeyPressed(Key.A)) startPoint -= new Vector2(1.0f, 0.0f) * 15.0f * (float)delta;
        //if (Input.IsKeyPressed(Key.D)) startPoint += new Vector2(1.0f, 0.0f) * 15.0f * (float)delta;


        //seg1Mat.SetShaderParameter("Color", new Vector4(0.3f, 0.6f, 0.7f, 1.0f));

    }
}
