using Godot;
using System;

public partial class GameName : Sprite2D
{
	private float time = 0f;         
	public float speed = 1f;  
	public float amplitude = 3f; 
	private Vector2 startPos;

	public override void _Ready()
	{
		startPos = Position; 
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		time += (float)delta * speed;
		Position = new Vector2(
			startPos.X, 
			startPos.Y + Mathf.Sin(time) * amplitude
		);
	}
}
