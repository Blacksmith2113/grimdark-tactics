using System;
using Godot;

public partial class MainMenu : Control
{
	[Export] private Button _exit;
	[Export] private Button _play;

	private const string GameScenePath = "res://scenes/game.tscn";
	public override void _Ready()
	{
		_exit.Pressed += OnExitPressed;
		_play.Pressed += OnPlayPressed;
	}

	public override void _Process(double delta)
	{
	}

	private void OnExitPressed()
	{
		GetTree().Quit();
	}
	private void OnPlayPressed()
	{
		GetTree().ChangeSceneToFile(GameScenePath);
	}
}
