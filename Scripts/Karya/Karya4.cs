namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya4 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();
	private float[] midPoint;
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		QueueRedraw();
		
		midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		
	}

	public override void _Draw()
	{
		MarginPixel();
		MyGaris();
		MyPersegi();
		MyPersegiPanjang();
		MySegitigaSikuSiku();
		MyTrapesiumSiku();
		MyTrapesiumSamaKaki();
		MyJajarGenjang();
	}

private void MyPersegi()
	{
		int panjang = 30;
		// Slot: Pojok kiri atas setiap kuadran
		int offsetX = 20;
		int offsetY = 75;

		var q1 = _bentukDasar.Persegi(midPoint[0] + offsetX, midPoint[1] + offsetY, panjang);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);

		var q2 = _bentukDasar.Persegi(midPoint[0] - offsetX - panjang, midPoint[1] + offsetY, panjang);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);

		var q3 = _bentukDasar.Persegi(midPoint[0] - offsetX - panjang, midPoint[1] - offsetY - panjang, panjang);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);

		var q4 = _bentukDasar.Persegi(midPoint[0] + offsetX, midPoint[1] - offsetY - panjang, panjang);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);
	}

	private void MyPersegiPanjang()
	{
		int lebar = 60;
		int tinggi = 30;
		// Slot: Atas-tengah setiap kuadran
		int offsetX = 85;
		int offsetY = 75;

		var q1 = _bentukDasar.PersegiPanjang(midPoint[0] + offsetX, midPoint[1] + offsetY, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Magenta);

		var q2 = _bentukDasar.PersegiPanjang(midPoint[0] - offsetX - lebar, midPoint[1] + offsetY, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Yellow);

		var q3 = _bentukDasar.PersegiPanjang(midPoint[0] - offsetX - lebar, midPoint[1] - offsetY - tinggi, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Cyan);

		var q4 = _bentukDasar.PersegiPanjang(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Purple);
	}

	private void MySegitigaSikuSiku()
	{
		int alas = 40;
		int tinggi = 40;
		// Slot: Atas-kanan setiap kuadran
		int offsetX = 170;
		int offsetY = 75;

		var q1 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);

		var q2 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] + offsetY), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);

		var q3 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] - offsetY - tinggi), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);

		var q4 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);
	}

	private void MyTrapesiumSiku()
	{
		int atas = 20;
		int bawah = 40;
		int tinggi = 30;
		// Slot: Bawah-kiri setiap kuadran
		int offsetX = 20;
		int offsetY = 20;

		var q1 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);

		var q2 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);

		var q3 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);

		var q4 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);
	}

	private void MyJajarGenjang()
	{
		int alas = 50;
		int tinggi = 30;
		int miring = 15;
		// Slot: Bawah-tengah setiap kuadran
		int offsetX = 85;
		int offsetY = 20;

		var q1 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);
		
		var q2 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] + offsetY), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);

		var q3 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] - offsetY - tinggi), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		
		var q4 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);
	}
	
	private void MyTrapesiumSamaKaki()
	{
		int atas = 25;
		int bawah = 50;
		int tinggi = 30;
		// Slot: Bawah-kanan setiap kuadran
		int offsetX = 170;
		int offsetY = 20;
		
		var q1 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);
		
		var q2 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);
		
		var q3 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		
		var q4 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);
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
