using System;
using System.Threading;
using AOT;

namespace TrackerPro.Unity;

public class OutputStream<TPacket, TValue> where TPacket : Packet<TValue>, new()
{
	private static int _Counter = 0;

	private static readonly GlobalInstanceTable<int, OutputStream<TPacket, TValue>> _InstanceTable = new GlobalInstanceTable<int, OutputStream<TPacket, TValue>>(20);

	protected readonly CalculatorGraph calculatorGraph;

	private readonly int _id;

	public readonly string streamName;

	public readonly string presenceStreamName;

	public readonly bool observeTimestampBounds;

	private OutputStreamPoller<TValue> _poller;

	private TPacket _outputPacket;

	private OutputStreamPoller<bool> _presencePoller;

	private BoolPacket _presencePacket;

	private long _lastTimestampMicrosec;

	private long _timeoutMicrosec;

	private TPacket _referencePacket;

	public long timeoutMicrosec
	{
		get
		{
			return _timeoutMicrosec;
		}
		set
		{
			_timeoutMicrosec = Math.Max(0L, value);
		}
	}

	protected TPacket referencePacket
	{
		get
		{
			if (_referencePacket == null)
			{
				_referencePacket = Packet<TValue>.Create<TPacket>(IntPtr.Zero, isOwner: false);
			}
			return _referencePacket;
		}
	}

	protected bool canTestPresence => presenceStreamName != null;

	protected event EventHandler<OutputEventArgs<TValue>> OnReceived;

	public OutputStream(CalculatorGraph calculatorGraph, string streamName, bool observeTimestampBounds = true, long timeoutMicrosec = 0L)
	{
		_id = Interlocked.Increment(ref _Counter);
		this.calculatorGraph = calculatorGraph;
		this.streamName = streamName;
		this.observeTimestampBounds = observeTimestampBounds;
		this.timeoutMicrosec = timeoutMicrosec;
		_InstanceTable.Add(_id, this);
	}

	public OutputStream(CalculatorGraph calculatorGraph, string streamName, string presenceStreamName, long timeoutMicrosec = 0L)
		: this(calculatorGraph, streamName, observeTimestampBounds: false, timeoutMicrosec)
	{
		this.presenceStreamName = presenceStreamName;
	}

	public Status StartPolling()
	{
		_outputPacket = new TPacket();
		StatusOrPoller<TValue> statusOrPoller = calculatorGraph.AddOutputStreamPoller<TValue>(streamName, observeTimestampBounds);
		Status status = statusOrPoller.status;
		if (status.Ok())
		{
			_poller = statusOrPoller.Value();
		}
		if (presenceStreamName == null)
		{
			return status;
		}
		_presencePacket = new BoolPacket();
		StatusOrPoller<bool> statusOrPoller2 = calculatorGraph.AddOutputStreamPoller<bool>(presenceStreamName);
		status = statusOrPoller2.status;
		if (status.Ok())
		{
			_presencePoller = statusOrPoller2.Value();
		}
		return status;
	}

	public void AddListener(EventHandler<OutputEventArgs<TValue>> callback)
	{
		if (this.OnReceived == null)
		{
			calculatorGraph.ObserveOutputStream(streamName, _id, InvokeIfOutputStreamFound, observeTimestampBounds).AssertOk();
		}
		OnReceived += callback;
	}

	public void RemoveListener(EventHandler<OutputEventArgs<TValue>> eventHandler)
	{
		OnReceived -= eventHandler;
	}

	public void RemoveAllListeners()
	{
		this.OnReceived = null;
	}

	public void Close()
	{
		RemoveAllListeners();
		_poller?.Dispose();
		_poller = null;
		_outputPacket?.Dispose();
		_outputPacket = null;
		_presencePoller?.Dispose();
		_presencePoller = null;
		_presencePacket?.Dispose();
		_presencePacket = null;
		_referencePacket?.Dispose();
		_referencePacket = null;
	}

	public bool TryGetNext(out TValue value, long timestampThreshold, bool allowBlock = true)
	{
		long num = long.MinValue;
		while (num < timestampThreshold)
		{
			if (!CanCallNext(allowBlock) || !Next())
			{
				value = default(TValue);
				return false;
			}
			using Timestamp timestamp = _outputPacket.Timestamp();
			num = timestamp.Microseconds();
		}
		if (_outputPacket.IsEmpty())
		{
			value = default(TValue);
			return false;
		}
		_lastTimestampMicrosec = num;
		value = _outputPacket.Get();
		return true;
	}

