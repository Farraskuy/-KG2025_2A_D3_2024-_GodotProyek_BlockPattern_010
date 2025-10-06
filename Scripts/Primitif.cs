namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class Primitif: RefCounted
{
	public List<Vector2> LineDDA(float xa, float ya, float xb, float yb)
	{
		float dx = xb - xa;
		float dy = yb - ya;
		float steps;
		float xIncrement;
		float yIncrement;
		float x = xa;
		float y = ya;

		List<Vector2> res = new List<Vector2>();

		if (Mathf.Abs(dx) > Mathf.Abs(dy))
		{
			steps = Mathf.Abs(dx);
		}
		else
		{
			steps = Mathf.Abs(dy);
		}

		xIncrement = dx / steps;
		yIncrement = dy / steps;

		res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y)));

		for (int k = 0; k < steps; k++)
		{
			x += xIncrement;
			y += yIncrement;
			res.Add(new Vector2(Mathf.Round(x), Mathf.Round(y))); 
		}

		return res;
	}

	public List<Vector2> LineBresenham(float xa, float ya, float xb, float yb)
	{
		List<Vector2> res = new List<Vector2>();
		int x1 = (int)xa;
		int y1 = (int)ya;
		int x2 = (int)xb;
		int y2 = (int)yb;

		int dx = Math.Abs(x2 - x1);
		int dy = Math.Abs(y2 - y1);
		int sx = (x1 < x2) ? 1 : -1;
		int sy = (y1 < y2) ? 1 : -1;
		int err = dx - dy;

		while (true)
		{
			res.Add(new Vector2(x1, y1));
			if (x1 == x2 && y1 == y2) break;
			int e2 = 2 * err;
			if (e2 > -dy) { err -= dy; x1 += sx; }
			if (e2 < dx) { err += dx; y1 += sy; }
		}
		return res;
	}

	public List<Vector2> Margin()
	{
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginTop, ScreenUtils.MarginRight, ScreenUtils.MarginTop));
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginBottom, ScreenUtils.MarginRight, ScreenUtils.MarginBottom));
		res.AddRange(LineBresenham(ScreenUtils.MarginLeft, ScreenUtils.MarginTop, ScreenUtils.MarginLeft, ScreenUtils.MarginBottom));
		res.AddRange(LineBresenham(ScreenUtils.MarginRight, ScreenUtils.MarginTop, ScreenUtils.MarginRight, ScreenUtils.MarginBottom));
		return res;
	}
	
	public List<Vector2> Hexagon(Vector2 center, float width, float height)
	{
		List<Vector2> res = new List<Vector2>();

		float halfW = width / 2f;
		float halfH = height / 2f;

		// Hitung titik-titik hexagon
		Vector2 p1 = new Vector2(center.X - halfW / 2f, center.Y - halfH); // kiri atas
		Vector2 p2 = new Vector2(center.X + halfW / 2f, center.Y - halfH); // kanan atas
		Vector2 p3 = new Vector2(center.X + halfW, center.Y);              // kanan
		Vector2 p4 = new Vector2(center.X + halfW / 2f, center.Y + halfH); // kanan bawah
		Vector2 p5 = new Vector2(center.X - halfW / 2f, center.Y + halfH); // kiri bawah
		Vector2 p6 = new Vector2(center.X - halfW, center.Y);              // kiri

		// Gambar garis antar titik
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y));
		res.AddRange(LineBresenham(p3.X, p3.Y, p4.X, p4.Y));
		res.AddRange(LineBresenham(p4.X, p4.Y, p5.X, p5.Y));
		res.AddRange(LineBresenham(p5.X, p5.Y, p6.X, p6.Y));
		res.AddRange(LineBresenham(p6.X, p6.Y, p1.X, p1.Y));

		return res;
	}
	
	public List<Vector2> SegitigaSamaKaki(Vector2 titikPuncak, int alas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();

		float x = titikPuncak.X;
		float y = titikPuncak.Y;

		// Titik puncak segitiga
		Vector2 p1 = new Vector2(x, y);

		// Titik kiri alas
		Vector2 p2 = new Vector2(x - alas / 2f, y + tinggi);

		// Titik kanan alas
		Vector2 p3 = new Vector2(x + alas / 2f, y + tinggi);

		// Gambar sisi segitiga
		res.AddRange(LineBresenham(p1.X, p1.Y, p2.X, p2.Y));
		res.AddRange(LineBresenham(p2.X, p2.Y, p3.X, p3.Y));
		res.AddRange(LineBresenham(p3.X, p3.Y, p1.X, p1.Y));

		return res;
	}






	public List<Vector2> Persegi(float x, float y, float ukuran)
	{
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(x, y, x + ukuran, y));
		res.AddRange(LineBresenham(x + ukuran, y + 1, x + ukuran, y + ukuran)); // Start from y + 1
		res.AddRange(LineBresenham(x + ukuran - 1, y + ukuran, x, y + ukuran)); // Start from x + ukuran - 1
		res.AddRange(LineBresenham(x, y + ukuran - 1, x, y + 1)); // Start from y + ukuran - 1 and end at y + 1
		return res;
	}

	public List<Vector2> PersegiPanjang(float x, float y, float lebar, float tinggi)
	{
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(x, y, x + lebar, y));
		res.AddRange(LineBresenham(x + lebar, y + 1, x + lebar, y + tinggi)); 
		res.AddRange(LineBresenham(x + lebar - 1, y + tinggi, x, y + tinggi)); 
		res.AddRange(LineBresenham(x, y + tinggi - 1, x, y + 1)); 
		return res;
	}

	public List<Vector2> SegitigaSiku(Vector2 titikAwal, int alas, int tinggi)
	{
		List<Vector2> res = new List<Vector2>();
		
		float x = titikAwal.X;
		float y = titikAwal.Y;
		
		res.AddRange(LineBresenham(x, y, x, y + tinggi));
		res.AddRange(LineBresenham(x, y, x + alas, y + tinggi));
		res.AddRange(LineBresenham(x + alas, y + tinggi, x, y + tinggi)); 
		return res;
	}

	public List<Vector2> TrapesiumSiku(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	{
		float x = titikAwal.X;
		float y = titikAwal.Y;
		
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(x, y, x, y + tinggi));
		res.AddRange(LineBresenham(x, y, x + panjangAtas, y));
		res.AddRange(LineBresenham(x, y + tinggi, x + panjangBawah, y + tinggi));
		res.AddRange(LineBresenham(x + panjangBawah, y + tinggi, x + panjangAtas, y));
		return res;
	}

	public List<Vector2> TrapesiumSamaKaki(Vector2 titikAwal, int panjangAtas, int panjangBawah, int tinggi)
	{
		float x = titikAwal.X;
		float y = titikAwal.Y;
		
		float selisih = (panjangBawah - panjangAtas) / 2;
		
		List<Vector2> res = new List<Vector2>();
		res.AddRange(LineBresenham(x + selisih, y, x + panjangAtas + selisih, y));
		res.AddRange(LineBresenham(x, y + tinggi, x + panjangBawah, y + tinggi));
		res.AddRange(LineBresenham(x + selisih, y, x, y + tinggi));
		res.AddRange(LineBresenham(x + selisih + panjangAtas, y, x + panjangBawah, y + tinggi));
		return res;
	}

	public List<Vector2> JajarGenjang(Vector2 titikAwal, int alas, int tinggi, int jarakBeda)
	{
		float x = titikAwal.X;
		float y = titikAwal.Y;
		
		List<Vector2> res = new List<Vector2>();
		
		res.AddRange(LineBresenham(x + jarakBeda, y, x + alas + jarakBeda, y));
		res.AddRange(LineBresenham(x, y + tinggi, x + alas, y + tinggi));
		res.AddRange(LineBresenham(x + jarakBeda, y, x, y + tinggi));
		res.AddRange(LineBresenham(x + jarakBeda + alas, y, x + alas, y + tinggi));
		
		return res;
	}

 	public List<Vector2> CircleMidPoint(int xCenter, int yCenter, int radius)
	{
		List<Vector2> points = new List<Vector2>();

		int x = 0;
		int y = radius;
		int p = 1 - radius;

		CirclePlotPoints(xCenter, yCenter, x, y, points);

		while (x < y)
		{
			x++;
			if (p < 0)
			{
				p += 2 * x + 1;
			}
			else
			{
				y--;
				p += 2 * (x - y) + 1;
			}

			CirclePlotPoints(xCenter, yCenter, x, y, points);
		}

		return points;
	}

	private void CirclePlotPoints(int xCenter, int yCenter, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(xCenter + x, yCenter + y));
		points.Add(new Vector2(xCenter - x, yCenter + y));
		points.Add(new Vector2(xCenter + x, yCenter - y));
		points.Add(new Vector2(xCenter - x, yCenter - y));
		points.Add(new Vector2(xCenter + y, yCenter + x));
		points.Add(new Vector2(xCenter - y, yCenter + x));
		points.Add(new Vector2(xCenter + y, yCenter - x));
		points.Add(new Vector2(xCenter - y, yCenter - x));
	}
	
  	public List<Vector2> EllipseMidpoint(int xCenter, int yCenter, int rx, int ry)
	{
		List<Vector2> points = new List<Vector2>();

		long rx2 = (long)rx * rx;
		long ry2 = (long)ry * ry;
		long twoRx2 = 2 * rx2;
		long twoRy2 = 2 * ry2;

		long p;
		int x = 0;
		int y = ry;
		long px = 0;
		long py = twoRx2 * y;

		EllipsePlotPoints(xCenter, yCenter, x, y, points);

		p = (long)Math.Round(ry2 - (rx2 * ry) + (0.25 * rx2));
		while (px < py)
		{
			x++;
			px += twoRy2;
			if (p < 0)
			{
				p += ry2 + px;
			}
			else
			{
				y--;
				py -= twoRx2;
				p += ry2 + px - py;
			}
			EllipsePlotPoints(xCenter, yCenter, x, y, points);
		}

		p = (long)Math.Round(ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2);
		while (y > 0)
		{
			y--;
			py -= twoRx2;
			if (p > 0)
			{
				p += rx2 - py;
			}
			else
			{
				x++;
				px += twoRy2;
				p += rx2 - py + px;
			}
			EllipsePlotPoints(xCenter, yCenter, x, y, points);
		}

		return points;
	}

	private void EllipsePlotPoints(int xCenter, int yCenter, int x, int y, List<Vector2> points)
	{
		points.Add(new Vector2(xCenter + x, yCenter + y));
		points.Add(new Vector2(xCenter - x, yCenter + y));
		points.Add(new Vector2(xCenter + x, yCenter - y));
		points.Add(new Vector2(xCenter - x, yCenter - y));
	}
}
