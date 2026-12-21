using System;
using Godot;


public partial class PauseMenu : Control
{
	[Export] private Button _resume;
	[Export] private Button _mainMenu;
	[Export] private Button _exitToDesktop;

	private const string PauseAction = "pause";

	private const string MainMenuScenePath = "res://scenes/Main_Menu.tscn";

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		Hide();

		_resume.Pressed += OnResumePressed;
		_mainMenu.Pressed += OnExitToMainMenuPressed;
		_exitToDesktop.Pressed += OnExitToDesktop;
	}

	public override void _Process(double delta)
	{
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed(PauseAction))
		{
			TogglePause();
			GetViewport().SetInputAsHandled();
		}
	}

	private void TogglePause()
	{
		bool isPaused = !GetTree().Paused;
		GetTree().Paused = isPaused;
		Visible = isPaused;
	}

	private void OnResumePressed()
	{
		TogglePause();
	}

	private void OnExitToMainMenuPressed()
	{
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile(MainMenuScenePath);
	}

	private void OnExitToDesktop()
	{
		GetTree().Quit();
	}
}
