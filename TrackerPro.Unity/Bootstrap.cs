using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace TrackerPro.Unity;

public class Bootstrap : MonoBehaviour
{
	[Serializable]
	public enum AssetLoaderType
	{
		StreamingAssets,
		AssetBundle,
		Local
	}

	private const string _TAG = "Bootstrap";

	[SerializeField]
	private ImageSourceType _defaultImageSource;

	[SerializeField]
	private InferenceMode _preferableInferenceMode;

	[SerializeField]
	private AssetLoaderType _assetLoaderType;

	[SerializeField]
	private bool _enableGlog = true;

	private bool _isGlogInitialized;

	public InferenceMode inferenceMode { get; private set; }

	public bool isFinished { get; private set; }

	private void OnEnable()
	{
		((MonoBehaviour)this).StartCoroutine(Init());
	}

	private IEnumerator Init()
	{
		Logger.SetLogger((IExtendedLogger)new MemoizedLogger(100));
		Logger.MinLogLevel = Logger.LogLevel.Debug;
		Protobuf.SetLogHandler(Protobuf.DefaultLogHandler);
		GlobalConfigManager.SetFlags();
		if (_enableGlog)
		{
			if (Glog.LogDir != null && !Directory.Exists(Glog.LogDir))
			{
				Directory.CreateDirectory(Glog.LogDir);
			}
			Glog.Initialize("TryOnPlusPlugin");
			_isGlogInitialized = true;
		}
		Debug.Log((object)"Bootstrap init");
		switch (_assetLoaderType)
		{
		default:
			yield break;
		case AssetLoaderType.AssetBundle:
			AssetLoader.Provide(new AssetBundleResourceManager("mediapipe"));
			break;
		case AssetLoaderType.StreamingAssets:
			AssetLoader.Provide(new StreamingAssetsResourceManager());
			break;
		case AssetLoaderType.Local:
			yield break;
		}
		DecideInferenceMode();
		if (inferenceMode == InferenceMode.GPU)
		{
			yield return GpuManager.Initialize();
			_ = GpuManager.IsInitialized;
		}
		ImageSourceProvider.ImageSource = GetImageSource(_defaultImageSource);
		isFinished = true;
	}

	public ImageSource GetImageSource(ImageSourceType imageSourceType)
	{
		return imageSourceType switch
		{
			ImageSourceType.WebCamera => ((Component)this).GetComponent<WebCamSource>(), 
			ImageSourceType.Image => ((Component)this).GetComponent<StaticImageSource>(), 
			ImageSourceType.Video => ((Component)this).GetComponent<VideoSource>(), 
			_ => throw new ArgumentException($"Unsupported source type: {imageSourceType}"), 
		};
	}

	private void DecideInferenceMode()
	{
		inferenceMode = _preferableInferenceMode;
	}

	private void OnApplicationQuit()
	{
		GpuManager.Shutdown();
		if (_isGlogInitialized)
		{
			Glog.Shutdown();
		}
		Protobuf.ResetLogHandler();
		Logger.SetLogger((IExtendedLogger)null);
	}
}
