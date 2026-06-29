using UnityEngine;
using UnityEngine.UI;

namespace TrackerPro.Unity;

public class LabelAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private Text _labelText;

	[SerializeField]
	private Transform _backgroundTransform;

	public void Draw(string text, Vector3 position, Color color, float maxWidth, float maxHeight)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (ActivateFor(text))
		{
			((Component)_labelText).transform.localPosition = new Vector3(position.x, position.y, -1f);
			((Component)_labelText).transform.localRotation = Quaternion.Euler(0f, 0f, (float)(0 - rotationAngle));
			_labelText.text = text;
			((Graphic)_labelText).color = DecideTextColor(color);
			_labelText.fontSize = GetFontSize(text, maxWidth, Mathf.Min(maxHeight, 48f));
			float num = Mathf.Min(_labelText.preferredWidth + 24f, maxWidth);
			float preferredHeight = _labelText.preferredHeight;
			((Component)_labelText).GetComponent<RectTransform>().sizeDelta = new Vector2(num, preferredHeight);
			_backgroundTransform.localScale = new Vector3(num / 10f, 1f, preferredHeight / 10f);
			((Component)_backgroundTransform).gameObject.GetComponent<Renderer>().material.color = color;
		}
	}

	private int GetFontSize(string text, float maxWidth, float maxHeight)
	{
		return (int)Mathf.Clamp(Mathf.Min(maxWidth / (float)text.Length, maxHeight), 24f, 72f);
	}

	private Color DecideTextColor(Color backgroundColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		float num = CalcContrastRatio(Color.white, backgroundColor);
		float num2 = CalcContrastRatio(backgroundColor, Color.black);
		if (!(num < num2))
		{
			return Color.white;
		}
		return Color.black;
	}

	private float CalcRelativeLuminance(Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		float num = ((color.r <= 0.03928f) ? (color.r / 12.92f) : Mathf.Pow((color.r + 0.055f) / 1.055f, 2.4f));
		float num2 = ((color.g <= 0.03928f) ? (color.g / 12.92f) : Mathf.Pow((color.g + 0.055f) / 1.055f, 2.4f));
		float num3 = ((color.b <= 0.03928f) ? (color.b / 12.92f) : Mathf.Pow((color.b + 0.055f) / 1.055f, 2.4f));
		return 0.2126f * num + 0.7152f * num2 + 0.0722f * num3;
	}

	private float CalcContrastRatio(Color lighter, Color darker)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		float num = CalcRelativeLuminance(lighter);
		float num2 = CalcRelativeLuminance(darker);
		return (num + 0.05f) / (num2 + 0.05f);
	}
}
