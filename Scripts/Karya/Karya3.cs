namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya3 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();

	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		QueueRedraw();
	}

	public override void _Draw()
	{
		//MyPersegi();
		//MyPersegiTranslation();
		//MyPersegiTranslationAndScaling();
		//MyPersegiTransform();
		//
		BuildSwan(new Vector2(150, 150));
		BuildCandy(new Vector2(250, 150));
		BuildGoat(new Vector2(400, 150));
	}

	private void MarginPixel(){
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, color: ColorUtils.ColorStorage(0));
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}	
	
	private void BuildSwan(Vector2 pos)
	{
		// ==================== Kepala (trapesium kuning) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(225), new Vector2(pos.X, pos.Y));
			var trape = _bentukDasar.TrapesiumSamaKaki(new Vector2(pos.X, pos.Y), 20, 40, 20);
			var pts = _transformasi.GetTransformPoint(m, trape);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Yellow, 2, 2);	
		}

		// ==================== Kepala bawah (jajar genjang hijau) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(105), new Vector2(pos.X, pos.Y + 15));
			var jajar = _bentukDasar.JajarGenjang(new Vector2(pos.X, pos.Y + 15), 20, 20, 10);
			var pts = _transformasi.GetTransformPoint(m, jajar);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Green, 2, 2);
		}
		
		// ==================== Leher (3 persegi ungu) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-12), new Vector2(pos.X, pos.Y + 10));
			var sq = _bentukDasar.Persegi(pos.X, pos.Y + 10, 20);
			var pts = _transformasi.GetTransformPoint(m, sq);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Purple, 2, 2);
		}
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-12), new Vector2(pos.X - 5, pos.Y + 30));
			var sq = _bentukDasar.Persegi(pos.X - 5, pos.Y + 30, 20);
			var pts = _transformasi.GetTransformPoint(m, sq);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Purple, 2, 2);
		}
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-12), new Vector2(pos.X - 10, pos.Y + 50));
			var sq = _bentukDasar.Persegi(pos.X - 10, pos.Y + 50, 20);
			var pts = _transformasi.GetTransformPoint(m, sq);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Purple, 2, 2);
		}
		
		// ==================== Segitiga kecil bawah badan (oranye) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			var segi = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 15, pos.Y + 55), 20, 20);
			GraphicsUtils.PutPixelAll(this, segi, GraphicsUtils.DrawStyle.StripStrip, Colors.Orange, 2, 2);
		}

		// ==================== Badan besar (merah hexagon) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(0), new Vector2(pos.X + 55, pos.Y + 55));
			var hex = _bentukDasar.Hexagon(new Vector2(pos.X + 35, pos.Y + 55), 40);
			var pts = _transformasi.GetTransformPoint(m, hex);
			GraphicsUtils.PutPixelAll(this, hex, GraphicsUtils.DrawStyle.StripStrip, Colors.Red, 2, 2);
		}	
		
		// ==================== Segitiga kecil atas badan (oranye) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(180), new Vector2(pos.X + 55, pos.Y + 55));
			var segi = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 55, pos.Y + 55), 20, 20);
			var pts = _transformasi.GetTransformPoint(m, segi);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Orange, 2, 2);
		}

		// ==================== Ekor bawah (kuning trapesium) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			var trape = _bentukDasar.TrapesiumSamaKaki(new Vector2(pos.X + 45, pos.Y + 55), 20, 40, 20);	
			GraphicsUtils.PutPixelAll(this, trape, GraphicsUtils.DrawStyle.StripStrip, Colors.Yellow, 2, 2);
		}
		
		// ==================== Sayap (biru jajar genjang) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(20), new Vector2(pos.X + 55, pos.Y + 45));
			var jajar = _bentukDasar.JajarGenjang(new Vector2(pos.X + 55, pos.Y + 45), 20, 10, 10);
			var pts = _transformasi.GetTransformPoint(m, jajar);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Cyan, 2, 2);
		}
	}

	private void BuildCandy(Vector2 pos)
	{
		// ==================== Segitiga kiri (merah) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-140), new Vector2(pos.X + 15, pos.Y - 45));
			var segi = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 15, pos.Y - 45), 30, 30);
			var pts = _transformasi.GetTransformPoint(m, segi);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Red, 2, 2);
		}

		// ==================== Segitiga kanan (merah) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(40), new Vector2(pos.X + 50, pos.Y + 22));
			var segi = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 50, pos.Y + 22), 30, 30);
			var pts = _transformasi.GetTransformPoint(m, segi);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Red, 2, 2);
		}

		// ==================== Jajar genjang kiri (hijau) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			var jajar = _bentukDasar.JajarGenjang(new Vector2(pos.X + 5, pos.Y - 45), 25, 25, 10);
			GraphicsUtils.PutPixelAll(this, jajar, GraphicsUtils.DrawStyle.StripStrip, Colors.Green, 2, 2);
		}

		// ==================== Hexagon (badan utama merah) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			var hex = _bentukDasar.Hexagon(new Vector2(pos.X + 40, pos.Y), 40);
			var pts = _transformasi.GetTransformPoint(m, hex);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.OrangeRed, 2, 2);
		}

		// ==================== Segitiga kecil bawah transisi (oranye) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-58), new Vector2(pos.X + 25, pos.Y - 18));
			var segi = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 25, pos.Y - 18), 20, 15);
			var pts = _transformasi.GetTransformPoint(m, segi);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Orange, 2, 2);
		}
		// ==================== Segitiga kecil atas transisi (orange) ====================
		{
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(125), new Vector2(pos.X + 32, pos.Y - 23));
			var segi = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 32, pos.Y - 23), 25, 18);
			var pts = _transformasi.GetTransformPoint(m, segi);
			GraphicsUtils.PutPixelAll(this, pts, GraphicsUtils.DrawStyle.StripStrip, Colors.Orange, 2, 2);
		}
	}
	
	private void BuildGoat(Vector2 pos) {
		{
			var shape = _bentukDasar.SegitigaSamaKaki(pos, 20, 20);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(90), pos);
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Red, 2, 2);
		}
		{
			var shape = _bentukDasar.JajarGenjang(new Vector2(pos.X + 15, pos.Y + 15), 20, 20, 10);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(25), new Vector2(pos.X + 15, pos.Y + 15));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Green, 2, 2);
		}
		{
			var shape = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 22, pos.Y + 37), 20, 20);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(90), new Vector2(pos.X + 22, pos.Y + 37));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Red, 2, 2);
		}
		{
			var shape = _bentukDasar.Persegi(pos.X + 45, pos.Y + 2, 23);
			Matrix4x4 m = TransformasiFast.Identity();
			GraphicsUtils.PutPixelAll(this, shape, GraphicsUtils.DrawStyle.DotStripDot, Colors.Purple, 2, 2);
		}
		{
			var shape = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 90, pos.Y + 15), 25, 20);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-90), new Vector2(pos.X + 90, pos.Y + 15));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Red, 2, 2);
		}
		{
			var shape = _bentukDasar.JajarGenjang(new Vector2(pos.X + 85, pos.Y + 10), 20, 20, 10);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(-30), new Vector2(pos.X + 85, pos.Y + 10));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Green, 2, 2);
		}
		{
			Matrix4x4 m = TransformasiFast.Identity();
			var shape = _bentukDasar.TrapesiumSamaKaki(new Vector2(pos.X + 95, pos.Y + 25), 20, 40, 16);	
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(90), new Vector2(pos.X + 95, pos.Y + 25));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.StripStrip, Colors.Yellow, 2, 2);
		}
		{
			var shape = _bentukDasar.Persegi(pos.X + 115, pos.Y - 15, 20);
			Matrix4x4 m = TransformasiFast.Identity();
			GraphicsUtils.PutPixelAll(this, shape, GraphicsUtils.DrawStyle.DotStripDot, Colors.Purple, 2, 2);
		}
		{
			var shape = _bentukDasar.JajarGenjang(new Vector2(pos.X + 115, pos.Y - 25), 20, 10, -10);
			GraphicsUtils.PutPixelAll(this, shape, GraphicsUtils.DrawStyle.DotStripDot, Colors.Blue, 2, 2);
		}
		{
			var shape = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 95, pos.Y + 37), 20, 18);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(90), new Vector2(pos.X + 95, pos.Y + 37));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Red, 2, 2);
		}
		{
			var shape = _bentukDasar.SegitigaSamaKaki(new Vector2(pos.X + 125, pos.Y + 25), 20, 20);
			Matrix4x4 m = TransformasiFast.Identity();
			_transformasi.RotationClockwise(ref m, Mathf.DegToRad(180), new Vector2(pos.X + 125, pos.Y + 25));
			var shape1 = _transformasi.GetTransformPoint(m, shape);
			GraphicsUtils.PutPixelAll(this, shape1, GraphicsUtils.DrawStyle.DotStripDot, Colors.Red, 2, 2);
		}
	}

	private void MyPersegiTranslationAndScaling()
	{
		// 1. Define the original square's points
		float x = 100; 
		float y = 100;
		float ukuran = 50;
		List<Vector2> persegiPoints = new List<Vector2>()
		{
			new Vector2(x, y),
			new Vector2(x + ukuran, y),
			new Vector2(x + ukuran, y + ukuran),
			new Vector2(x, y + ukuran)
		};
		PrintUtils.PrintVector2List(persegiPoints, "Sebelum Translasi dan Scaling");

		// 2. Create the transformation matrix for translation
		Matrix4x4 translationMatrix = TransformasiFast.Identity();
		_transformasi.Translation(ref translationMatrix, 200, 100); // Translate by (200, 100)

		// 3. Apply translation using GetTransformPoint
		List<Vector2> translatedPoints = _transformasi.GetTransformPoint(translationMatrix, persegiPoints);

		// 4. Create the transformation matrix for scaling
		Matrix4x4 scalingMatrix = TransformasiFast.Identity();
		_transformasi.Scaling(ref scalingMatrix, 2, 2, translatedPoints[0]); // Scale by 2 in x and 1.5 in y, using the translated point as the center

		// 5. Apply scaling using GetTransformPoint on the translated points
		List<Vector2> scaledPoints = _transformasi.GetTransformPoint(scalingMatrix, translatedPoints);
		PrintUtils.PrintVector2List(scaledPoints, "Setelah Translasi dan Scaling");

		// 6. Use the scaled point to create a new square using _bentukDasar.Persegi
		float newUkuranX = scaledPoints[1].X - scaledPoints[0].X; // Calculate new ukuran in x
		float newUkuranY = scaledPoints[3].Y - scaledPoints[0].Y; // Calculate new ukuran in y
		var persegiTranslatedAndScaled = _bentukDasar.PersegiPanjang(scaledPoints[0].X, scaledPoints[0].Y, newUkuranX, newUkuranY); // Use PersegiPanjang to accommodate different x and y scales
		GraphicsUtils.PutPixelAll(this, persegiTranslatedAndScaled, color: ColorUtils.ColorStorage(1)); 
	}

	private void MyPersegiTransform()
	{
		// 1. Define the original square's points
		float x = 100; 
		float y = 100;
		float ukuran = 50;
		List<Vector2> persegiPoints = new List<Vector2>()
		{
			new Vector2(x, y),
			new Vector2(x + ukuran, y),
			new Vector2(x + ukuran, y + ukuran),
			new Vector2(x, y + ukuran)
		};
		PrintUtils.PrintVector2List(persegiPoints, "Sebelum Transformasi");

		// 2. Create the transformation matrices
		Matrix4x4 translationMatrix = TransformasiFast.Identity();
		_transformasi.Translation(ref translationMatrix, 400, 0); // Translate by (400, 0)

		Matrix4x4 scalingMatrix = TransformasiFast.Identity();
		_transformasi.Scaling(ref scalingMatrix, 2, 2f, persegiPoints[0]); // Scale by 2 in x and 1.5 in y, using the original starting point

		Matrix4x4 rotationMatrix = TransformasiFast.Identity();
		_transformasi.RotationClockwise(ref rotationMatrix, Mathf.DegToRad(45), persegiPoints[0]); // Rotate 90 degrees clockwise, using the original starting point


		// 3. Apply the transformations in the correct order (rotate, then scale, then translate)
		List<Vector2> rotatedPoints = _transformasi.GetTransformPoint(rotationMatrix, persegiPoints);
		List<Vector2> scaledPoints = _transformasi.GetTransformPoint(scalingMatrix, rotatedPoints);
		List<Vector2> transformedPoints = _transformasi.GetTransformPoint(translationMatrix, scaledPoints);
		PrintUtils.PrintVector2List(transformedPoints, "Setelah Transformasi");
		
		// 4. Use the transformed points to create a new polygon using _bentukDasar.Polygon
		Godot.Color color1 = new Godot.Color("#00008B");
		var polygonPoints = _bentukDasar.Polygon(transformedPoints);
		GraphicsUtils.PutPixelAll(this, polygonPoints, color: ColorUtils.ColorStorage(0)); 
	}
}	
