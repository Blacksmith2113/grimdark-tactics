using System;
using Godot;


public partial class TableMap : Node2D
{
	private bool _isLeftClickHeld = false;
	private Vector2 _clickedMouse;
	private Vector2 _clickedCamera;
	[Export] private Camera2D _camera;
	[Export] private Area2D _mapArea;

	public override void _Ready()
	{
		_mapArea.InputEvent += OnMapClicked;
	}

	public override void _Process(double delta)
	{
	}

	private void OnMapClicked(Node viewport, InputEvent @event, long shapeIdx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed)
		{
			_isLeftClickHeld = true;
			_clickedMouse = GetViewport().GetMousePosition();
			_clickedCamera = GlobalPosition; // pozycja mapy, nie kamery
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left && !mouseButton.Pressed)
		{
			_isLeftClickHeld = false;
		}
		if (@event is InputEventMouseMotion mouseMotion && _isLeftClickHeld)
		{

			var currentMouse = GetViewport().GetMousePosition();
			GlobalPosition = _clickedCamera + (currentMouse - _clickedMouse);
		}
	}
}