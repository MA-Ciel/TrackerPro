using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace TrackerPro.Unity;

public class WebCamSource : ImageSource
{
	private class ResolutionStructComparer : IComparer<ResolutionStruct>
	{
		private readonly int _preferableDefaultWidth;

		public ResolutionStructComparer(int preferableDefaultWidth)
		{
			_preferableDefaultWidth = preferableDefaultWidth;
		}

		public int Compare(ResolutionStruct a, ResolutionStruct b)
		{
			int num = Mathf.Abs(a.width - _preferableDefaultWidth);
			int num2 = Mathf.Abs(b.width - _preferableDefaultWidth);
			if (num != num2)
			{
				return num - num2;
			}
			if (a.height != b.height)
			{
				return a.height - b.height;
			}
			return (int)(a.frameRate - b.frameRate);
		}
	}

	[Tooltip("For the default resolution, the one whose width is closest to this value will be chosen")]
	[SerializeField]
	private int _preferableDefaultWidth = 1280;

	public UnityEvent OnInitialized;

	private const string _TAG = "WebCamSource";

	[SerializeField]
	private ResolutionStruct[] _defaultAvailableResolutions = new ResolutionStruct[10]
	{
		new ResolutionStruct(176, 144, 30.0),
		new ResolutionStruct(320, 240, 30.0),
		new ResolutionStruct(424, 240, 30.0),
		new ResolutionStruct(640, 360, 30.0),
		new ResolutionStruct(640, 480, 30.0),
		new ResolutionStruct(848, 480, 30.0),
		new ResolutionStruct(960, 540, 30.0),
		new ResolutionStruct(1280, 720, 30.0),
		new ResolutionStruct(1600, 896, 30.0),
		new ResolutionStruct(1920, 1080, 30.0)
	};

	private static readonly object _PermissionLock = new object();

	private static bool _IsPermitted = false;

	private WebCamTexture _webCamTexture;

	private WebCamDevice? _webCamDevice;

	private WebCamDevice[] _availableSources;

	private bool _isInitialized;

	private WebCamTexture webCamTexture
	{
		get
		{
			return _webCamTexture;
		}
		set
		{
			if ((Object)(object)_webCamTexture != (Object)null)
			{
				_webCamTexture.Stop();
			}
			_webCamTexture = value;
		}
	}

	public override int textureWidth
	{
		get
		{
			if (isPrepared)
			{
				return ((Texture)webCamTexture).width;
			}
			return 0;
		}
	}

	public override int textureHeight
	{
		get
		{
			if (isPrepared)
			{
				return ((Texture)webCamTexture).height;
			}
			return 0;
		}
	}

	public override bool isVerticallyFlipped
	{
		get
		{
			if (isPrepared)
			{
				return webCamTexture.videoVerticallyMirrored;
			}
			return false;
		}
	}

