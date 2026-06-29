using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace TrackerPro.Unity;

public abstract class ImageSource : MonoBehaviour
{
	[Serializable]
	public struct ResolutionStruct
	{
		public int width;

		public int height;

		public double frameRate;

		public ResolutionStruct(int width, int height, double frameRate)
		{
			this.width = width;
			this.height = height;
			this.frameRate = frameRate;
		}

		public ResolutionStruct(Resolution resolution)
		{
			width = ((Resolution)(ref resolution)).width;
			height = ((Resolution)(ref resolution)).height;
			frameRate = ((Resolution)(ref resolution)).refreshRate;
		}

		public Resolution ToResolution()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			Resolution result = default(Resolution);
			((Resolution)(ref result)).width = width;
			((Resolution)(ref result)).height = height;
			((Resolution)(ref result)).refreshRate = (int)frameRate;
			return result;
		}

		public override string ToString()
		{
			string text = $"{width}x{height}";
			frameRate.ToString("#.##");
			if (!(frameRate > 0.0))
			{
				return text;
			}
			return text ?? "";
		}
	}

	public bool isMirror;

	public ResolutionStruct resolution { get; protected set; }

	public TextureFormat textureFormat
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!isPrepared)
			{
				throw new InvalidOperationException("ImageSource is not prepared");
			}
			return TextureFormatFor(GetCurrentTexture());
		}
	}

	public virtual int textureWidth => resolution.width;

	public virtual int textureHeight => resolution.height;

	public virtual double frameRate => resolution.frameRate;

	public float focalLengthPx { get; } = 2f;


	public bool isHorizontallyFlipped
	{
		get
		{
			return isMirror;
		}
		set
		{
			isMirror = value;
		}
	}

	public virtual bool isVerticallyFlipped { get; }

	public virtual bool isFrontFacing { get; }

	public virtual RotationAngle rotation { get; }

	public abstract string sourceName { get; }

	public abstract string[] sourceCandidateNames { get; }

	public abstract ResolutionStruct[] availableResolutions { get; }

	public abstract bool isPrepared { get; }

	public abstract bool isPlaying { get; }

	public abstract void SelectSource(int sourceId);

	public void SelectResolution(int resolutionId)
	{
		ResolutionStruct[] array = availableResolutions;
		if (resolutionId < 0 || resolutionId >= array.Length)
		{
			resolution = array[^1];
		}
		else
		{
			resolution = array[resolutionId];
		}
	}

	public abstract IEnumerator Play();

	public abstract IEnumerator Resume();

	public abstract void Pause();

	public abstract void Stop();

	public abstract Texture GetCurrentTexture();

	protected static TextureFormat TextureFormatFor(Texture texture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GraphicsFormatUtility.GetTextureFormat(texture.graphicsFormat);
	}
}
