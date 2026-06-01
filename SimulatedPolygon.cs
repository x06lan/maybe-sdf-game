using Godot;

namespace MSG;

public partial class SimulatedPolygon : RigidBody2D
{
	public MSGPolygon _shape;
	private CollisionPolygon2D _collision;
	//private CollisionShape2D _collision;
	private Transform2D _transform;


	public void Shape(Vector2[] shape)
	{
		_shape = new(shape);
	}

	public override void _Ready()
	{
		// test with circle
		// _collision = new CollisionShape2D();
		// var cicle = new CircleShape2D();
		// cicle.Radius =_shape.Scale.X;
		// _collision.Shape = cicle;
		// AddChild(_collision);

		// test with polygon
		_collision = new CollisionPolygon2D();
		_shape.Position = new(0, 0);
		_shape.Rotation = 0;
		//_collision.Polygon = _shape.Shape;
		//_shape.Position = Position;
		_collision.Polygon = _shape.TransformedShape;
		// _collision.Position = _shape.Position;
		
		CollisionLayer = _shape.C;
		AddChild(_collision);
		_shape.Position = Position;
		
	}
	public override void _Process(double delta)
	{
		var neoPos = Position;
		//neoPos.X += 100;
		_shape.Position = neoPos;
		_shape.Rotation = Rotation;
	}

	public override void _IntegrateForces(PhysicsDirectBodyState2D state)
	{
		if (_shape == null) return;

		GD.Print($"Shape position: {_shape.Position} rotation: {_shape.Rotation} scale: {_shape.Scale}");
		GD.Print($"root position: {Position} rotation: {Rotation} scale: {Scale}");
		GD.Print($"state position: {state.Transform.Origin} rotation: {state.Transform.Rotation} scale: {state.Transform.Scale}");
	}
}
