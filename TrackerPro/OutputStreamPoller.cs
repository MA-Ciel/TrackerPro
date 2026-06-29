using System;

namespace TrackerPro;

public class OutputStreamPoller<T> : MpResourceHandle
{
	public OutputStreamPoller(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_OutputStreamPoller__delete(base.ptr);
	}

	public bool Next(Packet<T> packet)
	{
		UnsafeNativeMethods.mp_OutputStreamPoller__Next_Ppacket(base.mpPtr, packet.mpPtr, out var result).Assert();
		GC.KeepAlive(this);
		return result;
	}

	public void Reset()
	{
		UnsafeNativeMethods.mp_OutputStreamPoller__Reset(base.mpPtr).Assert();
	}

	public void SetMaxQueueSize(int queueSize)
	{
		UnsafeNativeMethods.mp_OutputStreamPoller__SetMaxQueueSize(base.mpPtr, queueSize).Assert();
	}

	public int QueueSize()
	{
		UnsafeNativeMethods.mp_OutputStreamPoller__QueueSize(base.mpPtr, out var queueSize).Assert();
		GC.KeepAlive(this);
		return queueSize;
	}
}
