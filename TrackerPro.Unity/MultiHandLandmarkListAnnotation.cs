using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class MultiHandLandmarkListAnnotation : ListAnnotation<HandLandmarkListAnnotation>
{
	[SerializeField]
	private Color _leftLandmarkColor = Color.green;

	[SerializeField]
	private Color _rightLandmarkColor = Color.green;

	[SerializeField]
	private float _landmarkRadius = 15f;

	[SerializeField]
	private Color _connectionColor = Color.white;

	[SerializeField]
	[Range(0f, 1f)]
	private float _connectionWidth = 1f;

	public void SetLeftLandmarkColor(Color leftLandmarkColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_leftLandmarkColor = leftLandmarkColor;
		ApplyLeftLandmarkColor(_leftLandmarkColor);
	}

	public void SetRightLandmarkColor(Color rightLandmarkColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_rightLandmarkColor = rightLandmarkColor;
		ApplyRightLandmarkColor(_rightLandmarkColor);
	}

	public void SetLandmarkRadius(float landmarkRadius)
	{
		_landmarkRadius = landmarkRadius;
		ApplyLandmarkRadius(_landmarkRadius);
	}

	public void SetConnectionColor(Color connectionColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_connectionColor = connectionColor;
		ApplyConnectionColor(_connectionColor);
	}

	public void SetConnectionWidth(float connectionWidth)
	{
		_connectionWidth = connectionWidth;
		ApplyConnectionWidth(_connectionWidth);
	}

	public void SetHandedness(IList<ClassificationList> handedness)
	{
		int num = handedness?.Count ?? 0;
		for (int i = 0; i < Mathf.Min(num, base.children.Count); i++)
		{
			base.children[i].SetHandedness(handedness[i]);
		}
		for (int j = num; j < base.children.Count; j++)
		{
			base.children[j].SetHandedness((IList<Classification>)null);
		}
	}

	public void Draw(IList<NormalizedLandmarkList> targets, bool visualizeZ = false)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(HandLandmarkListAnnotation annotation, NormalizedLandmarkList target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, visualizeZ);
			}
		});
	}

	protected override HandLandmarkListAnnotation InstantiateChild(bool isActive = true)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		HandLandmarkListAnnotation handLandmarkListAnnotation = base.InstantiateChild(isActive);
		handLandmarkListAnnotation.SetLeftLandmarkColor(_leftLandmarkColor);
		handLandmarkListAnnotation.SetRightLandmarkColor(_rightLandmarkColor);
		handLandmarkListAnnotation.SetLandmarkRadius(_landmarkRadius);
		handLandmarkListAnnotation.SetConnectionColor(_connectionColor);
		handLandmarkListAnnotation.SetConnectionWidth(_connectionWidth);
		return handLandmarkListAnnotation;
	}

	private void ApplyLeftLandmarkColor(Color leftLandmarkColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (HandLandmarkListAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetLeftLandmarkColor(leftLandmarkColor);
			}
		}
	}

	private void ApplyRightLandmarkColor(Color rightLandmarkColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (HandLandmarkListAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetRightLandmarkColor(rightLandmarkColor);
			}
		}
	}

	private void ApplyLandmarkRadius(float landmarkRadius)
	{
		foreach (HandLandmarkListAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetLandmarkRadius(landmarkRadius);
			}
		}
	}

	private void ApplyConnectionColor(Color connectionColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (HandLandmarkListAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetConnectionColor(connectionColor);
			}
		}
	}

	private void ApplyConnectionWidth(float connectionWidth)
	{
		foreach (HandLandmarkListAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetConnectionWidth(connectionWidth);
			}
		}
	}
}
