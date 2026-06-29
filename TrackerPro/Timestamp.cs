using System;

namespace TrackerPro;

public class Timestamp : MpResourceHandle, IEquatable<Timestamp>
{
	public Timestamp(IntPtr ptr)
		: base(ptr)
	{
	}

	public Timestamp(long value)
	{
		UnsafeNativeMethods.mp_Timestamp__l(value, out var timestamp).Assert();
		base.ptr = timestamp;
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_Timestamp__delete(base.ptr);
	}

	public bool Equals(Timestamp other)
	{
		if (other != null)
		{
			return Microseconds() == other.Microseconds();
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		Timestamp timestamp = ((obj == null) ? null : (obj as Timestamp));
		if (timestamp != null)
		{
			return Equals(timestamp);
		}
		return false;
	}

	public static bool operator ==(Timestamp x, Timestamp y)
	{
		if ((object)x != null && (object)y != null)
		{
			return x.Equals(y);
		}
		return object.Equals(x, y);
	}

	public static bool operator !=(Timestamp x, Timestamp y)
	{
		if ((object)x != null && (object)y != null)
		{
			return !x.Equals(y);
		}
		return !object.Equals(x, y);
	}

	public override int GetHashCode()
	{
		return Microseconds().GetHashCode();
	}

	public long Value()
	{
		return SafeNativeMethods.mp_Timestamp__Value(base.mpPtr);
	}

	public double Seconds()
	{
		return SafeNativeMethods.mp_Timestamp__Seconds(base.mpPtr);
	}

	public long Microseconds()
	{
		return SafeNativeMethods.mp_Timestamp__Microseconds(base.mpPtr);
	}

	public bool IsSpecialValue()
	{
		return SafeNativeMethods.mp_Timestamp__IsSpecialValue(base.mpPtr);
	}

	public bool IsRangeValue()
	{
		return SafeNativeMethods.mp_Timestamp__IsRangeValue(base.mpPtr);
	}

	public bool IsAllowedInStream()
	{
		return SafeNativeMethods.mp_Timestamp__IsAllowedInStream(base.mpPtr);
	}

	public string DebugString()
	{
		return MarshalStringFromNative(UnsafeNativeMethods.mp_Timestamp__DebugString);
	}

	public Timestamp NextAllowedInStream()
	{
		UnsafeNativeMethods.mp_Timestamp__NextAllowedInStream(base.mpPtr, out var nextTimestamp).Assert();
		GC.KeepAlive(this);
		return new Timestamp(nextTimestamp);
	}

	public Timestamp PreviousAllowedInStream()
	{
		UnsafeNativeMethods.mp_Timestamp__PreviousAllowedInStream(base.mpPtr, out var prevTimestamp).Assert();
		GC.KeepAlive(this);
		return new Timestamp(prevTimestamp);
	}

	public static Timestamp FromSeconds(double seconds)
	{
		UnsafeNativeMethods.mp_Timestamp_FromSeconds__d(seconds, out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp Unset()
	{
		UnsafeNativeMethods.mp_Timestamp_Unset(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp Unstarted()
	{
		UnsafeNativeMethods.mp_Timestamp_Unstarted(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp PreStream()
	{
		UnsafeNativeMethods.mp_Timestamp_PreStream(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp Min()
	{
		UnsafeNativeMethods.mp_Timestamp_Min(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp Max()
	{
		UnsafeNativeMethods.mp_Timestamp_Max(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp PostStream()
	{
		UnsafeNativeMethods.mp_Timestamp_PostStream(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp OneOverPostStream()
	{
		UnsafeNativeMethods.mp_Timestamp_OneOverPostStream(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}

	public static Timestamp Done()
	{
		UnsafeNativeMethods.mp_Timestamp_Done(out var timestamp).Assert();
		return new Timestamp(timestamp);
	}
}
