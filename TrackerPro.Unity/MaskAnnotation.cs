using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

namespace TrackerPro.Unity;

public class MaskAnnotation : HierarchicalAnnotation
{
	[SerializeField]
	private RawImage _screen;

	[SerializeField]
	private Shader _maskShader;

	[SerializeField]
	private Texture2D _maskTexture;

	[SerializeField]
	private Color _color = Color.blue;

	[SerializeField]
	[Range(0f, 1f)]
	private float _threshold = 0.9f;

	private Material _prevMaterial;

	private Material _material;

	private GraphicsBuffer _maskBuffer;

	private void OnEnable()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ApplyMaskTexture((Texture)(object)_maskTexture, _color);
		ApplyThreshold(_threshold);
	}

	private void OnDisable()
	{
		if ((Object)(object)_prevMaterial != (Object)null)
		{
			ApplyMaterial(_prevMaterial);
		}
	}

	private void OnDestroy()
	{
		if (_maskBuffer != null)
		{
			_maskBuffer.Release();
		}
	}

	public void Init(int width, int height)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		_material = new Material(_maskShader)
		{
			renderQueue = 3000
		};
		_material.SetTexture("_MainTex", _screen.texture);
		ApplyMaskTexture((Texture)(object)_maskTexture, _color);
		_material.SetInt("_Width", width);
		_material.SetInt("_Height", height);
		ApplyThreshold(_threshold);
		InitMaskBuffer(width, height);
	}

	public void Draw(float[] mask, int width, int height)
	{
		if (mask == null)
		{
			ApplyMaterial(_prevMaterial);
			return;
		}
		if (mask.Length != width * height)
		{
			throw new ArgumentException("mask size must equal width * height");
		}
		ApplyMaterial(_material);
		_maskBuffer.SetData((Array)mask);
	}

	private Texture2D CreateMonoColorTexture(Color color)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(1, 1, (TextureFormat)4, false);
		Color32 val2 = default(Color32);
		((Color32)(ref val2))._002Ector((byte)(255f * color.r), (byte)(255f * color.g), (byte)(255f * color.b), (byte)(255f * color.a));
		val.SetPixels32((Color32[])(object)new Color32[1] { val2 });
		val.Apply();
		return val;
	}

	private void InitMaskBuffer(int width, int height)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (_maskBuffer != null)
		{
			_maskBuffer.Release();
		}
		int num = Marshal.SizeOf(typeof(float));
		_maskBuffer = new GraphicsBuffer((Target)16, width * height, num);
		_material.SetBuffer("_MaskBuffer", _maskBuffer);
	}

	private void ApplyMaterial(Material material)
	{
		if ((Object)(object)_prevMaterial == (Object)null)
		{
			_prevMaterial = ((Graphic)_screen).material;
		}
		if ((Object)(object)((Graphic)_screen).material != (Object)(object)material)
		{
			((Graphic)_screen).material = material;
		}
	}

	private void ApplyMaskTexture(Texture maskTexture, Color maskColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)_material != (Object)null)
		{
			_material.SetTexture("_MaskTex", (Texture)(((Object)(object)maskTexture == (Object)null) ? ((object)CreateMonoColorTexture(maskColor)) : ((object)maskTexture)));
		}
	}

	private void ApplyThreshold(float threshold)
	{
		if ((Object)(object)_material != (Object)null)
		{
			_material.SetFloat("_Threshold", threshold);
		}
	}
}
