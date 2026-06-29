using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GraphProfileCalculatorOptions : IMessage<GraphProfileCalculatorOptions>, IMessage, IEquatable<GraphProfileCalculatorOptions>, IDeepCloneable<GraphProfileCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, GraphProfileCalculatorOptions> Ext = new Extension<CalculatorOptions, GraphProfileCalculatorOptions>(367481815, FieldCodec.ForMessage<GraphProfileCalculatorOptions>(2939854522u, Parser));
	}

	private static readonly MessageParser<GraphProfileCalculatorOptions> _parser = new MessageParser<GraphProfileCalculatorOptions>((Func<GraphProfileCalculatorOptions>)(() => new GraphProfileCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ProfileIntervalFieldNumber = 1;

	private static readonly long ProfileIntervalDefaultValue = 1000000L;

	private long profileInterval_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GraphProfileCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GraphProfileCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ProfileInterval
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return profileInterval_;
			}
			return ProfileIntervalDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			profileInterval_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProfileInterval => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphProfileCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphProfileCalculatorOptions(GraphProfileCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		profileInterval_ = other.profileInterval_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphProfileCalculatorOptions Clone()
	{
		return new GraphProfileCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProfileInterval()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GraphProfileCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GraphProfileCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ProfileInterval != other.ProfileInterval)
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
		if (HasProfileInterval)
		{
			num ^= ProfileInterval.GetHashCode();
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
		if (HasProfileInterval)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(ProfileInterval);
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
		if (HasProfileInterval)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProfileInterval);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GraphProfileCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasProfileInterval)
			{
				ProfileInterval = other.ProfileInterval;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ProfileInterval = ((ParseContext)(ref input)).ReadInt64();
			}
		}
	}
}
