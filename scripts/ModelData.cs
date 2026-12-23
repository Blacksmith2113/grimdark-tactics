using Godot;

[GlobalClass]
public partial class ModelData : Resource
{
	[Export] public float BaseDiameterMm { get; private set; } = 32f;
	[Export] public Texture2D Texture { get; private set; }
}