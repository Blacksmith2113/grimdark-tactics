using Godot;

public partial class Model : Area2D
{
	[Export] private ModelData _data;
	[Export] private Sprite2D _sprite;
	[Export] private CollisionShape2D _collisionShape;

	public override void _Ready()
	{
		if (_data == null)
		{
			GD.PushError($"{Name}: assign ModelData in the inspector");
			return;
		}
		_sprite.Texture = _data.Texture;
		float diameterPx = TableScale.MillimetersToPixels(_data.BaseDiameterMm);
		float spriteScale = diameterPx / _sprite.Texture.GetWidth();
		var circleShape = new CircleShape2D();
		circleShape.Radius = diameterPx / 2;
		_collisionShape.Shape = circleShape;
		_sprite.Scale = new Vector2(spriteScale, spriteScale);
	}
}
