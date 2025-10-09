namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya5 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		QueueRedraw();
	}

	public override void _Draw()
	{
		MarginPixel();
		MyGaris();
		MyLingkaran();
		MyElips();
	}
	
	public void MyLingkaran() {
		float[] midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		float x = midPoint[0];
		float y = midPoint[1];
		
		var lingkaran = _bentukDasar.Lingkaran(new Vector2(x - 75, y - 75), 50);
		GraphicsUtils.PutPixelAll(this, lingkaran, GraphicsUtils.DrawStyle.StripStrip, Godot.Colors.Red, 3, 2);
	}
	
	public void MyElips() {
		float[] midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		float x = midPoint[0];
		float y = midPoint[1];
		
		List<Vector2> points = new List<Vector2>() { new Vector2(x + 50, y + 75) };
		
		
		var elips = _bentukDasar.Elips(new Vector2(x + 50, y + 75), 25, 50);
		GraphicsUtils.PutPixelAll(this, elips, GraphicsUtils.DrawStyle.StripStrip, Godot.Colors.Blue, 3, 2);
	}
	
	private void MyGaris() {
		Primitif prim = new Primitif();
		float[] midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		float x = midPoint[0];
		float y = midPoint[1];
		
		List<Vector2> res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft, y, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft, y));
		res.AddRange(prim.LineBresenham(x, ScreenUtils.MarginTop, x, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(4), 3, 2);
	}

	private void MarginPixel(){
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6));
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}
}	
