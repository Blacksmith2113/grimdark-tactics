using Godot;

[GlobalClass]
public partial class ModelData : Resource
{
    [Export] public float BaseDiameter { get; set; } = 32f;
    [Export] public Texture2D Texture { get; set; }
}