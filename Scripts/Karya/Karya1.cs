namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya1 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();
	
	Label mylabel;
	
	private float[] midPoint;
	public override void _Ready()
	{
		// Asumsikan ScreenUtils, GraphicsUtils, ColorUtils, NodeUtils, dan Primitif sudah ada di proyek Anda
		ScreenUtils.Initialize(GetViewport()); 
		QueueRedraw();
		
		mylabel = GetNode<Label>("Label");
		
		midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
	}

	public override void _Draw()
	{
		//MarginPixel();
		//MyGaris();
		//MyPersegi();
		//MyPersegiPanjang();
		//MySegitigaSikuSiku();
		//MyTrapesiumSiku();
		//MyTrapesiumSamaKaki();
		//MyJajarGenjang();
	}
	
	public override void _Process(double delta) {
		Vector2 mousePosition = GetViewport().GetMousePosition();
		
		mylabel.Text = $"Mouse x:{mousePosition.X} y:{mousePosition.Y}";	
	}

	// 1. Transformasi: Translasi (Pergeseran)
	private void MyPersegi()
	{
		int panjang = 30;
		int offsetX = 20;
		int offsetY = 75;

		// Q1, Q3, Q4: Bentuk Asli
		var q1 = _bentukDasar.Persegi(midPoint[0] + offsetX, midPoint[1] - offsetY - panjang, panjang);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);
		var q3 = _bentukDasar.Persegi(midPoint[0] - offsetX - panjang, midPoint[1] - offsetY - panjang, panjang);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		var q4 = _bentukDasar.Persegi(midPoint[0] + offsetX, midPoint[1] + offsetY, panjang);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);

		// Q2: Diberi Transformasi Translasi
		var q2 = _bentukDasar.Persegi(midPoint[0] - offsetX - panjang, midPoint[1] + offsetY, panjang);
		Matrix4x4 matrixTranslasi = TransformasiFast.Identity();
		_transformasi.Translation(ref matrixTranslasi, -50, -65); // Geser 30 ke kiri, 25 ke atas
		List<Vector2> translatedPoints = _transformasi.GetTransformPoint(matrixTranslasi, q2);
		GraphicsUtils.PutPixelAll(this, translatedPoints, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);
	}

	// 2. Transformasi: Scaling (Penskalaan)
	private void MyPersegiPanjang()
	{
		int lebar = 60;
		int tinggi = 30;
		int offsetX = 85;
		int offsetY = 75;

		// Q1, Q3, Q4: Bentuk Asli
		var q1 = _bentukDasar.PersegiPanjang(midPoint[0] + offsetX, midPoint[1] + offsetY, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Magenta);
		var q3 = _bentukDasar.PersegiPanjang(midPoint[0] - offsetX - lebar, midPoint[1] - offsetY - tinggi, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Cyan);
		var q4 = _bentukDasar.PersegiPanjang(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi, lebar, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Purple);

		// Q2: Diberi Transformasi Scaling
		var q2 = _bentukDasar.PersegiPanjang(midPoint[0] - offsetX - lebar, midPoint[1] + offsetY, lebar, tinggi);
		Matrix4x4 matrixScaling = TransformasiFast.Identity();
		Vector2 pivot = q2[0]; // Pivot di pojok kiri atas
		_transformasi.Scaling(ref matrixScaling, 1.5f, 0.5f, pivot); // Lebar 1.5x, Tinggi 0.5x
		List<Vector2> scaledPoints = _transformasi.GetTransformPoint(matrixScaling, q2);
		GraphicsUtils.PutPixelAll(this, scaledPoints, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Yellow);
	}

	// 3. Transformasi: Rotasi (Perputaran)
	private void MySegitigaSikuSiku()
	{
		int alas = 40;
		int tinggi = 40;
		int offsetX = 170;
		int offsetY = 75;

		// Q1, Q3, Q4: Bentuk Asli
		var q1 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);
		var q3 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] - offsetY - tinggi), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		var q4 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), alas, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);

		// Q2: Diberi Transformasi Rotasi
		var q2 = _bentukDasar.SegitigaSiku(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] + offsetY), alas, tinggi);
		Matrix4x4 matrixRotasi = TransformasiFast.Identity();
		Vector2 pivot = q2[0]; // Pivot di sudut siku-siku
		
		_transformasi.RotationClockwise(ref matrixRotasi, Mathf.DegToRad(45), pivot); // Putar 60 derajat searah jarum jam
		List<Vector2> rotatedPoints = _transformasi.GetTransformPoint(matrixRotasi, q2);
		GraphicsUtils.PutPixelAll(this, rotatedPoints, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);
	}

	// 4. Transformasi: Translasi + Scaling
	private void MyTrapesiumSiku()
	{
		int atas = 20;
		int bawah = 40;
		int tinggi = 30;
		int offsetX = 20;
		int offsetY = 20;

		// Q1, Q3, Q4: Bentuk Asli
		var q1 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);
		var q3 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		var q4 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);

		// Q2: Diberi Transformasi Translasi lalu Scaling
		var q2 = _bentukDasar.TrapesiumSiku(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] + offsetY), atas, bawah, tinggi);
		Matrix4x4 matrixGabungan = TransformasiFast.Identity();
		// 1. Translasi dulu
		_transformasi.Translation(ref matrixGabungan, -20, 15);
		List<Vector2> transformedPoints = _transformasi.GetTransformPoint(matrixGabungan, q2);
		// 2. Scaling kemudian
		_transformasi.Scaling(ref matrixGabungan, 4f, 1f, transformedPoints[0]); 
		transformedPoints = _transformasi.GetTransformPoint(matrixGabungan, transformedPoints);
		
		GraphicsUtils.PutPixelAll(this, transformedPoints, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);
	}
	
	// 5. Transformasi: Scaling + Translasi
	private void MyJajarGenjang()
	{
		int alas = 50;
		int tinggi = 30;
		int miring = 15;
		int offsetX = 85;
		int offsetY = 20;
		
		// Q1, Q3, Q4: Bentuk Asli
		var q1 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);
		var q3 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] - offsetY - tinggi), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		var q4 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), alas, tinggi, miring);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);

		// Q2: Diberi Transformasi Scaling lalu Translasi
		var q2 = _bentukDasar.JajarGenjang(new Vector2(midPoint[0] - offsetX - alas, midPoint[1] + offsetY), alas, tinggi, miring);
		Matrix4x4 matrixGabungan = TransformasiFast.Identity();
		// 1. Scaling dulu
		_transformasi.Scaling(ref matrixGabungan, 1f, 1.5f, new Vector2(midPoint[0] - offsetX - alas, midPoint[1] + offsetY)); // Scaling dari titik asal (0,0)
		List<Vector2> transformedPoints = _transformasi.GetTransformPoint(matrixGabungan, q2);
		_transformasi.Translation(ref matrixGabungan, -70, -30);
		transformedPoints = _transformasi.GetTransformPoint(matrixGabungan, transformedPoints);
		
		GraphicsUtils.PutPixelAll(this, transformedPoints, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);
	}
	
	// 6. Transformasi: Refleksi (Pencerminan)
	private void MyTrapesiumSamaKaki()
	{
		int atas = 25;
		int bawah = 50;
		int tinggi = 30;
		int offsetX = 170;
		int offsetY = 20;
		
		// Q1, Q3, Q4: Bentuk Asli
		var q1 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] + offsetX, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q1, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Red);
		var q3 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q3, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Green);
		var q4 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] + offsetX, midPoint[1] - offsetY - tinggi), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q4, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Blue);

		var q2 = _bentukDasar.TrapesiumSamaKaki(new Vector2(midPoint[0] - offsetX - bawah, midPoint[1] + offsetY), atas, bawah, tinggi);
		GraphicsUtils.PutPixelAll(this, q2, GraphicsUtils.DrawStyle.DotDot, Godot.Colors.Orange);
	}
	
	// Fungsi utilitas untuk menggambar sumbu dan margin (tidak diubah)
	private void MyGaris() 
	{
		Primitif prim = new Primitif();
		float[] midPoint = ScreenUtils.ConvertToKartesian(0, 0, 0, 0, ScreenUtils.MarginLeft, ScreenUtils.MarginTop);
		float x = midPoint[0];
		float y = midPoint[1];
		
		List<Vector2> res = new List<Vector2>();
		res.AddRange(prim.LineBresenham(ScreenUtils.MarginLeft, y, ScreenUtils.ScreenWidth - ScreenUtils.MarginLeft, y));
		res.AddRange(prim.LineBresenham(x, ScreenUtils.MarginTop, x, ScreenUtils.ScreenHeight - ScreenUtils.MarginTop));
		GraphicsUtils.PutPixelAll(this, res, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(4), 3, 2);
	}
	
	private void MarginPixel()
	{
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
