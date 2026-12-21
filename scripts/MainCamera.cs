using Godot;

public partial class MainCamera : Camera2D
{
	private const string ZoomInAction = "zoom_in";
	private const string ZoomOutAction = "zoom_out";

	[Export] private float _minZoom = 0.5f;
	[Export] private float _maxZoom = 1f;
	[Export] private float _zoomStep = 0.2f;

	public override void _Ready()
	{
		AnchorMode = AnchorModeEnum.DragCenter;
	}

	public override void _Process(double delta)
	{
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed(ZoomInAction))
		{
			ApplyZoom(+_zoomStep);
		}
		if (@event.IsActionPressed(ZoomOutAction))
		{
			ApplyZoom(-_zoomStep);
		}
	}

	private void ApplyZoom(float change)
	{
		float newZoom = Zoom.X + change;
		newZoom = Mathf.Clamp(newZoom, _minZoom, _maxZoom);
		Zoom = new Vector2(newZoom, newZoom);
	}
}