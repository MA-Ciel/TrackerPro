using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public sealed class MultiFaceLandmarkListAnnotation : ListAnnotation<FaceLandmarkListWithIrisAnnotation>
{
	[SerializeField]
	private Color _faceLandmarkColor = Color.green;

	[SerializeField]
	private Color _irisLandmarkColor = Color.yellow;

	[SerializeField]
	private float _faceLandmarkRadius = 10f;

	[SerializeField]
	private float _irisLandmarkRadius = 10f;

	[SerializeField]
	private Color _faceConnectionColor = Color.red;

	[SerializeField]
	private Color _irisCircleColor = Color.blue;

	[SerializeField]
	[Range(0f, 1f)]
	private float _faceConnectionWidth = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _irisCircleWidth = 1f;

	public void SetFaceLandmarkRadius(float radius)
	{
		_faceLandmarkRadius = radius;
		ApplyFaceLandmarkRadius(_faceLandmarkRadius);
	}

	public void SetIrisLandmarkRadius(float radius)
	{
		_irisLandmarkRadius = radius;
		ApplyIrisLandmarkRadius(_irisLandmarkRadius);
	}

	public void SetFaceLandmarkColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_faceLandmarkColor = color;
		ApplyFaceLandmarkColor(_faceLandmarkColor);
	}

	public void SetIrisLandmarkColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_irisLandmarkColor = color;
		ApplyIrisLandmarkColor(_irisLandmarkColor);
	}

	public void SetFaceConnectionWidth(float width)
	{
		_faceConnectionWidth = width;
		ApplyFaceConnectionWidth(_faceConnectionWidth);
	}

	public void SetFaceConnectionColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_faceConnectionColor = color;
		ApplyFaceConnectionColor(_faceConnectionColor);
	}

	public void SetIrisCircleWidth(float width)
	{
		_irisCircleWidth = width;
		ApplyIrisCircleWidth(_irisCircleWidth);
	}

	public void SetIrisCircleColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_irisCircleColor = color;
		ApplyIrisCircleColor(_irisCircleColor);
	}

	public void Draw(IList<NormalizedLandmarkList> targets, bool visualizeZ = false)
	{
		if (!ActivateFor(targets))
		{
			return;
		}
		CallActionForAll(targets, delegate(FaceLandmarkListWithIrisAnnotation annotation, NormalizedLandmarkList target)
		{
			if ((Object)(object)annotation != (Object)null)
			{
				annotation.Draw(target, visualizeZ);
			}
		});
	}

	protected override FaceLandmarkListWithIrisAnnotation InstantiateChild(bool isActive = true)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		FaceLandmarkListWithIrisAnnotation faceLandmarkListWithIrisAnnotation = base.InstantiateChild(isActive);
		faceLandmarkListWithIrisAnnotation.SetFaceLandmarkRadius(_faceLandmarkRadius);
		faceLandmarkListWithIrisAnnotation.SetIrisLandmarkRadius(_irisLandmarkRadius);
		faceLandmarkListWithIrisAnnotation.SetFaceLandmarkColor(_faceLandmarkColor);
		faceLandmarkListWithIrisAnnotation.SetIrisLandmarkColor(_irisLandmarkColor);
		faceLandmarkListWithIrisAnnotation.SetFaceConnectionWidth(_faceConnectionWidth);
		faceLandmarkListWithIrisAnnotation.SetFaceConnectionColor(_faceConnectionColor);
		faceLandmarkListWithIrisAnnotation.SetIrisCircleWidth(_irisCircleWidth);
		faceLandmarkListWithIrisAnnotation.SetIrisCircleColor(_irisCircleColor);
		return faceLandmarkListWithIrisAnnotation;
	}

	private void ApplyFaceLandmarkRadius(float radius)
	{
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetFaceLandmarkRadius(radius);
			}
		}
	}

	private void ApplyIrisLandmarkRadius(float radius)
	{
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetIrisLandmarkRadius(radius);
			}
		}
	}

	private void ApplyFaceLandmarkColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetFaceLandmarkColor(color);
			}
		}
	}

	private void ApplyIrisLandmarkColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetIrisLandmarkColor(color);
			}
		}
	}

	private void ApplyFaceConnectionWidth(float width)
	{
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetFaceConnectionWidth(width);
			}
		}
	}

	private void ApplyFaceConnectionColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetFaceConnectionColor(color);
			}
		}
	}

	private void ApplyIrisCircleWidth(float width)
	{
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetIrisCircleWidth(width);
			}
		}
	}

	private void ApplyIrisCircleColor(Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (FaceLandmarkListWithIrisAnnotation child in base.children)
		{
			if ((Object)(object)child != (Object)null)
			{
				child.SetIrisCircleColor(color);
			}
		}
	}
}
