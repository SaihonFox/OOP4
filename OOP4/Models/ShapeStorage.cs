using Avalonia;
using Avalonia.Styling;

using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP4.Models;

public class ShapeStorage
{
	private readonly List<Shape> _items = [];
	public IReadOnlyList<Shape> Items => _items;

	public int Count => _items.Count;

	public IReadOnlyList<Shape> SelectedItems => [.._items.Where(s => s.IsSelected)];
	public int SelectedCount => _items.Count(s => s.IsSelected);

	public void Add(Shape shape)
	{
		_items.Add(shape);
		ListChanged?.Invoke();
	}

	public void Remove(Shape shape)
	{
		_items.Remove(shape);
		ListChanged?.Invoke();
	}

	public void Clear()
	{
		_items.Clear();
		ListChanged?.Invoke();
	}
	public void UnselectAll() => _items.ForEach(s => s.IsSelected = false);
	public void RemoveSelected()
	{
		_items.RemoveAll(s => s.IsSelected);
		ListChanged?.Invoke();
	}

	public void MoveSelected(int dx, int dy, Size area)
	{
		var selected = SelectedItems.ToArray();
		if (selected.Length == 0)
			return;

		var left = selected.Min(shape => shape.Bounds.Left);
		var top = selected.Min(shape => shape.Bounds.Top);
		var right = selected.Max(shape => shape.Bounds.Right);
		var bottom = selected.Max(shape => shape.Bounds.Bottom);

		dx = (int)Math.Clamp(dx, area.Width - left, Math.Max(-left, area.Width - right));
		dy = (int)Math.Clamp(dy, -top, Math.Max(-top, area.Height - bottom));

		foreach (var shape in selected)
			shape.Move(dx, dy, area);
	}
	public void ResizeSelected(int dWidth, int dHeight, Size area)
	{
		foreach (var shape in SelectedItems)
			shape.ResizeBy(dWidth, dHeight, area);
	}

	public event Action? ListChanged;

	public Shape? HitTest(Point point) => _items.AsEnumerable().Reverse().FirstOrDefault(x => x.HitTest(point));
}