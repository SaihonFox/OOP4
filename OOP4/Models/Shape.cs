using Avalonia;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;

namespace OOP4.Models;

public abstract partial class Shape(int x, int y, int width = 40, int height = 40, IBrush? fillColor = null, IBrush? borderColor = null)
{
	public const int MinWidth = 20;
	public const int MaxWidth = 2000;
	public const int MinHeight = 20;
	public const int MaxHeight = 2000;

	public int X { get; set; } = x;
	public int Y { get; set; } = y;

	public int Height { get; set; } = height;
	public int Width { get; set; } = width;

	public bool IsSelected { get; set; } = false;

	public IBrush FillColor { get; set; } = fillColor ?? Brushes.MediumAquamarine;
	public IBrush BorderColor { get; set; } = borderColor ?? Brushes.Blue;

	public virtual Rect Bounds => new Rect(X, Y, Math.Clamp(Width, MinWidth, MaxWidth), Math.Clamp(Height, MinHeight, MaxHeight));

	public abstract void Draw(DrawingContext context);

	protected void DrawSelection(DrawingContext context)
	{
		if (!IsSelected)
			return;
		
		var pen = new Pen(BorderColor, 1.5, DashStyle.Dash);
		context.DrawRectangle(null, pen, Bounds.Inflate(3));
	}

	public bool HitTest(Point point)
	{
		return new Rect(X - 5, Y - 5, Width + 10, Height + 10).Contains(point) && HitTestBounds(point);
	}

	public abstract bool HitTestBounds(Point point);

	public void Move(int dx, int dy, Size area)
	{
		X = (int)Math.Clamp(X + dx, 0, Math.Max(0, area.Width - Width));
		Y = (int)Math.Clamp(Y + dy, 0, Math.Max(0, area.Height - Height));
	}

	public void Resize(int factor, Size area)
	{
		ResizeBy(Width * (factor - 1), Height * (factor - 1), area);
	}

	public virtual void ResizeBy(int widthDelta, int heightDelta, Size area)
	{
		int width = (int)Math.Clamp(Width + widthDelta, 12, Math.Max(12, area.Width - X));
		int height = (int)Math.Clamp(Height + heightDelta, 12, Math.Max(12, area.Height - Y));

		Width = Math.Clamp(width, MinWidth, MaxWidth);
		Height = Math.Clamp(height, MinHeight, MaxHeight);

		NormalizeGeometry();
	}

	protected virtual void NormalizeGeometry() { }
}