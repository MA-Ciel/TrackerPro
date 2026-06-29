using System;
using System.Collections;
using System.Collections.Generic;
using AOT;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;

namespace TrackerPro.Unity;

public class TextureFrame
{
	public class ReleaseEvent : UnityEvent<TextureFrame>
	{
	}

	private const string _TAG = "TextureFrame";

	private static readonly GlobalInstanceTable<Guid, TextureFrame> _InstanceTable = new GlobalInstanceTable<Guid, TextureFrame>(100);

	private static readonly Dictionary<uint, Guid> _NameTable = new Dictionary<uint, Guid>();

	private readonly Texture2D _texture;

	private IntPtr _nativeTexturePtr = IntPtr.Zero;

	private GlSyncPoint _glSyncToken;

	private Texture2D _textureBuffer;

	private Color32[] _pixelsBuffer;

	private readonly Guid _instanceId;

	public readonly int width;

	public readonly int height;

	public readonly TextureFormat format;

	private ImageFormat.Types.Format _format;

	public readonly ReleaseEvent OnRelease;

	private Color32[] pixelsBuffer
	{
		get
		{
			if (_pixelsBuffer == null)
			{
				_pixelsBuffer = (Color32[])(object)new Color32[width * height];
			}
			return _pixelsBuffer;
		}
	}

