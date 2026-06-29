using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RectToRenderScaleCalculatorOptions : IMessage<RectToRenderScaleCalculatorOptions>, IMessage, IEquatable<RectToRenderScaleCalculatorOptions>, IDeepCloneable<RectToRenderScaleCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, RectToRenderScaleCalculatorOptions> Ext = new Extension<CalculatorOptions, RectToRenderScaleCalculatorOptions>(299463409, FieldCodec.ForMessage<RectToRenderScaleCalculatorOptions>(2395707274u, Parser));
	}

	private static readonly MessageParser<RectToRenderScaleCalculatorOptions> _parser = new MessageParser<RectToRenderScaleCalculatorOptions>((Func<RectToRenderScaleCalculatorOptions>)(() => new RectToRenderScaleCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MultiplierFieldNumber = 1;

	private static readonly float MultiplierDefaultValue = 0.01f;

	private float multiplier_;

	public const int ProcessTimestampBoundsFieldNumber = 2;

	private static readonly bool ProcessTimestampBoundsDefaultValue = false;

	private bool processTimestampBounds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RectToRenderScaleCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RectToRenderScaleCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Multiplier
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return multiplier_;
			}
			return MultiplierDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			multiplier_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMultiplier => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ProcessTimestampBounds
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return processTimestampBounds_;
			}
			return ProcessTimestampBoundsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			processTimestampBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProcessTimestampBounds => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectToRenderScaleCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectToRenderScaleCalculatorOptions(RectToRenderScaleCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		multiplier_ = other.multiplier_;
		processTimestampBounds_ = other.processTimestampBounds_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectToRenderScaleCalculatorOptions Clone()
	{
		return new RectToRenderScaleCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMultiplier()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProcessTimestampBounds()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RectToRenderScaleCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RectToRenderScaleCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Multiplier, other.Multiplier))
		{
			return false;
		}
		if (ProcessTimestampBounds != other.ProcessTimestampBounds)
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
		if (HasMultiplier)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Multiplier);
		}
		if (HasProcessTimestampBounds)
		{
			num ^= ProcessTimestampBounds.GetHashCode();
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
		if (HasMultiplier)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(Multiplier);
		}
		if (HasProcessTimestampBounds)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(ProcessTimestampBounds);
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
		if (HasMultiplier)
		{
			num += 5;
		}
		if (HasProcessTimestampBounds)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RectToRenderScaleCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMultiplier)
			{
				Multiplier = other.Multiplier;
			}
			if (other.HasProcessTimestampBounds)
			{
				ProcessTimestampBounds = other.ProcessTimestampBounds;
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
			case 13u:
				Multiplier = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 16u:
				ProcessTimestampBounds = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
