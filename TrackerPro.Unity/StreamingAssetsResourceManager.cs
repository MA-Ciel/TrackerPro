using System.Collections;
using System.IO;
using UnityEngine;

namespace TrackerPro.Unity;

public class StreamingAssetsResourceManager : ResourceManager
{
	private static readonly string _TAG = "StreamingAssetsResourceManager";

	private static string _RelativePath;

	private static string _AssetPathRoot;

	private static string _CachePathRoot;

	public StreamingAssetsResourceManager(string path)
		: base(PathToResourceAsFile, GetResourceContents)
	{
		_RelativePath = path;
		_AssetPathRoot = Path.Combine(Application.streamingAssetsPath, _RelativePath);
		_CachePathRoot = Path.Combine(Application.persistentDataPath, _RelativePath);
	}

	public StreamingAssetsResourceManager()
		: this("")
	{
	}

	public override bool IsPrepared(string name)
	{
		return File.Exists(GetCachePathFor(name));
	}

	public override IEnumerator PrepareAssetAsync(string name, string uniqueKey, bool overwrite = true)
	{
		string destFilePath = GetCachePathFor(uniqueKey);
		if (!File.Exists(destFilePath) || overwrite)
		{
			string sourceFilePath = GetCachePathFor(name);
			if (!File.Exists(sourceFilePath))
			{
				yield return CreateCacheFile(name);
			}
			if (!(sourceFilePath == destFilePath))
			{
				File.Copy(sourceFilePath, destFilePath, overwrite);
			}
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

	private IEnumerator CreateCacheFile(string assetName)
	{
		string cachePathFor = GetCachePathFor(assetName);
		if (File.Exists(cachePathFor))
		{
			yield break;
		}
		throw new FileNotFoundException(cachePathFor + " is not found");
	}

	private static string GetAssetPathFor(string assetName)
	{
		return Path.Combine(_AssetPathRoot, assetName);
	}

	private static string GetCachePathFor(string assetName)
	{
		string assetPathFor = GetAssetPathFor(assetName);
		if (!File.Exists(assetPathFor))
		{
			return Path.Combine(_CachePathRoot, assetName);
		}
		return assetPathFor;
	}
}
