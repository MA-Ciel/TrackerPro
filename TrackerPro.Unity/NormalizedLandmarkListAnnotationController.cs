using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;
using UnityEngine;

namespace TrackerPro.Unity;

public class NormalizedLandmarkListAnnotationController : AnnotationController<PointListAnnotation>
{
	[SerializeField]
	private bool _visualizeZ;

	private IList<NormalizedLandmark> _currentTarget;

	public void DrawNow(IList<NormalizedLandmark> target)
	{
		_currentTarget = target;
		SyncNow();
	}

	public void DrawNow(NormalizedLandmarkList target)
	{
		DrawNow((IList<NormalizedLandmark>)(target?.Landmark));
	}

	public void DrawNow(IList<NormalizedLandmarkList> landmarkLists)
	{
		DrawNow(FlattenNormalizedLandmarkLists(landmarkLists));
	}

	public void DrawLater(IList<NormalizedLandmark> target)
	{
		UpdateCurrentTarget(target, ref _currentTarget);
	}

	public void DrawLater(NormalizedLandmarkList target)
	{
		UpdateCurrentTarget((IList<NormalizedLandmark>)(target?.Landmark), ref _currentTarget);
	}

	public void DrawLater(IList<NormalizedLandmarkList> landmarkLists)
	{
		UpdateCurrentTarget(FlattenNormalizedLandmarkLists(landmarkLists), ref _currentTarget);
	}

	protected override void SyncNow()
	{
		isStale = false;
		annotation.Draw(_currentTarget, _visualizeZ);
	}

	private IList<NormalizedLandmark> FlattenNormalizedLandmarkLists(IList<NormalizedLandmarkList> landmarkLists)
	{
		return landmarkLists?.Select((NormalizedLandmarkList x) => x.Landmark).SelectMany((RepeatedField<NormalizedLandmark> x) => (IEnumerable<NormalizedLandmark>)x).ToList();
	}
}
