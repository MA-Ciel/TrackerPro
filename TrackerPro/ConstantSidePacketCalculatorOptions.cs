using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ConstantSidePacketCalculatorOptions : IMessage<ConstantSidePacketCalculatorOptions>, IMessage, IEquatable<ConstantSidePacketCalculatorOptions>, IDeepCloneable<ConstantSidePacketCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class ConstantSidePacket : IMessage<ConstantSidePacket>, IMessage, IEquatable<ConstantSidePacket>, IDeepCloneable<ConstantSidePacket>, IBufferMessage
		{
			public enum ValueOneofCase
			{
				None = 0,
				IntValue = 1,
				FloatValue = 2,
				BoolValue = 3,
				StringValue = 4,
				Uint64Value = 5,
				ClassificationListValue = 6,
				LandmarkListValue = 7,
				DoubleValue = 9,
				TimeSeriesHeaderValue = 10
			}

			private static readonly MessageParser<ConstantSidePacket> _parser = new MessageParser<ConstantSidePacket>((Func<ConstantSidePacket>)(() => new ConstantSidePacket()));

			private UnknownFieldSet _unknownFields;

			public const int IntValueFieldNumber = 1;

			public const int FloatValueFieldNumber = 2;

			public const int BoolValueFieldNumber = 3;

			public const int StringValueFieldNumber = 4;

			public const int Uint64ValueFieldNumber = 5;

			public const int ClassificationListValueFieldNumber = 6;

			public const int LandmarkListValueFieldNumber = 7;

			public const int DoubleValueFieldNumber = 9;

			public const int TimeSeriesHeaderValueFieldNumber = 10;

			private object value_;

			private ValueOneofCase valueCase_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ConstantSidePacket> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ConstantSidePacketCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int IntValue
			{
				get
				{
					if (!HasIntValue)
					{
						return 0;
					}
					return (int)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ValueOneofCase.IntValue;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasIntValue => valueCase_ == ValueOneofCase.IntValue;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FloatValue
			{
				get
				{
					if (!HasFloatValue)
					{
						return 0f;
					}
					return (float)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ValueOneofCase.FloatValue;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFloatValue => valueCase_ == ValueOneofCase.FloatValue;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool BoolValue
			{
				get
				{
					if (!HasBoolValue)
					{
						return false;
					}
					return (bool)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ValueOneofCase.BoolValue;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBoolValue => valueCase_ == ValueOneofCase.BoolValue;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string StringValue
			{
				get
				{
					if (!HasStringValue)
					{
						return "";
					}
					return (string)value_;
				}
				set
				{
					value_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
					valueCase_ = ValueOneofCase.StringValue;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStringValue => valueCase_ == ValueOneofCase.StringValue;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong Uint64Value
			{
				get
				{
					if (!HasUint64Value)
					{
						return 0uL;
					}
					return (ulong)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ValueOneofCase.Uint64Value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUint64Value => valueCase_ == ValueOneofCase.Uint64Value;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ClassificationList ClassificationListValue
			{
				get
				{
					if (valueCase_ != ValueOneofCase.ClassificationListValue)
					{
						return null;
					}
					return (ClassificationList)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ((value != null) ? ValueOneofCase.ClassificationListValue : ValueOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LandmarkList LandmarkListValue
			{
				get
				{
					if (valueCase_ != ValueOneofCase.LandmarkListValue)
					{
						return null;
					}
					return (LandmarkList)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ((value != null) ? ValueOneofCase.LandmarkListValue : ValueOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double DoubleValue
			{
				get
				{
					if (!HasDoubleValue)
					{
						return 0.0;
					}
					return (double)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ValueOneofCase.DoubleValue;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDoubleValue => valueCase_ == ValueOneofCase.DoubleValue;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TimeSeriesHeader TimeSeriesHeaderValue
			{
				get
				{
					if (valueCase_ != ValueOneofCase.TimeSeriesHeaderValue)
					{
						return null;
					}
					return (TimeSeriesHeader)value_;
				}
				set
				{
					value_ = value;
					valueCase_ = ((value != null) ? ValueOneofCase.TimeSeriesHeaderValue : ValueOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ValueOneofCase ValueCase => valueCase_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ConstantSidePacket()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ConstantSidePacket(ConstantSidePacket other)
				: this()
			{
				switch (other.ValueCase)
				{
				case ValueOneofCase.IntValue:
					IntValue = other.IntValue;
					break;
				case ValueOneofCase.FloatValue:
					FloatValue = other.FloatValue;
					break;
				case ValueOneofCase.BoolValue:
					BoolValue = other.BoolValue;
					break;
				case ValueOneofCase.StringValue:
					StringValue = other.StringValue;
					break;
				case ValueOneofCase.Uint64Value:
					Uint64Value = other.Uint64Value;
					break;
				case ValueOneofCase.ClassificationListValue:
					ClassificationListValue = other.ClassificationListValue.Clone();
					break;
				case ValueOneofCase.LandmarkListValue:
					LandmarkListValue = other.LandmarkListValue.Clone();
					break;
				case ValueOneofCase.DoubleValue:
					DoubleValue = other.DoubleValue;
					break;
				case ValueOneofCase.TimeSeriesHeaderValue:
					TimeSeriesHeaderValue = other.TimeSeriesHeaderValue.Clone();
					break;
				}
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ConstantSidePacket Clone()
			{
				return new ConstantSidePacket(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearIntValue()
			{
				if (HasIntValue)
				{
					ClearValue();
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFloatValue()
			{
				if (HasFloatValue)
				{
					ClearValue();
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBoolValue()
			{
				if (HasBoolValue)
				{
					ClearValue();
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStringValue()
			{
				if (HasStringValue)
				{
					ClearValue();
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUint64Value()
			{
				if (HasUint64Value)
				{
					ClearValue();
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDoubleValue()
			{
				if (HasDoubleValue)
				{
					ClearValue();
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearValue()
			{
				valueCase_ = ValueOneofCase.None;
				value_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as ConstantSidePacket);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ConstantSidePacket other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (IntValue != other.IntValue)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FloatValue, other.FloatValue))
				{
					return false;
				}
				if (BoolValue != other.BoolValue)
				{
					return false;
				}
				if (StringValue != other.StringValue)
				{
					return false;
				}
				if (Uint64Value != other.Uint64Value)
				{
					return false;
				}
				if (!object.Equals(ClassificationListValue, other.ClassificationListValue))
				{
					return false;
				}
				if (!object.Equals(LandmarkListValue, other.LandmarkListValue))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(DoubleValue, other.DoubleValue))
				{
					return false;
				}
				if (!object.Equals(TimeSeriesHeaderValue, other.TimeSeriesHeaderValue))
				{
					return false;
				}
				if (ValueCase != other.ValueCase)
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
				if (HasIntValue)
				{
					num ^= IntValue.GetHashCode();
				}
				if (HasFloatValue)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FloatValue);
				}
				if (HasBoolValue)
				{
					num ^= BoolValue.GetHashCode();
				}
				if (HasStringValue)
				{
					num ^= StringValue.GetHashCode();
				}
				if (HasUint64Value)
				{
					num ^= Uint64Value.GetHashCode();
				}
				if (valueCase_ == ValueOneofCase.ClassificationListValue)
				{
					num ^= ClassificationListValue.GetHashCode();
				}
				if (valueCase_ == ValueOneofCase.LandmarkListValue)
				{
					num ^= LandmarkListValue.GetHashCode();
				}
				if (HasDoubleValue)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(DoubleValue);
				}
				if (valueCase_ == ValueOneofCase.TimeSeriesHeaderValue)
				{
					num ^= TimeSeriesHeaderValue.GetHashCode();
				}
				num ^= (int)valueCase_;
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
				if (HasIntValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(IntValue);
				}
				if (HasFloatValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(FloatValue);
				}
				if (HasBoolValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteBool(BoolValue);
				}
				if (HasStringValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)34);
					((WriteContext)(ref output)).WriteString(StringValue);
				}
				if (HasUint64Value)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteUInt64(Uint64Value);
				}
				if (valueCase_ == ValueOneofCase.ClassificationListValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)50);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)ClassificationListValue);
				}
				if (valueCase_ == ValueOneofCase.LandmarkListValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)58);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)LandmarkListValue);
				}
				if (HasDoubleValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)73);
					((WriteContext)(ref output)).WriteDouble(DoubleValue);
				}
				if (valueCase_ == ValueOneofCase.TimeSeriesHeaderValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)82);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)TimeSeriesHeaderValue);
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
				if (HasIntValue)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(IntValue);
				}
				if (HasFloatValue)
				{
					num += 5;
				}
				if (HasBoolValue)
				{
					num += 2;
				}
				if (HasStringValue)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(StringValue);
				}
				if (HasUint64Value)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(Uint64Value);
				}
				if (valueCase_ == ValueOneofCase.ClassificationListValue)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClassificationListValue);
				}
				if (valueCase_ == ValueOneofCase.LandmarkListValue)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LandmarkListValue);
				}
				if (HasDoubleValue)
				{
					num += 9;
				}
				if (valueCase_ == ValueOneofCase.TimeSeriesHeaderValue)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimeSeriesHeaderValue);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ConstantSidePacket other)
			{
				if (other == null)
				{
					return;
				}
				switch (other.ValueCase)
				{
				case ValueOneofCase.IntValue:
					IntValue = other.IntValue;
					break;
				case ValueOneofCase.FloatValue:
					FloatValue = other.FloatValue;
					break;
				case ValueOneofCase.BoolValue:
					BoolValue = other.BoolValue;
					break;
				case ValueOneofCase.StringValue:
					StringValue = other.StringValue;
					break;
				case ValueOneofCase.Uint64Value:
					Uint64Value = other.Uint64Value;
					break;
				case ValueOneofCase.ClassificationListValue:
					if (ClassificationListValue == null)
					{
						ClassificationListValue = new ClassificationList();
					}
					ClassificationListValue.MergeFrom(other.ClassificationListValue);
					break;
				case ValueOneofCase.LandmarkListValue:
					if (LandmarkListValue == null)
					{
						LandmarkListValue = new LandmarkList();
					}
					LandmarkListValue.MergeFrom(other.LandmarkListValue);
					break;
				case ValueOneofCase.DoubleValue:
					DoubleValue = other.DoubleValue;
					break;
				case ValueOneofCase.TimeSeriesHeaderValue:
					if (TimeSeriesHeaderValue == null)
					{
						TimeSeriesHeaderValue = new TimeSeriesHeader();
					}
					TimeSeriesHeaderValue.MergeFrom(other.TimeSeriesHeaderValue);
					break;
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
					switch (num)
					{
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 8u:
						IntValue = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						FloatValue = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 24u:
						BoolValue = ((ParseContext)(ref input)).ReadBool();
						break;
					case 34u:
						StringValue = ((ParseContext)(ref input)).ReadString();
						break;
					case 40u:
						Uint64Value = ((ParseContext)(ref input)).ReadUInt64();
						break;
					case 50u:
					{
						ClassificationList classificationList = new ClassificationList();
						if (valueCase_ == ValueOneofCase.ClassificationListValue)
						{
							classificationList.MergeFrom(ClassificationListValue);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)classificationList);
						ClassificationListValue = classificationList;
						break;
					}
					case 58u:
					{
						LandmarkList landmarkList = new LandmarkList();
						if (valueCase_ == ValueOneofCase.LandmarkListValue)
						{
							landmarkList.MergeFrom(LandmarkListValue);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)landmarkList);
						LandmarkListValue = landmarkList;
						break;
					}
					case 73u:
						DoubleValue = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 82u:
					{
						TimeSeriesHeader timeSeriesHeader = new TimeSeriesHeader();
						if (valueCase_ == ValueOneofCase.TimeSeriesHeaderValue)
						{
							timeSeriesHeader.MergeFrom(TimeSeriesHeaderValue);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)timeSeriesHeader);
						TimeSeriesHeaderValue = timeSeriesHeader;
						break;
					}
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, ConstantSidePacketCalculatorOptions> Ext = new Extension<CalculatorOptions, ConstantSidePacketCalculatorOptions>(291214597, FieldCodec.ForMessage<ConstantSidePacketCalculatorOptions>(2329716778u, Parser));
	}

	private static readonly MessageParser<ConstantSidePacketCalculatorOptions> _parser = new MessageParser<ConstantSidePacketCalculatorOptions>((Func<ConstantSidePacketCalculatorOptions>)(() => new ConstantSidePacketCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int PacketFieldNumber = 1;

	private static readonly FieldCodec<Types.ConstantSidePacket> _repeated_packet_codec = FieldCodec.ForMessage<Types.ConstantSidePacket>(10u, Types.ConstantSidePacket.Parser);

	private readonly RepeatedField<Types.ConstantSidePacket> packet_ = new RepeatedField<Types.ConstantSidePacket>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConstantSidePacketCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ConstantSidePacketCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.ConstantSidePacket> Packet => packet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConstantSidePacketCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConstantSidePacketCalculatorOptions(ConstantSidePacketCalculatorOptions other)
		: this()
	{
		packet_ = other.packet_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConstantSidePacketCalculatorOptions Clone()
	{
		return new ConstantSidePacketCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConstantSidePacketCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConstantSidePacketCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!packet_.Equals(other.packet_))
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
		num ^= ((object)packet_).GetHashCode();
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
		packet_.WriteTo(ref output, _repeated_packet_codec);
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
		num += packet_.CalculateSize(_repeated_packet_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConstantSidePacketCalculatorOptions other)
	{
		if (other != null)
		{
			packet_.Add((IEnumerable<Types.ConstantSidePacket>)other.packet_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				packet_.AddEntriesFrom(ref input, _repeated_packet_codec);
			}
		}
	}
}
