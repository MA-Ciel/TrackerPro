using UnityEngine;

namespace TrackerPro.Unity;

public class LineAnnotation : HierarchicalAnnotation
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
	}

	public void SetColor(Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		_color = color;
		ApplyColor(_color);
	}

	public void SetLineWidth(float lineWidth)
	{
		_lineWidth = lineWidth;
		ApplyLineWidth(_lineWidth);
	}

	public void Draw(Vector3 a, Vector3 b)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		_lineRenderer.SetPositions((Vector3[])(object)new Vector3[2] { a, b });
	}

	public void Draw(GameObject a, GameObject b)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		_lineRenderer.SetPositions((Vector3[])(object)new Vector3[2]
		{
			a.transform.localPosition,
			b.transform.localPosition
		});
	}

	public void ApplyColor(Color color)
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
