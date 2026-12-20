using System;
using Godot;


public partial class PauseMenu : Control
{
	// Called when the node enters the scene tree for the first time.


	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		Hide();

		var resume = GetNode<Button>("ColorRect/VBoxContainer/ButtonResume");
		var mainMenu = GetNode<Button>("ColorRect/VBoxContainer/ButtonMainMenu");
		var exitToDesktop = GetNode<Button>("ColorRect/VBoxContainer/ButtonExitGame");


		resume.Pressed += OnResumePressed;
		mainMenu.Pressed += OnExitToMainMenuPressed;
		exitToDesktop.Pressed += OnExitToDesktop;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.


	public override void _Process(double delta)
	{
	}

	public void TogglePause()
	{
		bool isPaused = !GetTree().Paused;
		GetTree().Paused = isPaused;
		Visible = isPaused;
	}

	public void OnResumePressed()
	{
		TogglePause();
	}

	public void OnExitToMainMenuPressed()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://scenes/Main_Menu.tscn");
	}

	public void OnExitToDesktop()
	{
		GetTree().Quit();
	}
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey key &&
			key.Keycode == Key.Escape &&
			key.Pressed &&
			!key.Echo)
		{
			TogglePause();
			GetViewport().SetInputAsHandled();
		}
	}
}
