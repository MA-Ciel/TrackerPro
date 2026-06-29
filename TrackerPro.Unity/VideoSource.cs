using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Video;

namespace TrackerPro.Unity;

public class VideoSource : ImageSource
{
	[SerializeField]
	private VideoClip[] _availableSources;

	private VideoClip _video;

	private VideoPlayer _videoPlayer;

	private VideoClip video
	{
		get
		{
			if ((Object)(object)_video == (Object)null && _availableSources != null && _availableSources.Length != 0)
			{
				video = _availableSources[0];
			}
			return _video;
		}
		set
		{
			_video = value;
			base.resolution = new ResolutionStruct((int)_video.width, (int)_video.height, _video.frameRate);
		}
	}

	public override string sourceName
	{
		get
		{
			if (!((Object)(object)video != (Object)null))
			{
				return null;
			}
			return ((Object)video).name;
		}
	}

	public override string[] sourceCandidateNames => _availableSources?.Select((VideoClip source) => ((Object)source).name).ToArray();

	public override ResolutionStruct[] availableResolutions
	{
		get
		{
			if (!((Object)(object)video == (Object)null))
			{
				return new ResolutionStruct[1]
				{
					new ResolutionStruct((int)video.width, (int)video.height, video.frameRate)
				};
			}
			return null;
		}
	}

	public override bool isPlaying
	{
		get
		{
			if ((Object)(object)_videoPlayer != (Object)null)
			{
				return _videoPlayer.isPlaying;
			}
			return false;
		}
	}

	public override bool isPrepared
	{
		get
		{
			if ((Object)(object)_videoPlayer != (Object)null)
			{
				return _videoPlayer.isPrepared;
			}
			return false;
		}
	}

	public override void SelectSource(int sourceId)
	{
		if (sourceId < 0 || sourceId >= _availableSources.Length)
		{
			throw new ArgumentException($"Invalid source ID: {sourceId}");
		}
		video = _availableSources[sourceId];
		if ((Object)(object)_videoPlayer != (Object)null)
		{
			_videoPlayer.clip = video;
		}
	}

	public override IEnumerator Play()
	{
		if ((Object)(object)video == (Object)null)
		{
			throw new InvalidOperationException("Video is not selected");
		}
		_videoPlayer = ((Component)this).gameObject.AddComponent<VideoPlayer>();
		_videoPlayer.renderMode = (VideoRenderMode)4;
		_videoPlayer.isLooping = true;
		_videoPlayer.clip = video;
		_videoPlayer.Prepare();
		yield return (object)new WaitUntil((Func<bool>)(() => _videoPlayer.isPrepared));
		_videoPlayer.Play();
	}

	public override IEnumerator Resume()
	{
		if (!isPrepared)
		{
			throw new InvalidOperationException("VideoPlayer is not prepared");
		}
		if (!isPlaying)
		{
			_videoPlayer.Play();
		}
		yield return null;
	}

	public override void Pause()
	{
		if (isPlaying)
		{
			_videoPlayer.Pause();
		}
	}

	public override void Stop()
	{
		if (!((Object)(object)_videoPlayer == (Object)null))
		{
			_videoPlayer.Stop();
			Object.Destroy((Object)(object)((Component)this).gameObject.GetComponent<VideoPlayer>());
			_videoPlayer = null;
		}
	}

	public override Texture GetCurrentTexture()
	{
		if (!((Object)(object)_videoPlayer != (Object)null))
		{
			return null;
		}
		return _videoPlayer.texture;
	}
}
