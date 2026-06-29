using System;
using System.Collections;

namespace TrackerPro.Unity;

public static class AssetLoader
{
	private static ResourceManager _ResourceManager;

	public static void Provide(ResourceManager manager)
	{
		_ResourceManager = manager;
	}

	public static IEnumerator PrepareAssetAsync(string name, string uniqueKey, bool overwrite = false)
	{
		if (_ResourceManager == null)
		{
			throw new InvalidOperationException("ResourceManager is not provided");
		}
		return _ResourceManager.PrepareAssetAsync(name, uniqueKey, overwrite);
	}

	public static IEnumerator PrepareAssetAsync(string name, bool overwrite = false)
	{
		return PrepareAssetAsync(name, name, overwrite);
	}
}
