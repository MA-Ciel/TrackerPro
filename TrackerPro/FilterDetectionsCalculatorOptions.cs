using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FilterDetectionsCalculatorOptions : IMessage<FilterDetectionsCalculatorOptions>, IMessage, IEquatable<FilterDetectionsCalculatorOptions>, IDeepCloneable<FilterDetectionsCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FilterDetectionsCalculatorOptions> Ext = new Extension<CalculatorOptions, FilterDetectionsCalculatorOptions>(395478132, FieldCodec.ForMessage<FilterDetectionsCalculatorOptions>(3163825058u, Parser));
	}

	private static readonly MessageParser<FilterDetectionsCalculatorOptions> _parser = new MessageParser<FilterDetectionsCalculatorOptions>((Func<FilterDetectionsCalculatorOptions>)(() => new FilterDetectionsCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MinScoreFieldNumber = 1;

	private static readonly float MinScoreDefaultValue = 0f;

	private float minScore_;

	public const int MinPixelSizeFieldNumber = 2;

	private static readonly float MinPixelSizeDefaultValue = 0f;

	private float minPixelSize_;

	public const int MaxPixelSizeFieldNumber = 3;

	private static readonly float MaxPixelSizeDefaultValue = 0f;

	private float maxPixelSize_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FilterDetectionsCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FilterDetectionsCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScore
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return minScore_;
			}
			return MinScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScore => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinPixelSize
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return minPixelSize_;
			}
			return MinPixelSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			minPixelSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinPixelSize => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxPixelSize
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return maxPixelSize_;
			}
			return MaxPixelSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			maxPixelSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxPixelSize => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FilterDetectionsCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FilterDetectionsCalculatorOptions(FilterDetectionsCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		minScore_ = other.minScore_;
		minPixelSize_ = other.minPixelSize_;
		maxPixelSize_ = other.maxPixelSize_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FilterDetectionsCalculatorOptions Clone()
	{
		return new FilterDetectionsCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScore()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinPixelSize()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxPixelSize()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FilterDetectionsCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FilterDetectionsCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScore, other.MinScore))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinPixelSize, other.MinPixelSize))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxPixelSize, other.MaxPixelSize))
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
		if (HasMinScore)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScore);
		}
		if (HasMinPixelSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinPixelSize);
		}
		if (HasMaxPixelSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxPixelSize);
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
		if (HasMinScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(MinScore);
		}
		if (HasMinPixelSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(MinPixelSize);
		}
		if (HasMaxPixelSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(MaxPixelSize);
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
		if (HasMinScore)
		{
			num += 5;
		}
		if (HasMinPixelSize)
		{
			num += 5;
		}
		if (HasMaxPixelSize)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FilterDetectionsCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMinScore)
			{
				MinScore = other.MinScore;
			}
			if (other.HasMinPixelSize)
			{
				MinPixelSize = other.MinPixelSize;
			}
			if (other.HasMaxPixelSize)
			{
				MaxPixelSize = other.MaxPixelSize;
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
				MinScore = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				MinPixelSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				MaxPixelSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
