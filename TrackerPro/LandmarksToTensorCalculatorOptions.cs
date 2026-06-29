using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LandmarksToTensorCalculatorOptions : IMessage<LandmarksToTensorCalculatorOptions>, IMessage, IEquatable<LandmarksToTensorCalculatorOptions>, IDeepCloneable<LandmarksToTensorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Attribute
		{
			[OriginalName("X")]
			X,
			[OriginalName("Y")]
			Y,
			[OriginalName("Z")]
			Z,
			[OriginalName("VISIBILITY")]
			Visibility,
			[OriginalName("PRESENCE")]
			Presence
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LandmarksToTensorCalculatorOptions> Ext = new Extension<CalculatorOptions, LandmarksToTensorCalculatorOptions>(394810235, FieldCodec.ForMessage<LandmarksToTensorCalculatorOptions>(3158481882u, Parser));
	}

	private static readonly MessageParser<LandmarksToTensorCalculatorOptions> _parser = new MessageParser<LandmarksToTensorCalculatorOptions>((Func<LandmarksToTensorCalculatorOptions>)(() => new LandmarksToTensorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AttributesFieldNumber = 1;

	private static readonly FieldCodec<Types.Attribute> _repeated_attributes_codec = FieldCodec.ForEnum<Types.Attribute>(8u, (Func<Types.Attribute, int>)((Types.Attribute x) => (int)x), (Func<int, Types.Attribute>)((int x) => (Types.Attribute)x));

	private readonly RepeatedField<Types.Attribute> attributes_ = new RepeatedField<Types.Attribute>();

	public const int FlattenFieldNumber = 2;

	private static readonly bool FlattenDefaultValue = false;

	private bool flatten_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LandmarksToTensorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarksToTensorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Attribute> Attributes => attributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Flatten
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return flatten_;
			}
			return FlattenDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			flatten_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlatten => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToTensorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToTensorCalculatorOptions(LandmarksToTensorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		attributes_ = other.attributes_.Clone();
		flatten_ = other.flatten_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToTensorCalculatorOptions Clone()
	{
		return new LandmarksToTensorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlatten()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LandmarksToTensorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandmarksToTensorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!attributes_.Equals(other.attributes_))
		{
			return false;
		}
		if (Flatten != other.Flatten)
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
		num ^= ((object)attributes_).GetHashCode();
		if (HasFlatten)
		{
			num ^= Flatten.GetHashCode();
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
		attributes_.WriteTo(ref output, _repeated_attributes_codec);
		if (HasFlatten)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(Flatten);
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
		num += attributes_.CalculateSize(_repeated_attributes_codec);
		if (HasFlatten)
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
	public void MergeFrom(LandmarksToTensorCalculatorOptions other)
	{
		if (other != null)
		{
			attributes_.Add((IEnumerable<Types.Attribute>)other.attributes_);
			if (other.HasFlatten)
			{
				Flatten = other.Flatten;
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
			case 10u:
				attributes_.AddEntriesFrom(ref input, _repeated_attributes_codec);
				break;
			case 16u:
				Flatten = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
