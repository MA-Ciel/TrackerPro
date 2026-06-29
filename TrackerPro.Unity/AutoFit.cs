using System;
using UnityEngine;

namespace TrackerPro.Unity;

public class AutoFit : MonoBehaviour
{
	[Serializable]
	public enum FitMode
	{
		Expand,
		Shrink,
		FitWidth,
		FitHeight
	}

	[SerializeField]
	private FitMode _fitMode;

	private void LateUpdate()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		RectTransform component = ((Component)this).GetComponent<RectTransform>();
		Rect rect = component.rect;
		if (((Rect)(ref rect)).width == 0f)
		{
			return;
		}
		rect = component.rect;
		if (((Rect)(ref rect)).height != 0f)
		{
			Rect rect2 = ((Component)((Component)this).gameObject.transform.parent).gameObject.GetComponent<RectTransform>().rect;
			(float, float) boundingBoxSize = GetBoundingBoxSize(component);
			float item = boundingBoxSize.Item1;
			float item2 = boundingBoxSize.Item2;
			float num = ((Rect)(ref rect2)).width / item;
			float num2 = item2 * num;
			if (_fitMode == FitMode.FitWidth || (_fitMode == FitMode.Expand && num2 >= ((Rect)(ref rect2)).height) || (_fitMode == FitMode.Shrink && num2 <= ((Rect)(ref rect2)).height))
			{
				component.offsetMin *= num;
				component.offsetMax *= num;
			}
			else
			{
				num = ((Rect)(ref rect2)).height / item2;
				component.offsetMin *= num;
				component.offsetMax *= num;
			}
		}
	}

	private (float, float) GetBoundingBoxSize(RectTransform rectTransform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = rectTransform.rect;
		Vector2 center = ((Rect)(ref rect)).center;
		Vector2 val = default(Vector2);
		((Vector2)(ref val))._002Ector(((Rect)(ref rect)).xMin - center.x, ((Rect)(ref rect)).yMin - center.y);
		Vector2 val2 = default(Vector2);
		((Vector2)(ref val2))._002Ector(((Rect)(ref rect)).xMax - center.x, ((Rect)(ref rect)).yMin - center.y);
		Vector3 val3 = ((Transform)rectTransform).rotation * Vector2.op_Implicit(val);
		Vector3 val4 = ((Transform)rectTransform).rotation * Vector2.op_Implicit(val2);
		float num = Mathf.Max(Mathf.Abs(val3.x), Mathf.Abs(val4.x));
		float num2 = Mathf.Max(Mathf.Abs(val3.y), Mathf.Abs(val4.y));
		return (2f * num, 2f * num2);
	}
}
