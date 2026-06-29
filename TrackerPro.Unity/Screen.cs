using UnityEngine;
using UnityEngine.UI;

namespace TrackerPro.Unity;

public class Screen : MonoBehaviour
{
	[SerializeField]
	private RawImage _screen;

	[SerializeField]
	private bool isResize = true;

	private ImageSource _imageSource;

	public Texture texture
	{
		private get
		{
			return _screen.texture;
		}
		set
		{
			_screen.texture = value;
		}
	}

	public Rect uvRect
	{
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_screen.uvRect = value;
		}
	}

	public void Initialize(ImageSource imageSource)
	{
		_imageSource = imageSource;
		if (isResize)
		{
			Resize(_imageSource.textureWidth, _imageSource.textureHeight);
		}
		Rotate(_imageSource.rotation.Reverse());
		ResetUvRect(RunningMode.Async);
		texture = imageSource.GetCurrentTexture();
	}

	public void Resize(int width, int height)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)_screen).rectTransform.sizeDelta = new Vector2((float)width, (float)height);
	}

	public void Rotate(RotationAngle rotationAngle)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((Transform)((Graphic)_screen).rectTransform).localEulerAngles = rotationAngle.GetEulerAngles();
	}

	public void ReadSync(TextureFrame textureFrame)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		if (!(texture is Texture2D))
		{
			texture = (Texture)new Texture2D(_imageSource.textureWidth, _imageSource.textureHeight, (TextureFormat)4, false);
			ResetUvRect(RunningMode.Sync);
		}
		textureFrame.CopyTexture(texture);
	}

	private void ResetUvRect(RunningMode runningMode)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(0f, 0f, 1f, 1f);
		if (_imageSource.isVerticallyFlipped && runningMode == RunningMode.Async)
		{
			rect = FlipVertically(rect);
		}
		if (_imageSource.isFrontFacing)
		{
			RotationAngle rotation = _imageSource.rotation;
			rect = ((rotation != 0 && rotation != RotationAngle.Rotation180) ? FlipVertically(rect) : FlipHorizontally(rect));
		}
		uvRect = rect;
	}

	private Rect FlipHorizontally(Rect rect)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(1f - ((Rect)(ref rect)).x, ((Rect)(ref rect)).y, 0f - ((Rect)(ref rect)).width, ((Rect)(ref rect)).height);
	}

	private Rect FlipVertically(Rect rect)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(((Rect)(ref rect)).x, 1f - ((Rect)(ref rect)).y, ((Rect)(ref rect)).width, 0f - ((Rect)(ref rect)).height);
	}
}
