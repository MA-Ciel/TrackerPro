using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class DetectionListAnnotation : ListAnnotation<DetectionAnnotation>
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _lineWidth = 1f;

	[SerializeField]
	private float _keypointRadius = 15f;

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(lineWidth);
	}

	public void SetKeypointRadius(float keypointRadius)
	{
		_keypointRadius = keypointRadius;
		ApplyKeypointRadius(keypointRadius);
	}

	public void Draw(IList<Detection> targets, float threshold = 0f)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(DetectionAnnotation annotation, Detection target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, threshold);
			}
		});
	}

	public void Draw(DetectionList target, float threshold = 0f)
	{
		Draw((IList<Detection>)(target?.Detection), threshold);
	}

	protected override DetectionAnnotation InstantiateChild(bool isActive = true)
	{
		DetectionAnnotation detectionAnnotation = base.InstantiateChild(isActive);
		detectionAnnotation.SetLineWidth(_lineWidth);
		detectionAnnotation.SetKeypointRadius(_keypointRadius);
		return detectionAnnotation;
	}

	private void ApplyLineWidth(float lineWidth)
	{
		foreach (DetectionAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetLineWidth(lineWidth);
			}
		}
	}

	private void ApplyKeypointRadius(float keypointRadius)
	{
		foreach (DetectionAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetKeypointRadius(keypointRadius);
			}
		}
	}
}
