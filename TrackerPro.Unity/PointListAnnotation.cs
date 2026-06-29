using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public class PointListAnnotation : ListAnnotation<PointAnnotation>
{
	[SerializeField]
	private Color _color = Color.green;

	[SerializeField]
	private float _radius = 15f;

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(_color);
	}

	public void SetRadius(float radius)
	{
		_radius = radius;
		ApplyRadius(_radius);
	}

	public void Draw(IList<Vector3> targets)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(PointAnnotation annotation, Vector3 target)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target);
			}
		});
	}

	public void Draw(IList<Landmark> targets, Vector3 scale, bool visualizeZ = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(PointAnnotation annotation, Landmark target)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, scale, visualizeZ);
			}
		});
	}

	public void Draw(LandmarkList targets, Vector3 scale, bool visualizeZ = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Draw((IList<Landmark>)targets.Landmark, scale, visualizeZ);
	}

	public void Draw(IList<NormalizedLandmark> targets, bool visualizeZ = true)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(PointAnnotation annotation, NormalizedLandmark target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, visualizeZ);
			}
		});
	}

	public void Draw(NormalizedLandmarkList targets, bool visualizeZ = true)
	{
		Draw((IList<NormalizedLandmark>)targets.Landmark, visualizeZ);
	}

	public void Draw(IList<LocationData.Types.RelativeKeypoint> targets, float threshold = 0f)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(PointAnnotation annotation, LocationData.Types.RelativeKeypoint target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, threshold);
			}
		});
	}

	protected override PointAnnotation InstantiateChild(bool isActive = true)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		PointAnnotation pointAnnotation = base.InstantiateChild(isActive);
		pointAnnotation.SetColor(_color);
		pointAnnotation.SetRadius(_radius);
		return pointAnnotation;
	}

	private void ApplyColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (PointAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetColor(color);
			}
		}
	}

	private void ApplyRadius(float radius)
	{
		foreach (PointAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetRadius(radius);
			}
		}
	}
}