	public ImageFormat.Types.Format imageFormat
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			if (_format == ImageFormat.Types.Format.Unknown)
			{
				_format = format.ToImageFormat();
			}
			return _format;
		}
	}

	public bool isReadable => ((Texture)_texture).isReadable;

	public GpuBufferFormat gpuBufferformat => GpuBufferFormat.kBGRA32;

	private TextureFrame(Texture2D texture)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		_texture = texture;
		width = ((Texture)texture).width;
		height = ((Texture)texture).height;
		format = texture.format;
		OnRelease = new ReleaseEvent();
		_instanceId = Guid.NewGuid();
		_InstanceTable.Add(_instanceId, this);
	}

	public TextureFrame(int width, int height, TextureFormat format)
		: this(new Texture2D(width, height, format, false))
	{
	}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	//IL_000f: Expected O, but got Unknown


	public TextureFrame(int width, int height)
		: this(width, height, (TextureFormat)4)
	{
	}

	public void CopyTexture(Texture dst)
	{
		Graphics.CopyTexture((Texture)(object)_texture, dst);
	}

	public void CopyTextureFrom(Texture src)
	{
		Graphics.CopyTexture(src, (Texture)(object)_texture);
	}

	public bool ConvertTexture(Texture dst)
	{
		return Graphics.ConvertTexture((Texture)(object)_texture, dst);
	}

	public bool ConvertTextureFrom(Texture src)
	{
		return Graphics.ConvertTexture(src, (Texture)(object)_texture);
	}

	public bool ReadTextureFromOnGPU(Texture src)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (GetTextureFormat(src) != format)
		{
			return Graphics.ConvertTexture(src, (Texture)(object)_texture);
		}
		Graphics.CopyTexture(src, (Texture)(object)_texture);
		return true;
	}

	public void ReadTextureFromOnCPU(Texture src)
	{
		Texture2D val = LoadToTextureBuffer(src);
		SetPixels32(val.GetPixels32());
	}

	public void ReadTextureFromOnCPU(Texture2D src)
	{
		SetPixels32(src.GetPixels32());
	}

	public void ReadTextureFromOnCPU(WebCamTexture src)
	{
		SetPixels32(src.GetPixels32(pixelsBuffer));
	}

	public Color GetPixel(int x, int y)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return _texture.GetPixel(x, y);
	}

	public Color32[] GetPixels32()
	{
		return _texture.GetPixels32();
	}

	public void SetPixels32(Color32[] pixels)
	{
		_texture.SetPixels32(pixels);
		_texture.Apply();
		RevokeNativeTexturePtr();
	}

	public NativeArray<T> GetRawTextureData<T>() where T : struct
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _texture.GetRawTextureData<T>();
	}

	public IntPtr GetNativeTexturePtr()
	{
		if (_nativeTexturePtr == IntPtr.Zero)
		{
			_nativeTexturePtr = ((Texture)_texture).GetNativeTexturePtr();
			uint num = (uint)(int)_nativeTexturePtr;
			lock (((ICollection)_NameTable).SyncRoot)
			{
				if (!AcquireName(num, _instanceId))
				{
					throw new InvalidProgramException($"Another instance (id={_instanceId}) is using the specified name ({num}) now");
				}
				_NameTable.Add(num, _instanceId);
			}
		}
		return _nativeTexturePtr;
	}

	public uint GetTextureName()
	{
		return (uint)(int)GetNativeTexturePtr();
	}

	public Guid GetInstanceID()
	{
		return _instanceId;
	}

	public ImageFrame BuildImageFrame()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new ImageFrame(imageFormat, width, height, 4 * width, GetRawTextureData<byte>());
	}

	public GpuBuffer BuildGpuBuffer(GlContext glContext)
	{
		throw new NotSupportedException("This method is only supported on Linux or Android");
	}

	public void RemoveAllReleaseListeners()
	{
		((UnityEventBase)OnRelease).RemoveAllListeners();
	}

	public void Release(GlSyncPoint token = null)
	{
		if (_glSyncToken != null)
		{
			_glSyncToken.Dispose();
		}
		_glSyncToken = token;
		((UnityEvent<TextureFrame>)(object)OnRelease).Invoke(this);
	}

	public void WaitUntilReleased()
	{
		if (_glSyncToken != null)
		{
			_glSyncToken.Wait();
			_glSyncToken.Dispose();
			_glSyncToken = null;
		}
	}

	[MonoPInvokeCallback(typeof(GlTextureBuffer.DeletionCallback))]
	public static void OnReleaseTextureFrame(uint textureName, IntPtr syncTokenPtr)
	{
		if (_NameTable.TryGetValue(textureName, out var value) && _InstanceTable.TryGetValue(value, out TextureFrame value2))
		{
			GlSyncPoint token = ((syncTokenPtr == IntPtr.Zero) ? null : new GlSyncPoint(syncTokenPtr));
			value2.Release(token);
		}
	}

	private static bool AcquireName(uint name, Guid ownerId)
	{
		if (_NameTable.TryGetValue(name, out var value))
		{
			if (ownerId != value && _InstanceTable.TryGetValue(value, out TextureFrame _))
			{
				return false;
			}
			_NameTable.Remove(name);
		}
		return true;
	}

	private static TextureFormat GetTextureFormat(Texture texture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GraphicsFormatUtility.GetTextureFormat(texture.graphicsFormat);
	}

	private bool RevokeNativeTexturePtr()
	{
		if (_nativeTexturePtr == IntPtr.Zero)
		{
			return true;
		}
		uint textureName = GetTextureName();
		if (!_NameTable.Remove(textureName))
		{
			return false;
		}
		_nativeTexturePtr = IntPtr.Zero;
		return true;
	}

	private Texture2D LoadToTextureBuffer(Texture texture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		TextureFormat textureFormat = GetTextureFormat(texture);
		if ((Object)(object)_textureBuffer == (Object)null || _textureBuffer.format != textureFormat)
		{
			_textureBuffer = new Texture2D(width, height, textureFormat, false);
		}
		RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height, 32);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		Graphics.Blit(texture, temporary);
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(0f, 0f, (float)Mathf.Min(((Texture)temporary).width, ((Texture)_textureBuffer).width), (float)Mathf.Min(((Texture)temporary).height, ((Texture)_textureBuffer).height));
		_textureBuffer.ReadPixels(val, 0, 0);
		_textureBuffer.Apply();
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return _textureBuffer;
	}
}
