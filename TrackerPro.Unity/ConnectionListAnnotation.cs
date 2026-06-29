using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class ConnectionListAnnotation : ListAnnotation<ConnectionAnnotation>
{
	[SerializeField]
	private Color _color = Color.red;

	[SerializeField]
	[Range(0f, 1f)]
	private float _lineWidth = 1f;

	public void Fill(IList<(int, int)> connections, PointListAnnotation points)
	{
		PointListAnnotation points2 = points;
		Draw(connections.Select(((int, int) pair) => new Connection(points2[pair.Item1], points2[pair.Item2])).ToList());
	}

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(color);
	}

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(lineWidth);
	}

	public void Draw(IList<Connection> targets)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(ConnectionAnnotation annotation, Connection target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target);
			}
		});
	}

	public void Redraw()
	{
		foreach (ConnectionAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.Redraw();
			}
		}
	}

	protected override ConnectionAnnotation InstantiateChild(bool isActive = true)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ConnectionAnnotation connectionAnnotation = base.InstantiateChild(isActive);
		connectionAnnotation.SetColor(_color);
		connectionAnnotation.SetLineWidth(_lineWidth);
		return connectionAnnotation;
	}

	private void ApplyColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (ConnectionAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetColor(color);
			}
		}
	}

	private void ApplyLineWidth(float lineWidth)
	{
		foreach (ConnectionAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetLineWidth(lineWidth);
			}
		}
	}
}
