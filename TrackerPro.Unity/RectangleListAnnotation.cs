using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public class RectangleListAnnotation : ListAnnotation<RectangleAnnotation>
{
	[SerializeField]
	private Color _color = Color.red;

	[SerializeField]
	[Range(0f, 1f)]
	private float _lineWidth = 1f;

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(_color);
	}

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(_lineWidth);
	}

	public void Draw(IList<Rect> targets, Vector2Int imageSize)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(RectangleAnnotation annotation, Rect target)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, imageSize);
			}
		});
	}

	public void Draw(IList<NormalizedRect> targets)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(RectangleAnnotation annotation, NormalizedRect target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target);
			}
		});
	}

	protected override RectangleAnnotation InstantiateChild(bool isActive = true)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		RectangleAnnotation rectangleAnnotation = base.InstantiateChild(isActive);
		rectangleAnnotation.SetLineWidth(_lineWidth);
		rectangleAnnotation.SetColor(_color);
		return rectangleAnnotation;
	}

	private void ApplyColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (RectangleAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetColor(color);
			}
		}
	}

	private void ApplyLineWidth(float lineWidth)
	{
		foreach (RectangleAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetLineWidth(lineWidth);
			}
		}
	}
}
