using UnityEngine;

namespace TrackerPro.Unity;

public static class ImageSourceProvider
{
	private static ImageSource _ImageSource;

	public static ImageSource ImageSource
	{
		get
		{
			return _ImageSource;
		}
		set
		{
			if ((Object)(object)value != (Object)null && !((Behaviour)value).enabled)
			{
				((Behaviour)value).enabled = true;
			}
			_ImageSource = value;
		}
	}

	public static ImageSourceType CurrentSourceType
	{
		get
		{
			if (_ImageSource is WebCamSource)
			{
				return ImageSourceType.WebCamera;
			}
			if (_ImageSource is StaticImageSource)
			{
				return ImageSourceType.Image;
			}
			if (_ImageSource is VideoSource)
			{
				return ImageSourceType.Video;
			}
			return ImageSourceType.Unknown;
		}
	}
}
