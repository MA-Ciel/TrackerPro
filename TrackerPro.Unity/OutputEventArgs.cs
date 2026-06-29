using System;

namespace TrackerPro.Unity;

public class OutputEventArgs<TValue> : EventArgs
{
	public readonly TValue value;

	public OutputEventArgs(TValue value)
	{
		this.value = value;
	}
}
