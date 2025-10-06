namespace Godot;

using Godot;
using System;

public partial class About: Control
{
	public Panel backdrop;
	public PanelContainer modal;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		backdrop = GetNode<Panel>("./Panel");
		modal = GetNode<PanelContainer>("./WoodenPanel");
		
		Color backdropColor = backdrop.Modulate;
		Color modalColor = modal.Modulate;
		
		backdropColor.A = 0.0f;
		modalColor.A = 0.0f;
		
		modal.Modulate = modalColor;
		modal.Modulate = modalColor;
		
		this.Visible = false;
	}
	
	public void showAbout() {
		this.Visible = true;
		
		var tween = CreateTween();
		tween.SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);      
		tween.TweenProperty(backdrop, "modulate:a", 1.0f, 0.2f);
		tween.TweenProperty(modal, "modulate:a", 1.0f, 0.2f);
	}
	
	public void hideAbout() {
		var tween = CreateTween();
		tween.SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);      
		tween.TweenProperty(modal, "modulate:a", 0.0f, 0.2f);
		tween.TweenProperty(backdrop, "modulate:a", 0.0f, 0.2f);
	
		tween.Finished += () => {
			this.Visible = false;	
		};
	}
	
	public void _on_button_pressed() {
		hideAbout();
	}
}
