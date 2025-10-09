using Godot;
using System;

public partial class Board : Control
{
	private PanelContainer basePanel;
	private int offsetMargin = 10;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Vector2 windowSize = GetViewport().GetVisibleRect().Size;
		
		this.ShowBehindParent = true;
		
		basePanel = GetNode<PanelContainer>("./WoodenPanel");
		basePanel.Position = new Vector2(ScreenUtils.MarginLeft - offsetMargin, ScreenUtils.MarginTop - offsetMargin);
		basePanel.CustomMinimumSize = new Vector2(windowSize.X + offsetMargin * 2 - ScreenUtils.MarginLeft * 2, windowSize.Y + offsetMargin * 2 - ScreenUtils.MarginTop * 2);
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		ScreenUtils.Initialize(GetViewport());
	}
}
