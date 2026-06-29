using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public class PoseWorldLandmarkListAnnotationController : AnnotationController<PoseLandmarkListAnnotation>
{
	[SerializeField]
	private float _hipHeightMeter = 0.9f;

	[SerializeField]
	private Vector3 _scale = new Vector3(100f, 100f, 100f);

	[SerializeField]
	private bool _visualizeZ = true;

	public IList<Landmark> _currentTarget;

	protected override void Start()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		base.Start();
		((Component)this).transform.localPosition = new Vector3(0f, _hipHeightMeter * _scale.y, 0f);
	}

	public void DrawNow(IList<Landmark> target)
	{
		_currentTarget = target;
		SyncNow();
	}

	public void DrawNow(LandmarkList target)
	{
		DrawNow((IList<Landmark>)(target?.Landmark));
	}

	public void DrawLater(IList<Landmark> target)
	{
		UpdateCurrentTarget(target, ref _currentTarget);
	}

	public void DrawLater(LandmarkList target)
	{
		DrawLater((IList<Landmark>)(target?.Landmark));
	}

	protected override void SyncNow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		isStale = false;
		annotation.Draw(_currentTarget, _scale, _visualizeZ);
	}
}
