using System;
using Godot;

public partial class MainCamera : Camera2D
{
	private const string ZoomInAction = "zoom_in";
	private const string ZoomOutAction = "zoom_out";
	private const string PanCameraAction = "pan_camera";

	[Export] private float _maxZoom = 1f;
	[Export] private float _zoomStep = 0.2f;
	[Export] private TableMap _tableMap;

	private float _minZoom = 0.5f;
	private Rect2 _mapRect;

	public override void _Ready()
	{
		FitToMap();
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
		if (Input.IsActionPressed(PanCameraAction) && @event is InputEventMouseMotion mouseMotion)
		{
			Position -= mouseMotion.Relative / Zoom;
			ClampPosition();
		}
	}

	private void ApplyZoom(float change)
	{
		float newZoom = Zoom.X + change;
		newZoom = Mathf.Clamp(newZoom, _minZoom, _maxZoom);
		Zoom = new Vector2(newZoom, newZoom);
		ClampPosition();
	}

	private void FitToMap()
	{
		_mapRect = _tableMap.GetMapRect();
		Rect2 viewportRect = GetViewportRect();
		Vector2 fitRatios = viewportRect.Size / _mapRect.Size;
		float fitZoom = Mathf.Min(fitRatios.X, fitRatios.Y);
		Zoom = new Vector2(fitZoom, fitZoom);
		_minZoom = fitZoom;

		Position = _mapRect.GetCenter();
	}

	private void ClampPosition()
	{
		Vector2 halfView = (GetViewportRect().Size / Zoom) / 2;
		Vector2 minLimit = _mapRect.Position + halfView;
		Vector2 maxLimit = _mapRect.End - halfView;
		float x;
		if (minLimit.X > maxLimit.X)
		{
			x = _mapRect.GetCenter().X;
		}
		else
		{
			x = Mathf.Clamp(Position.X, minLimit.X, maxLimit.X);
		}
		float y;
		if (minLimit.Y > maxLimit.Y)
		{
			y = _mapRect.GetCenter().Y;
		}
		else
		{
			y = Mathf.Clamp(Position.Y, minLimit.Y, maxLimit.Y);
		}
		Position = new(x, y);
	}
}