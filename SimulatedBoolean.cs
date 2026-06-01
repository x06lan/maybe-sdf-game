using System;
using System.Collections.Generic;
using System.Linq;

using Godot;
using GodotTool;

namespace MSG;

public partial class SimulatedBoolean : Node2D
{
	enum PolygonsColor
	{
		Red,
		Green,
		Blue,
		Cyan,
		Magenta,
		Yellw,
		White,

		MAXCOUNT,
	}
	[Export] private Godot.Collections.Dictionary<PolygonsColor, Color> colorConfig { get; set; } = [];
	[Export] private float preview_line_width = 2;
	private readonly Dictionary<PolygonsColor, UnstableFixedArray<SimulatedPolygon>> polygons = new()
	{
		{PolygonsColor.Red, new(30)},
		{PolygonsColor.Green, new(30)},
		{PolygonsColor.Blue, new(30)},
		{PolygonsColor.Cyan, new(30)},
		{PolygonsColor.Magenta, new(30)},
		{PolygonsColor.Yellw, new(30)},
		{PolygonsColor.White, new(30)},
	};
	private readonly SimulatedPolygon preview_polygon = new() ;
	private PolygonsColor current_preview_color;

	public override void _Ready()
	{
		preview_polygon._shape = new(MSGPolygon.GetCricle(5));
		preview_polygon._shape.Scale = new(100, 100);
		//AddChild(preview_polygon);


		// add static ground for collision
		var ground = new StaticBody2D();
		var collsion  = new CollisionShape2D();
		var collsionShape= new RectangleShape2D();
		collsionShape.Size = new Vector2(1000, 100);

		collsion.Shape = collsionShape;
		ground.Position = new(100, 800);
		ground.Rotation = Mathf.Pi/10;
		ground.AddChild(collsion);
		AddChild(ground);
	}

	public override void _Draw()
	{
		foreach (var (k, v) in polygons)
		{
			foreach (var poly in v)
			{
				DrawColoredPolygon(poly._shape.TransformedShape, colorConfig[k], null, null);
			}
		}

		DrawPolyline(preview_polygon._shape.TransformedShape, colorConfig[current_preview_color].Lerp(new(1, 1, 1, 0), 0.5f), preview_line_width, true);
	}
	public override void _PhysicsProcess(double delta)
	{
		QueueRedraw();
	}


	public override void _Process(double delta)
	{
		var pos = GetGlobalMousePosition();
		preview_polygon._shape.Position = pos;

		if (Input.IsActionJustPressed(ProjectInput.PUT_POLYGON))
		{
			var sameColor = polygons[current_preview_color];
			if (MSGPolygon.IsIntersects(preview_polygon._shape, sameColor.Select(p => p._shape).ToArray().AsSpan()))
			{
				GD.Print("Can't overlay same color polygon");
				return;
			}

			var placed = new SimulatedPolygon();
			placed._shape = new(preview_polygon._shape);

			placed.Position = pos;
			placed.Scale = new(100, 100);

			//current_preview_color start from 0 and all collsion objet default to layer 1
			var layer = (int)(current_preview_color+2);

			
			placed.CollisionLayer = (uint) 1 << layer;
			placed.CollisionMask =  (uint) 1 << layer | 1;

			// set the collsion only availble to same color inignore other color
			AddChild(placed);
			sameColor.Add(placed);
		}

		var colorChangeDir = 0;
		if (Input.IsActionJustPressed(ProjectInput.CHANGE_COLOR_NEXT))
		{
			colorChangeDir = 1;
		}
		else if (Input.IsActionJustPressed(ProjectInput.CHANGE_COLOR_PREV))
		{
			colorChangeDir = -1;
		}
		var max = (int)PolygonsColor.MAXCOUNT;
		current_preview_color = (PolygonsColor)(((int)current_preview_color + colorChangeDir % max + max) % max);

	}
}
