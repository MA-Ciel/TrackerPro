using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackedDetectionManagerCalculatorOptions : IMessage<TrackedDetectionManagerCalculatorOptions>, IMessage, IEquatable<TrackedDetectionManagerCalculatorOptions>, IDeepCloneable<TrackedDetectionManagerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TrackedDetectionManagerCalculatorOptions> Ext = new Extension<CalculatorOptions, TrackedDetectionManagerCalculatorOptions>(301970230, FieldCodec.ForMessage<TrackedDetectionManagerCalculatorOptions>(2415761842u, Parser));
	}

	private static readonly MessageParser<TrackedDetectionManagerCalculatorOptions> _parser = new MessageParser<TrackedDetectionManagerCalculatorOptions>((Func<TrackedDetectionManagerCalculatorOptions>)(() => new TrackedDetectionManagerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int TrackedDetectionManagerOptionsFieldNumber = 1;

	private TrackedDetectionManagerConfig trackedDetectionManagerOptions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackedDetectionManagerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TrackedDetectionManagerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerConfig TrackedDetectionManagerOptions
	{
		get
		{
			return trackedDetectionManagerOptions_;
		}
		set
		{
			trackedDetectionManagerOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerCalculatorOptions(TrackedDetectionManagerCalculatorOptions other)
		: this()
	{
		trackedDetectionManagerOptions_ = ((other.trackedDetectionManagerOptions_ != null) ? other.trackedDetectionManagerOptions_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerCalculatorOptions Clone()
	{
		return new TrackedDetectionManagerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackedDetectionManagerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackedDetectionManagerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TrackedDetectionManagerOptions, other.TrackedDetectionManagerOptions))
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
		if (trackedDetectionManagerOptions_ != null)
		{
			num ^= TrackedDetectionManagerOptions.GetHashCode();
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
		if (trackedDetectionManagerOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TrackedDetectionManagerOptions);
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
		if (trackedDetectionManagerOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackedDetectionManagerOptions);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackedDetectionManagerCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.trackedDetectionManagerOptions_ != null)
		{
			if (trackedDetectionManagerOptions_ == null)
			{
				TrackedDetectionManagerOptions = new TrackedDetectionManagerConfig();
			}
			TrackedDetectionManagerOptions.MergeFrom(other.TrackedDetectionManagerOptions);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (trackedDetectionManagerOptions_ == null)
			{
				TrackedDetectionManagerOptions = new TrackedDetectionManagerConfig();
			}
			((ParseContext)(ref input)).ReadMessage((IMessage)(object)TrackedDetectionManagerOptions);
		}
	}
}
