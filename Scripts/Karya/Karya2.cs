namespace Godot;

using Godot;
using System;
using System.Collections.Generic;
using System.Numerics; // Import System.Numerics for Matrix4x4

public partial class Karya2 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private TransformasiFast _transformasi = new TransformasiFast();
	
	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport());
		QueueRedraw();
	}

	public override void _Draw()
	{	
		MyBungaTemplate(100, 100, 4);
		MyBungaTemplate(250, 100, 4);
		MyBungaTemplate(400, 100, 4);
		MyBungaTemplate(540, 100, 4);
		
		MyBungaTemplate(100, 250, 8);
		MyBungaTemplate(250, 250, 8);
		MyBungaTemplate(400, 250, 8);
		MyBungaTemplate(540, 250, 8);
	}
	
	public void MyBungaTemplate(float xp, float yp, int jumlahKelopak) 
	{
		for (int i = 0; i < jumlahKelopak; i++) 
		{
			Matrix4x4 identitas = TransformasiFast.Identity();
			var elips = _bentukDasar.Elips(new Vector2(xp, yp + 30), 10, 20);

			_transformasi.RotationClockwise(ref identitas, Mathf.DegToRad((360f / jumlahKelopak) * i), new Vector2(xp, yp));
			List<Vector2> rotationPoints = _transformasi.GetTransformPoint(identitas, elips);
			GraphicsUtils.PutPixelAll(this, rotationPoints, GraphicsUtils.DrawStyle.StripStrip, Godot.Colors.Green, 3, 2);
		}

		var lingkaran = _bentukDasar.Lingkaran(new Vector2(xp, yp), 10);
		GraphicsUtils.PutPixelAll(this, lingkaran, GraphicsUtils.DrawStyle.StripStrip, Godot.Colors.Yellow, 3, 2);
	}
}	
