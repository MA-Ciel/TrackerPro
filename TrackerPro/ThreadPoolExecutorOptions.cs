using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ThreadPoolExecutorOptions : IMessage<ThreadPoolExecutorOptions>, IMessage, IEquatable<ThreadPoolExecutorOptions>, IDeepCloneable<ThreadPoolExecutorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum ProcessorPerformance
		{
			[OriginalName("NORMAL")]
			Normal,
			[OriginalName("LOW")]
			Low,
			[OriginalName("HIGH")]
			High
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<MediaPipeOptions, ThreadPoolExecutorOptions> Ext = new Extension<MediaPipeOptions, ThreadPoolExecutorOptions>(157116819, FieldCodec.ForMessage<ThreadPoolExecutorOptions>(1256934554u, Parser));
	}

	private static readonly MessageParser<ThreadPoolExecutorOptions> _parser = new MessageParser<ThreadPoolExecutorOptions>((Func<ThreadPoolExecutorOptions>)(() => new ThreadPoolExecutorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumThreadsFieldNumber = 1;

	private static readonly int NumThreadsDefaultValue = 0;

	private int numThreads_;

	public const int StackSizeFieldNumber = 2;

	private static readonly int StackSizeDefaultValue = 0;

	private int stackSize_;

	public const int NicePriorityLevelFieldNumber = 3;

	private static readonly int NicePriorityLevelDefaultValue = 0;

	private int nicePriorityLevel_;

	public const int RequireProcessorPerformanceFieldNumber = 4;

	private static readonly Types.ProcessorPerformance RequireProcessorPerformanceDefaultValue = Types.ProcessorPerformance.Normal;

	private Types.ProcessorPerformance requireProcessorPerformance_;

	public const int ThreadNamePrefixFieldNumber = 5;

	private static readonly string ThreadNamePrefixDefaultValue = "";

	private string threadNamePrefix_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ThreadPoolExecutorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ThreadPoolExecutorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumThreads
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numThreads_;
			}
			return NumThreadsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numThreads_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumThreads => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StackSize
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return stackSize_;
			}
			return StackSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			stackSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStackSize => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NicePriorityLevel
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return nicePriorityLevel_;
			}
			return NicePriorityLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			nicePriorityLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNicePriorityLevel => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ProcessorPerformance RequireProcessorPerformance
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return requireProcessorPerformance_;
			}
			return RequireProcessorPerformanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			requireProcessorPerformance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRequireProcessorPerformance => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ThreadNamePrefix
	{
		get
		{
			return threadNamePrefix_ ?? ThreadNamePrefixDefaultValue;
		}
		set
		{
			threadNamePrefix_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThreadNamePrefix => threadNamePrefix_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThreadPoolExecutorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThreadPoolExecutorOptions(ThreadPoolExecutorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numThreads_ = other.numThreads_;
		stackSize_ = other.stackSize_;
		nicePriorityLevel_ = other.nicePriorityLevel_;
		requireProcessorPerformance_ = other.requireProcessorPerformance_;
		threadNamePrefix_ = other.threadNamePrefix_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThreadPoolExecutorOptions Clone()
	{
		return new ThreadPoolExecutorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumThreads()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStackSize()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNicePriorityLevel()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRequireProcessorPerformance()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThreadNamePrefix()
	{
		threadNamePrefix_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ThreadPoolExecutorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ThreadPoolExecutorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumThreads != other.NumThreads)
		{
			return false;
		}
		if (StackSize != other.StackSize)
		{
			return false;
		}
		if (NicePriorityLevel != other.NicePriorityLevel)
		{
			return false;
		}
		if (RequireProcessorPerformance != other.RequireProcessorPerformance)
		{
			return false;
		}
		if (ThreadNamePrefix != other.ThreadNamePrefix)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HasNumThreads)
		{
			num ^= NumThreads.GetHashCode();
		}
		if (HasStackSize)
		{
			num ^= StackSize.GetHashCode();
		}
		if (HasNicePriorityLevel)
		{
			num ^= NicePriorityLevel.GetHashCode();
		}
		if (HasRequireProcessorPerformance)
		{
			num ^= RequireProcessorPerformance.GetHashCode();
		}
		if (HasThreadNamePrefix)
		{
			num ^= ThreadNamePrefix.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasNumThreads)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(NumThreads);
		}
		if (HasStackSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(StackSize);
		}
		if (HasNicePriorityLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(NicePriorityLevel);
		}
		if (HasRequireProcessorPerformance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)RequireProcessorPerformance);
		}
		if (HasThreadNamePrefix)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteString(ThreadNamePrefix);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HasNumThreads)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumThreads);
		}
		if (HasStackSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StackSize);
		}
		if (HasNicePriorityLevel)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NicePriorityLevel);
		}
		if (HasRequireProcessorPerformance)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RequireProcessorPerformance);
		}
		if (HasThreadNamePrefix)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ThreadNamePrefix);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ThreadPoolExecutorOptions other)
	{
		if (other != null)
		{
			if (other.HasNumThreads)
			{
				NumThreads = other.NumThreads;
			}
			if (other.HasStackSize)
			{
				StackSize = other.StackSize;
			}
			if (other.HasNicePriorityLevel)
			{
				NicePriorityLevel = other.NicePriorityLevel;
			}
			if (other.HasRequireProcessorPerformance)
			{
				RequireProcessorPerformance = other.RequireProcessorPerformance;
			}
			if (other.HasThreadNamePrefix)
			{
				ThreadNamePrefix = other.ThreadNamePrefix;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = ((ParseContext)(ref input)).ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				NumThreads = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				StackSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				NicePriorityLevel = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				RequireProcessorPerformance = (Types.ProcessorPerformance)((ParseContext)(ref input)).ReadEnum();
				break;
			case 42u:
				ThreadNamePrefix = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
