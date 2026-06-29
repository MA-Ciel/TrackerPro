using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public class DetectionListAnnotationController : AnnotationController<DetectionListAnnotation>
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _threshold;

	[HideInInspector]
	public IList<Detection> _currentTarget;

	public void DrawNow(IList<Detection> target)
	{
		_currentTarget = target;
		SyncNow();
	}

	public void DrawNow(DetectionList target)
	{
		DrawNow((IList<Detection>)(target?.Detection));
	}

	public void DrawLater(IList<Detection> target)
	{
		UpdateCurrentTarget(target, ref _currentTarget);
	}

	public void DrawLater(DetectionList target)
	{
		DrawLater((IList<Detection>)(target?.Detection));
	}

	protected override void SyncNow()
	{
		isStale = false;
		annotation.Draw(_currentTarget, _threshold);
	}
}
