namespace TrackerPro.Unity;

public static class RunningModeExtension
{
	public static bool IsSynchronous(this RunningMode runningMode)
	{
		if (runningMode != RunningMode.Sync)
		{
			return runningMode == RunningMode.NonBlockingSync;
		}
		return true;
	}
}
