using System;

namespace TrackerPro.Unity;

[Serializable]
public enum RunningMode
{
	Async,
	NonBlockingSync,
	Sync
}
