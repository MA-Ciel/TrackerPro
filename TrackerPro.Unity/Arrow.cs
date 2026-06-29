using System;
using UnityEngine;

namespace TrackerPro.Unity;

public class Arrow : MonoBehaviour
{
	[SerializeField]
	private Color _color = Color.white;

	[SerializeField]
	private Vector3 _direction = Vector3.right;

	[SerializeField]
	private float _magnitude;

	[SerializeField]
	private float _capScale = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float _lineWidth = 1f;

	private Transform _cone;

	private Transform cone
	{
		get
		{
			if ((Object)(object)_cone == (Object)null)
			{
				_cone = ((Component)this).transform.Find("Cone");
			}
			return _cone;
		}
	}

	private LineRenderer lineRenderer => ((Component)this).gameObject.GetComponent<LineRenderer>();

	public Vector3 direction
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _direction;
		}
		set
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			_direction = ((Vector3)(ref value)).normalized;
			ApplyDirection(_direction);
		}
	}

	public float magnitude
	{
		get
		{
			return _magnitude;
		}
		set
		{
			if (value < 0f)
			{
				throw new ArgumentException("Magnitude must be positive");
			}
			_magnitude = value;
			ApplyMagnitude(value);
		}
	}

	public Color color
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _color;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			_color = value;
			ApplyColor(value);
		}
	}

	private void Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ApplyColor(color);
		ApplyDirection(_direction);
		ApplyCapScale(_capScale);
		ApplyLineWidth(_lineWidth);
		ApplyMagnitude(_magnitude);
	}

	public void SetVector(Vector3 v)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		direction = v;
		magnitude = ((Vector3)(ref v)).magnitude;
	}

	public void SetCapScale(float capScale)
	{
		_capScale = capScale;
		ApplyCapScale(_capScale);
	}

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(_lineWidth);
	}

	private void ApplyColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		lineRenderer.startColor = color;
		lineRenderer.endColor = color;
		((Component)cone).GetComponent<Renderer>().material.color = color;
	}

	private void ApplyDirection(Vector3 direction)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		lineRenderer.SetPosition(1, _magnitude * direction);
		cone.localRotation = Quaternion.FromToRotation(Vector3.up, direction);
	}

	private void ApplyMagnitude(float magnitude)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		lineRenderer.SetPosition(1, magnitude * direction);
		if (magnitude == 0f)
		{
			cone.localScale = Vector3.zero;
			cone.localPosition = Vector3.zero;
		}
		else
		{
			ApplyCapScale(_capScale);
			cone.localPosition = (cone.localScale.y + magnitude) * direction;
		}
	}

	private void ApplyCapScale(float capScale)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		cone.localScale = capScale * Vector3.one;
	}

	private void ApplyLineWidth(float lineWidth)
	{
		lineRenderer.startWidth = lineWidth;
		lineRenderer.endWidth = lineWidth;
	}
}
