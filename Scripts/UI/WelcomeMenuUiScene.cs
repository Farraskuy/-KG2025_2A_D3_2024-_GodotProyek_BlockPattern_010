using Godot;
using System;
using System.Collections.Generic;

public partial class WelcomeMenuUiScene : Control
{
	public enum MenuType
	{
		Main,
		Karya
	}

	private MarginContainer menuMain;
	private MarginContainer menuKarya;
	private Vector2 screenSize;
	private MarginContainer currentMenu;

	public float transitionTime = 0.2f;

	public override void _Ready()
	{
		screenSize = GetViewport().GetVisibleRect().Size;

		menuMain = GetNode<MarginContainer>("./MenuMain");
		menuKarya = GetNode<MarginContainer>("./MenuKarya");

		menuMain.GlobalPosition = new Vector2(0, screenSize.Y - menuMain.Size.Y);
		menuKarya.GlobalPosition = new Vector2(- menuKarya.Size.X,  screenSize.Y - menuKarya.Size.Y);
		
		currentMenu = menuMain;
	}

	public void ShowMenu(MenuType menu)
	{
		MarginContainer targetMenu = null;

		switch (menu)
		{
			case MenuType.Main:
				targetMenu = menuMain;
				break;
			case MenuType.Karya:
				targetMenu = menuKarya;
				break;
			default:
				GD.PrintErr("Unknown menu: " + menu);
				return;
		}

		if (targetMenu == currentMenu) return;

		float baseY = screenSize.Y - targetMenu.Size.Y;

		var tweenOut = CreateTween();
		tweenOut.TweenProperty(
			currentMenu,
			"global_position",
			new Vector2(- currentMenu.Size.X, baseY),
			transitionTime
		);

		var tweenIn = CreateTween();
		tweenIn.TweenProperty(
			targetMenu,
			"global_position",
			new Vector2(0, baseY),
			transitionTime
		);

		currentMenu = targetMenu;
	}
	
	public void _on_btn_list_karya_pressed() {
		ShowMenu(MenuType.Karya);
	}
	
	public void _on_btn_back_pressed(){
		ShowMenu(MenuType.Main);
	}
	
	public void _on_btn_about_pressed() {
		// Naik ke parent MainScene
		Node parent = GetParent();

		// Ambil node AboutScene
		About aboutScene = parent.GetNode<About>("About");

		// Panggil fungsi
		aboutScene.showAbout();
	}
	
	public void _on_btn_guide_pressed() {
		// Naik ke parent MainScene
		Node parent = GetParent();

		// Ambil node AboutScene
		Guide guideScene = parent.GetNode<Guide>("Guide");

		// Panggil fungsi
		guideScene.showGuide();
	}
	
	public void _on_btn_karya_1_pressed() {
		GetTree().ChangeSceneToFile("res://Scenes/Karya/Karya1.tscn");
	}
	
	public void _on_btn_karya_2_pressed() {
		GetTree().ChangeSceneToFile("res://Scenes/Karya/Karya2.tscn");
	}
	
	public void _on_btn_karya_3_pressed() {
		GetTree().ChangeSceneToFile("res://Scenes/Karya/Karya3.tscn");
	}
	
	public void _on_btn_karya_4_pressed() {
		GetTree().ChangeSceneToFile("res://Scenes/Karya/Karya4.tscn");
	}
	
	public void _on_btn_karya_5_pressed() {
		GetTree().ChangeSceneToFile("res://Scenes/Karya/Karya5.tscn");
	}
	
	public void _on_btn_karya_6_pressed() {
		GetTree().ChangeSceneToFile("res://Scenes/Karya/Karya6.tscn");
	}
	
	public void _on_btn_exit_pressed() {
		GetTree().Quit();
	}
}