	public bool TryGetNext(out TValue value, bool allowBlock = true)
	{
		return TryGetNext(out value, 0L, allowBlock);
	}

	public bool TryConsumeNext(out TValue value, long timestampThreshold, bool allowBlock = true)
	{
		long num = 0L;
		while (num <= timestampThreshold)
		{
			if (!CanCallNext(allowBlock) || !Next())
			{
				value = default(TValue);
				return true;
			}
			using Timestamp timestamp = _outputPacket.Timestamp();
			num = timestamp.Microseconds();
		}
		if (_outputPacket.IsEmpty())
		{
			value = default(TValue);
			return false;
		}
		_lastTimestampMicrosec = num;
		StatusOr<TValue> statusOr = _outputPacket.Consume();
		value = statusOr.ValueOr();
		return true;
	}

	public bool TryConsumeNext(out TValue value, bool allowBlock = true)
	{
		return TryConsumeNext(out value, 0L, allowBlock);
	}

	public bool ResetTimestampIfTimedOut(long timestampMicrosec, long timeoutMicrosec)
	{
		if (timestampMicrosec - _lastTimestampMicrosec <= timeoutMicrosec)
		{
			return false;
		}
		_lastTimestampMicrosec = timestampMicrosec;
		return true;
	}

	protected bool CanCallNext(bool allowBlock)
	{
		if (_poller == null)
		{
			return false;
		}
		if (canTestPresence)
		{
			if (!allowBlock && _presencePoller.QueueSize() <= 0)
			{
				return false;
			}
			if (!NextPresence() || !_presencePacket.Get())
			{
				return false;
			}
		}
		else if (!allowBlock)
		{
			return false;
		}
		return true;
	}

	protected bool NextPresence()
	{
		return Next(_presencePoller, _presencePacket, presenceStreamName);
	}

	protected bool Next()
	{
		return Next(_poller, _outputPacket, streamName);
	}

	protected static bool Next<T>(OutputStreamPoller<T> poller, Packet<T> packet, string stream)
	{
		if (!poller.Next(packet))
		{
			return false;
		}
		return true;
	}

	protected bool TryGetPacketValue(Packet<TValue> packet, out TValue value, long timeoutMicrosec = 0L)
	{
		using Timestamp timestamp = packet.Timestamp();
		long num = timestamp.Microseconds();
		if (!packet.IsEmpty())
		{
			_lastTimestampMicrosec = num;
			value = packet.Get();
			return true;
		}
		value = default(TValue);
		bool num2 = num - _lastTimestampMicrosec >= timeoutMicrosec;
		if (num2)
		{
			_lastTimestampMicrosec = num;
		}
		return num2;
	}

	protected bool TryConsumePacketValue(Packet<TValue> packet, out TValue value, long timeoutMicrosec = 0L)
	{
		using Timestamp timestamp = packet.Timestamp();
		long num = timestamp.Microseconds();
		if (!packet.IsEmpty())
		{
			_lastTimestampMicrosec = num;
			StatusOr<TValue> statusOr = packet.Consume();
			value = statusOr.ValueOr();
			return true;
		}
		value = default(TValue);
		bool num2 = num - _lastTimestampMicrosec >= timeoutMicrosec;
		if (num2)
		{
			_lastTimestampMicrosec = num;
		}
		return num2;
	}

	[MonoPInvokeCallback(typeof(CalculatorGraph.NativePacketCallback))]
	protected static Status.StatusArgs InvokeIfOutputStreamFound(IntPtr graphPtr, int streamId, IntPtr packetPtr)
	{
		try
		{
			if (!_InstanceTable.TryGetValue(streamId, out OutputStream<TPacket, TValue> value))
			{
				return Status.StatusArgs.NotFound($"OutputStream with id {streamId} is not found, maybe already GCed");
			}
			if (value.calculatorGraph.mpPtr != graphPtr)
			{
				return Status.StatusArgs.InvalidArgument("OutputStream is found, but is not linked to the specified CalclatorGraph");
			}
			value.referencePacket.SwitchNativePtr(packetPtr);
			if (value.TryGetPacketValue(value.referencePacket, out var value2, value.timeoutMicrosec))
			{
				value.OnReceived?.Invoke(value, new OutputEventArgs<TValue>(value2));
			}
			value.referencePacket.ReleaseMpResource();
			return Status.StatusArgs.Ok();
		}
		catch (Exception ex)
		{
			return Status.StatusArgs.Internal(ex.ToString());
		}
	}
}
