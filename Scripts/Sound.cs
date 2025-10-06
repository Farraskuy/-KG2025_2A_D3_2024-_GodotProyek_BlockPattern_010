using Godot;
using System;

public partial class Sound : Node2D
{
	private AudioStreamPlayer2D hoverPlayer;
	private AudioStreamPlayer2D clickPlayer;
	
	private void BindButtonsRecursive(Node parent)
	{
		foreach (Node child in parent.GetChildren())
		{
			if (child is Button btn)
			{
				btn.MouseEntered += () => hoverPlayer.Play(0.6f);
				btn.Pressed += () => clickPlayer.Play();
			}

			if (child.GetChildCount() > 0)
				BindButtonsRecursive(child);
		}
	}

	public override void _Ready()
	{
		hoverPlayer = GetNode<AudioStreamPlayer2D>("HoverPlayer");
		clickPlayer = GetNode<AudioStreamPlayer2D>("ClickPlayer");

		// Bind semua tombol di scene ini
		BindButtonsRecursive(this);

		// Bind tombol di parent scene (grandparent)
		Node grandParent = GetParent()?.GetParent();
		if (grandParent != null)
			BindButtonsRecursive(grandParent);
	}
}
