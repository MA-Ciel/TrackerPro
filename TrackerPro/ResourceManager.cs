using System;
using System.Collections;
using System.IO;
using AOT;
using UnityEngine;

namespace TrackerPro;

public abstract class ResourceManager
{
	public delegate string PathResolver(string path);

	internal delegate bool NativeResourceProvider(string path, IntPtr dest);

	public delegate byte[] ResourceProvider(string path);

	private static readonly object _InitLock = new object();

	private static ResourceManager _Instance;

	private readonly PathResolver _pathResolver;

	private readonly ResourceProvider _resourceProvider;

	public ResourceManager(PathResolver pathResolver, ResourceProvider resourceProvider)
	{
		lock (_InitLock)
		{
			_ = _Instance;
			_pathResolver = pathResolver;
			_resourceProvider = resourceProvider;
			SafeNativeMethods.mp__SetCustomGlobalPathResolver__P(PathToResourceAsFile);
			SafeNativeMethods.mp__SetCustomGlobalResourceProvider__P(GetResourceContents);
			_Instance = this;
		}
	}

	public abstract bool IsPrepared(string name);

	public abstract IEnumerator PrepareAssetAsync(string name, string uniqueKey, bool overwrite = true);

	public IEnumerator PrepareAssetAsync(string name, bool overwrite = true)
	{
		return PrepareAssetAsync(name, name, overwrite);
	}

	[MonoPInvokeCallback(typeof(PathResolver))]
	private static string PathToResourceAsFile(string assetPath)
	{
		try
		{
			return _Instance._pathResolver(assetPath);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			return "";
		}
	}

	[MonoPInvokeCallback(typeof(ResourceProvider))]
	private static bool GetResourceContents(string path, IntPtr dst)
	{
		try
		{
			using (StdString stdString = new StdString(_Instance._resourceProvider(path)))
			{
				stdString.Swap(new StdString(dst, isOwner: false));
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			return false;
		}
	}

	protected static string GetAssetNameFromPath(string assetPath)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assetPath);
		string extension = Path.GetExtension(assetPath);
		switch (extension)
		{
		case ".binarypb":
		case ".tflite":
			return fileNameWithoutExtension + ".bytes";
		case ".pbtxt":
			return fileNameWithoutExtension + ".txt";
		default:
			return fileNameWithoutExtension + extension;
		}
	}
}
