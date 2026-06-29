using UnityEngine;

namespace TrackerPro.Unity;

public class CircleAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private LineRenderer _lineRenderer;

	[SerializeField]
	private Color _color = Color.green;

	[SerializeField]
	[Range(0f, 1f)]
	private float _lineWidth = 1f;

	private void OnEnable()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ApplyColor(_color);
		ApplyLineWidth(_lineWidth);
	}

	private void OnDisable()
	{
		ApplyLineWidth(0f);
		_lineRenderer.positionCount = 0;
		_lineRenderer.SetPositions((Vector3[])(object)new Vector3[0]);
	}

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(color);
	}

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(lineWidth);
	}

	public void Draw(Vector3 center, float radius, int vertices = 128)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = default(Vector3);
		((Vector3)(ref val))._002Ector(radius, 0f, 0f);
		Vector3[] array = (Vector3[])(object)new Vector3[vertices];
		for (int i = 0; i < array.Length; i++)
		{
			Quaternion val2 = Quaternion.Euler(0f, 0f, (float)(i * 360 / array.Length));
			array[i] = val2 * val + center;
		}
		_lineRenderer.positionCount = array.Length;
		_lineRenderer.SetPositions(array);
	}

	private void ApplyColor(Color color)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_lineRenderer != (Object)null)
		{
			_lineRenderer.startColor = color;
			_lineRenderer.endColor = color;
		}
	}

	private void ApplyLineWidth(float lineWidth)
	{
		if ((Object)(object)_lineRenderer != (Object)null)
		{
			_lineRenderer.startWidth = lineWidth;
			_lineRenderer.endWidth = lineWidth;
		}
	}
}
