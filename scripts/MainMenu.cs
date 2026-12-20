using System;
using Godot;
using Godot.NativeInterop;

public partial class MainMenu : Control
{
	// Called when the node enters the scene tree for the first time.

	public override void _Ready()
	{
		var exit = GetNode<Button>("VBoxContainer/ButtonExit");
		var play = GetNode<Button>("VBoxContainer/ButtonPlay");
		exit.Pressed += OnExitPressed;
		play.Pressed += OnPlayPressed;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.

	public override void _Process(double delta)
	{
	}

	public void OnExitPressed()
	{
		GetTree().Quit();
	}
	public void OnPlayPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/game.tscn");
	}
}
