using Avalonia;
using Avalonia.Media;

using System;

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

	public bool IsSelected { get; set; }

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
		return HitTestBounds(point);
	}

	public abstract bool HitTestBounds(Point point);

	public void Move(int dx, int dy, Size area)
	{
		X = (int)Math.Clamp(X + dx, 0, Math.Max(0, area.Width - Width));
		Y = (int)Math.Clamp(Y + dy, 0, Math.Max(0, area.Height - Height));
	}

	public virtual void ResizeBy(int widthDelta, int heightDelta, Size area)
	{
		int width = (int)Math.Clamp(Width + widthDelta, MinWidth, Math.Max(MaxWidth, area.Width - X));
		int height = (int)Math.Clamp(Height + heightDelta, MinHeight, Math.Max(MaxHeight, area.Height - Y));

		Width = Math.Clamp(width, MinWidth, MaxWidth);
		Height = Math.Clamp(height, MinHeight, MaxHeight);
	}
}