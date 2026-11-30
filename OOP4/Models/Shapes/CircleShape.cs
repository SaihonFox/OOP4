using Avalonia;
using Avalonia.Media;

using System;

namespace OOP4.Models.Shapes;

public class CircleShape(int x, int y, int width = 40, int height = 40, IBrush? fillColor = null, IBrush? borderColor = null) : Shape(x, y, width, height, fillColor, borderColor)
{
	public override void Draw(DrawingContext context)
	{
		context.DrawEllipse(FillColor, new Pen(BorderColor, 1.5), Bounds);
		DrawSelection(context);
	}

	public override bool HitTestBounds(Point point)
	{	
		var r = Width / 2;
		var dx = point.X - (X + r);
		var dy = point.Y - (Y + r);
		return dx * dx + dy * dy <= r * r;
	}

	public override void ResizeBy(int widthDelta, int heightDelta, Size area)
	{
		int delta = widthDelta == 0 ? heightDelta : widthDelta;
		int size = (int)Math.Clamp(Width + delta, MinWidth, Math.Max(20, area.Width - X));
		Width = Height = Math.Clamp(size, MinWidth, MaxWidth);
	}
}