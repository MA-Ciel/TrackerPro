using System.Collections;
using System.IO;
using UnityEngine;

namespace TrackerPro.Unity;

public class AssetBundleResourceManager : ResourceManager
{
	private static readonly string _TAG = "AssetBundleResourceManager";

	private static string _AssetBundlePath;

	private static string _CachePathRoot;

	private AssetBundleCreateRequest _assetBundleReq;

	private AssetBundle assetBundle
	{
		get
		{
			AssetBundleCreateRequest assetBundleReq = _assetBundleReq;
			if (assetBundleReq == null)
			{
				return null;
			}
			return assetBundleReq.assetBundle;
		}
	}

	public AssetBundleResourceManager(string assetBundleName, string cachePath = "Cache")
		: base(PathToResourceAsFile, GetResourceContents)
	{
		_AssetBundlePath = Path.Combine(Application.streamingAssetsPath, assetBundleName);
		_CachePathRoot = Path.Combine(Application.persistentDataPath, cachePath);
	}

	public override bool IsPrepared(string name)
	{
		return File.Exists(GetCachePathFor(name));
	}

	public void ClearAllCacheFiles()
	{
		if (Directory.Exists(_CachePathRoot))
		{
			Directory.Delete(_CachePathRoot, recursive: true);
		}
	}

	public IEnumerator LoadAssetBundleAsync()
	{
		if (!((Object)(object)assetBundle != (Object)null))
		{
			_assetBundleReq = AssetBundle.LoadFromFileAsync(_AssetBundlePath);
			yield return _assetBundleReq;
			if ((Object)(object)_assetBundleReq.assetBundle == (Object)null)
			{
				throw new IOException("Failed to load " + _AssetBundlePath);
			}
		}
	}

	public override IEnumerator PrepareAssetAsync(string name, string uniqueKey, bool overwrite = true)
	{
		string destFilePath = GetCachePathFor(uniqueKey);
		if (!File.Exists(destFilePath) || overwrite)
		{
			if ((Object)(object)assetBundle == (Object)null)
			{
				yield return LoadAssetBundleAsync();
			}
			AssetBundleRequest assetLoadReq = assetBundle.LoadAssetAsync<TextAsset>(name);
			yield return assetLoadReq;
			if (assetLoadReq.asset == (Object)null)
			{
				throw new IOException("Failed to load " + name + " from " + ((Object)assetBundle).name);
			}
			if (!Directory.Exists(_CachePathRoot))
			{
				Directory.CreateDirectory(_CachePathRoot);
			}
			Object asset = assetLoadReq.asset;
			byte[] bytes = ((TextAsset)((asset is TextAsset) ? asset : null)).bytes;
			File.WriteAllBytes(destFilePath, bytes);
		}
	}

	protected static string PathToResourceAsFile(string assetPath)
	{
		return GetCachePathFor(ResourceManager.GetAssetNameFromPath(assetPath));
	}

	protected static byte[] GetResourceContents(string path)
	{
		return File.ReadAllBytes(PathToResourceAsFile(path));
	}

	private static string GetCachePathFor(string assetName)
	{
		return Path.Combine(_CachePathRoot, assetName);
	}
}
