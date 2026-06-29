using UnityEngine;

namespace TrackerPro.Unity;

public class DetectionAnnotationController : AnnotationController<DetectionAnnotation>
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _threshold;

	public Detection _currentTarget;

	public void DrawNow(Detection target)
	{
		_currentTarget = target;
		SyncNow();
	}

	public void DrawLater(Detection target)
	{
		UpdateCurrentTarget(target, ref _currentTarget);
	}

	protected override void SyncNow()
	{
		isStale = false;
		annotation.Draw(_currentTarget, _threshold);
	}
}
