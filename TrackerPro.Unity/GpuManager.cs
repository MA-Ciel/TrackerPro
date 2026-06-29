using System;
using System.Collections;
using UnityEngine;

namespace TrackerPro.Unity;

public static class GpuManager
{
	private delegate void PluginCallback(int eventId);

	private const string _TAG = "GpuManager";

	private static readonly object _SetupLock = new object();

	private static IntPtr _CurrentContext = IntPtr.Zero;

	private static bool _IsContextInitialized = false;

	public static GpuResources GpuResources { get; private set; }

	public static GlCalculatorHelper GlCalculatorHelper { get; private set; }

	public static bool IsInitialized { get; private set; }

	public static IEnumerator Initialize()
	{
		lock (_SetupLock)
		{
			if (IsInitialized)
			{
				yield break;
			}
			_IsContextInitialized = true;
			int count = 100;
			yield return (object)new WaitUntil((Func<bool>)(() => --count < 0 || _IsContextInitialized));
			if (!_IsContextInitialized)
			{
				yield break;
			}
			try
			{
				StatusOrGpuResources statusOrGpuResources = TrackerPro.GpuResources.Create(_CurrentContext);
				statusOrGpuResources.status.AssertOk();
				GpuResources = statusOrGpuResources.Value();
				GlCalculatorHelper = new GlCalculatorHelper();
				GlCalculatorHelper.InitializeForTest(GpuResources);
				IsInitialized = true;
			}
			catch (EntryPointNotFoundException)
			{
			}
			catch (Exception)
			{
			}
		}
	}

	public static void Shutdown()
	{
		if (GpuResources != null)
		{
			GpuResources.Dispose();
			GpuResources = null;
		}
		if (GlCalculatorHelper != null)
		{
			GlCalculatorHelper.Dispose();
			GlCalculatorHelper = null;
		}
		IsInitialized = false;
	}
}
