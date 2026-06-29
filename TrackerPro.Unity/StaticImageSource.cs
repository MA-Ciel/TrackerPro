using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace TrackerPro.Unity;

public class StaticImageSource : ImageSource
{
	[SerializeField]
	private Texture[] _availableSources;

	[SerializeField]
	private ResolutionStruct[] _defaultAvailableResolutions = new ResolutionStruct[3]
	{
		new ResolutionStruct(512, 512, 0.0),
		new ResolutionStruct(640, 480, 0.0),
		new ResolutionStruct(1280, 720, 0.0)
	};

	private Texture2D _outputTexture;

	private Texture _image;

	private bool _isPlaying;

	private Texture image
	{
		get
		{
			if ((Object)(object)_image == (Object)null && _availableSources != null && _availableSources.Length != 0)
			{
				image = _availableSources[0];
			}
			return _image;
		}
		set
		{
			_image = value;
			base.resolution = GetDefaultResolution();
		}
	}

	public override double frameRate => 0.0;

	public override string sourceName
	{
		get
		{
			if (!((Object)(object)image != (Object)null))
			{
				return null;
			}
			return ((Object)image).name;
		}
	}

	public override string[] sourceCandidateNames => _availableSources?.Select((Texture source) => ((Object)source).name).ToArray();

	public override ResolutionStruct[] availableResolutions => _defaultAvailableResolutions;

	public override bool isPrepared => (Object)(object)_outputTexture != (Object)null;

	public override bool isPlaying => _isPlaying;

	public override void SelectSource(int sourceId)
	{
		if (sourceId < 0 || sourceId >= _availableSources.Length)
		{
			throw new ArgumentException($"Invalid source ID: {sourceId}");
		}
		image = _availableSources[sourceId];
	}

	public override IEnumerator Play()
	{
		if ((Object)(object)image == (Object)null)
		{
			throw new InvalidOperationException("Image is not selected");
		}
		if (!isPlaying)
		{
			InitializeOutputTexture(image);
			_isPlaying = true;
			yield return null;
		}
	}

	public override IEnumerator Resume()
	{
		if (!isPrepared)
		{
			throw new InvalidOperationException("Image is not prepared");
		}
		_isPlaying = true;
		yield return null;
	}

	public override void Pause()
	{
		_isPlaying = false;
	}

	public override void Stop()
	{
		_isPlaying = false;
		_outputTexture = null;
	}

	public override Texture GetCurrentTexture()
	{
		return (Texture)(object)_outputTexture;
	}

	private ResolutionStruct GetDefaultResolution()
	{
		ResolutionStruct[] array = availableResolutions;
		if (array != null && array.Length != 0)
		{
			return array[0];
		}
		return default(ResolutionStruct);
	}

	private void InitializeOutputTexture(Texture src)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		_outputTexture = new Texture2D(textureWidth, textureHeight, (TextureFormat)4, false);
		Texture val = (Texture)new Texture2D(textureWidth, textureHeight, (TextureFormat)4, false);
		Graphics.ConvertTexture(src, val);
		RenderTexture active = RenderTexture.active;
		RenderTexture val2 = new RenderTexture(val.width, val.height, 32);
		Graphics.Blit(val, val2);
		RenderTexture.active = val2;
		Rect val3 = default(Rect);
		((Rect)(ref val3))._002Ector(0f, 0f, (float)((Texture)_outputTexture).width, (float)((Texture)_outputTexture).height);
		_outputTexture.ReadPixels(val3, 0, 0);
		_outputTexture.Apply();
		RenderTexture.active = active;
	}
}
