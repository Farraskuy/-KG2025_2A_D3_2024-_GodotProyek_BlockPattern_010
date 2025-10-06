namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya6 : Node2D
{
	
	private Button prefButton;
	private Label navLabel;
	private Button nextButton;
	
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();
	private float[] midPoint;
	
	private String[] navLabelText = {
		"Lingkaran",
		"Garis",
		"Persegi",	
		"Persegi panjang",
		"Lingkaran",	
		"Segitiga Siku-Siku",
		"Trapesium Siku-Siku",
		"Trapesium Sama Kaki",
		"Jajargenjang"
	};
	
	private int state = 0;
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		QueueRedraw();
		
		midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		prefButton = GetNode<Button>("VBoxContainer/HBoxContainer2/Prev");
		nextButton = GetNode<Button>("VBoxContainer/HBoxContainer2/Next");
		navLabel = GetNode<Label>("VBoxContainer/HBoxContainer2/PanelContainer/Label");
	}

	public override void _Draw()
	{
		if(state == 0) MyLingkaran();
		else if(state == 1) MyGarisGaris();
		else if(state == 2) MyPersegi();
		else if(state == 3) MyPersegiPanjang();
		else if(state == 4) MySegitigaSikuSiku();
		else if(state == 5) MyTrapesiumSiku();
		else if(state == 6) MyTrapesiumSamaKaki();
		else if(state == 7) MyJajarGenjang();

		navLabel.Text = navLabelText[state];
	}
	
	public void _on_prev_pressed() {
		if (state - 1 < 0) {
			state = 6;
		} else {
			state--;	
		}
		GD.Print(state);
		QueueRedraw();
	}
	
	public void _on_next_pressed() {
		if (state + 1 > 6) {
			state = 0;
		} else {
			state++;
		}
		GD.Print(state);
		QueueRedraw();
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
	
	public void MyLingkaran() {
		float[] midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		float x = midPoint[0];
		float y = midPoint[1];
		
		var lingkaran = _bentukDasar.Lingkaran(new Vector2(x, y), 50);
		GraphicsUtils.PutPixelAll(this, lingkaran, GraphicsUtils.DrawStyle.StripStrip, Godot.Colors.Red, 3, 2);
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
	
	private void MyGarisGaris() {
		
		Primitif prim = new Primitif();
		float[] midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		float x = midPoint[0];
		float y = midPoint[1];
		
		
		// kuadran 1
		List<Vector2> res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 25, ScreenUtils.MarginTop + 8, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 5, y - 20));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, Godot.Colors.Red, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 20, ScreenUtils.MarginTop + 11, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 10, y - 17));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, Godot.Colors.Lime, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 15, ScreenUtils.MarginTop + 14, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 15, y - 14));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, Godot.Colors.Blue, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 10, ScreenUtils.MarginTop + 17, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 20, y - 11));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, Godot.Colors.Yellow, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 5, ScreenUtils.MarginTop + 20, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 25, y - 8));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, Godot.Colors.Magenta, 1, 2);
		
		// kuadran 2
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 25, y - 25, x - 5, ScreenUtils.MarginTop + 5));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 20, y - 20, x - 10, ScreenUtils.MarginTop + 10));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Lime, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 15, y - 15, x - 15, ScreenUtils.MarginTop + 15));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 10, y - 10, x - 20, ScreenUtils.MarginTop + 20));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Yellow, 1, 2);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 5, y - 5, x - 25, ScreenUtils.MarginTop + 25));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Magenta, 1, 2);
		
		
		
		
		// kuadran 3
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 25, y + 8, x - 5, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 20));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Red, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 20, y + 11, x - 10, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 17));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Lime, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 15, y + 14, x - 15, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 14));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Blue, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 10, y + 17, x - 20, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 11));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Yellow, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft + 5, y + 20, x - 25, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 8));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Magenta, 1, 1);
		
		
		
		
		// kuadran 1
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 25, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 25, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 5, y + 5));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Red, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 20, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 20, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 10, y + 10));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Lime, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 15, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 15, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 15, y + 15));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Blue, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 10, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 10, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 20, y + 20));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Yellow, 1, 1);
		
		res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(x + 5, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop - 5, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft - 25, y + 25));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.EllipseDot, Godot.Colors.Magenta, 1, 1);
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
