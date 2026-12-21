using Godot;

public partial class TableMap : Node2D
{
	[Export] private TileMapLayer _ground;

	public Rect2 GetMapRect()
	{
		Rect2I tileRect = _ground.GetUsedRect();
		Vector2I tileSize = _ground.TileSet.TileSize;
		return new Rect2(tileRect.Position * tileSize, tileRect.Size * tileSize);
	}
}