	public override bool isFrontFacing
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (isPrepared)
			{
				WebCamDevice? val = webCamDevice;
				if (val.HasValue)
				{
					WebCamDevice valueOrDefault = val.GetValueOrDefault();
					return ((WebCamDevice)(ref valueOrDefault)).isFrontFacing;
				}
			}
			return false;
		}
	}

	public override RotationAngle rotation
	{
		get
		{
			if (isPrepared)
			{
				return (RotationAngle)webCamTexture.videoRotationAngle;
			}
			return RotationAngle.Rotation0;
		}
	}

	private WebCamDevice? webCamDevice
	{
		get
		{
			return _webCamDevice;
		}
		set
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			WebCamDevice? val = _webCamDevice;
			if (val.HasValue)
			{
				WebCamDevice valueOrDefault = val.GetValueOrDefault();
				if (value.HasValue)
				{
					WebCamDevice valueOrDefault2 = value.GetValueOrDefault();
					if (((WebCamDevice)(ref valueOrDefault2)).name == ((WebCamDevice)(ref valueOrDefault)).name)
					{
						return;
					}
				}
			}
			else if (!value.HasValue)
			{
				return;
			}
			_webCamDevice = value;
			base.resolution = GetDefaultResolution();
			Debug.Log((object)$"Resolution:{base.resolution}");
		}
	}

	public override string sourceName
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			WebCamDevice? val = webCamDevice;
			if (val.HasValue)
			{
				WebCamDevice valueOrDefault = val.GetValueOrDefault();
				return ((WebCamDevice)(ref valueOrDefault)).name;
			}
			return null;
		}
	}

	private WebCamDevice[] availableSources
	{
		get
		{
			if (_availableSources == null)
			{
				_availableSources = WebCamTexture.devices;
			}
			return _availableSources;
		}
		set
		{
			_availableSources = value;
		}
	}

	public override string[] sourceCandidateNames => availableSources?.Select((WebCamDevice device) => ((WebCamDevice)(ref device)).name).ToArray();

	public override ResolutionStruct[] availableResolutions
	{
		get
		{
			if (webCamDevice.HasValue)
			{
				return _defaultAvailableResolutions;
			}
			return null;
		}
	}

	public override bool isPrepared => (Object)(object)webCamTexture != (Object)null;

	public override bool isPlaying
	{
		get
		{
			if ((Object)(object)webCamTexture != (Object)null)
			{
				return webCamTexture.isPlaying;
			}
			return false;
		}
	}

	private IEnumerator Start()
	{
		yield return GetPermission();
		if (!_IsPermitted)
		{
			_isInitialized = true;
			yield break;
		}
		availableSources = WebCamTexture.devices;
		if (availableSources != null && availableSources.Length != 0)
		{
			webCamDevice = availableSources[0];
		}
		_isInitialized = true;
		UnityEvent onInitialized = OnInitialized;
		if (onInitialized != null)
		{
			onInitialized.Invoke();
		}
	}

	private IEnumerator GetPermission()
	{
		lock (_PermissionLock)
		{
			if (!_IsPermitted)
			{
				_IsPermitted = true;
				yield return (object)new WaitForEndOfFrame();
				yield break;
			}
		}
	}

	public override void SelectSource(int sourceId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (sourceId < 0 || sourceId >= availableSources.Length)
		{
			webCamDevice = availableSources[availableSources.Length - 1];
		}
		else
		{
			webCamDevice = availableSources[sourceId];
		}
	}

	public override IEnumerator Play()
	{
		yield return (object)new WaitUntil((Func<bool>)(() => _isInitialized));
		if (!_IsPermitted)
		{
			throw new InvalidOperationException("Not permitted to access cameras");
		}
		InitializeWebCamTexture();
		webCamTexture.Play();
		yield return WaitForWebCamTexture();
	}

	public override IEnumerator Resume()
	{
		if (!isPrepared)
		{
			throw new InvalidOperationException("WebCamTexture is not prepared yet");
		}
		if (!webCamTexture.isPlaying)
		{
			webCamTexture.Play();
		}
		yield return WaitForWebCamTexture();
	}

	public override void Pause()
	{
		if (isPlaying)
		{
			webCamTexture.Pause();
		}
	}

	public override void Stop()
	{
		if ((Object)(object)webCamTexture != (Object)null)
		{
			webCamTexture.Stop();
		}
		webCamTexture = null;
	}

	public override Texture GetCurrentTexture()
	{
		return (Texture)(object)webCamTexture;
	}

	private ResolutionStruct GetDefaultResolution()
	{
		ResolutionStruct[] array = availableResolutions;
		Debug.Log((object)$"Deafult Resolution:{array}");
		if (array != null && array.Length != 0)
		{
			return array.OrderBy((ResolutionStruct resolution) => resolution, new ResolutionStructComparer(_preferableDefaultWidth)).First();
		}
		return default(ResolutionStruct);
	}

	private void InitializeWebCamTexture()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		Stop();
		WebCamDevice? val = webCamDevice;
		if (val.HasValue)
		{
			WebCamDevice valueOrDefault = val.GetValueOrDefault();
			webCamTexture = new WebCamTexture(((WebCamDevice)(ref valueOrDefault)).name, base.resolution.width, base.resolution.height, (int)base.resolution.frameRate);
			Debug.Log((object)$"FrameRate:{webCamTexture.requestedFPS},width:{base.resolution.width}");
			return;
		}
		throw new InvalidOperationException("Cannot initialize WebCamTexture because WebCamDevice is not selected");
	}

	private IEnumerator WaitForWebCamTexture()
	{
		int count = 0;
		yield return (object)new WaitUntil((Func<bool>)(() => count++ > 2000 || ((Texture)webCamTexture).width > 16));
		if (((Texture)webCamTexture).width <= 16)
		{
			throw new TimeoutException("Failed to start WebCam");
		}
	}
}
