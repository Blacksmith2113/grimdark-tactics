using System;
using Godot;

public partial class MainMenu : Control
{
	private const string GameScenePath = "res://scenes/game.tscn";
	
	[Export] private Button _exit;
	[Export] private Button _play;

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
