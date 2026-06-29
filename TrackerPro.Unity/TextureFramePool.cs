using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TrackerPro.Unity;

public class TextureFramePool : MonoBehaviour
{
	private const string _TAG = "TextureFramePool";

	[SerializeField]
	private int _poolSize = 10;

	private readonly object _formatLock = new object();

	private int _textureWidth;

	private int _textureHeight;

	private TextureFormat _format = (TextureFormat)4;

	private Queue<TextureFrame> _availableTextureFrames;

	private Dictionary<Guid, TextureFrame> _textureFramesInUse;

	public int frameCount
	{
		get
		{
			int num = ((_availableTextureFrames != null) ? _availableTextureFrames.Count : 0);
			int num2 = ((_textureFramesInUse != null) ? _textureFramesInUse.Count : 0);
			return num + num2;
		}
	}

	private void Start()
	{
		_availableTextureFrames = new Queue<TextureFrame>(_poolSize);
		_textureFramesInUse = new Dictionary<Guid, TextureFrame>();
	}

	private void OnDestroy()
	{
		lock (((ICollection)_availableTextureFrames).SyncRoot)
		{
			_availableTextureFrames.Clear();
			_availableTextureFrames = null;
		}
		lock (((ICollection)_textureFramesInUse).SyncRoot)
		{
			foreach (TextureFrame value in _textureFramesInUse.Values)
			{
				((UnityEvent<TextureFrame>)(object)value.OnRelease).RemoveListener((UnityAction<TextureFrame>)OnTextureFrameRelease);
			}
			_textureFramesInUse.Clear();
			_textureFramesInUse = null;
		}
	}

	public void ResizeTexture(int textureWidth, int textureHeight, TextureFormat format)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		lock (_formatLock)
		{
			_textureWidth = textureWidth;
			_textureHeight = textureHeight;
			_format = format;
		}
	}

	public void ResizeTexture(int textureWidth, int textureHeight)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		ResizeTexture(textureWidth, textureHeight, _format);
	}

	public bool TryGetTextureFrame(out TextureFrame outFrame)
	{
		TextureFrame textureFrame = null;
		lock (((ICollection)_availableTextureFrames).SyncRoot)
		{
			if (_poolSize <= frameCount)
			{
				while (_availableTextureFrames.Count > 0)
				{
					TextureFrame textureFrame2 = _availableTextureFrames.Dequeue();
					if (!IsStale(textureFrame2))
					{
						textureFrame = textureFrame2;
						break;
					}
				}
			}
			else
			{
				textureFrame = CreateNewTextureFrame();
			}
		}
		if (textureFrame == null)
		{
			outFrame = null;
			return false;
		}
		lock (((ICollection)_textureFramesInUse).SyncRoot)
		{
			_textureFramesInUse.Add(textureFrame.GetInstanceID(), textureFrame);
		}
		textureFrame.WaitUntilReleased();
		outFrame = textureFrame;
		return true;
	}

	private void OnTextureFrameRelease(TextureFrame textureFrame)
	{
		lock (((ICollection)_textureFramesInUse).SyncRoot)
		{
			if (_textureFramesInUse.Remove(textureFrame.GetInstanceID()) && frameCount <= _poolSize && !IsStale(textureFrame))
			{
				_availableTextureFrames.Enqueue(textureFrame);
			}
		}
	}

	private bool IsStale(TextureFrame textureFrame)
	{
		lock (_formatLock)
		{
			return textureFrame.width != _textureWidth || textureFrame.height != _textureHeight;
		}
	}

	private TextureFrame CreateNewTextureFrame()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TextureFrame textureFrame = new TextureFrame(_textureWidth, _textureHeight, _format);
		((UnityEvent<TextureFrame>)(object)textureFrame.OnRelease).AddListener((UnityAction<TextureFrame>)OnTextureFrameRelease);
		return textureFrame;
	}
}
