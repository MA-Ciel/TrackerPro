using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class StabilizedLogCalculatorOptions : IMessage<StabilizedLogCalculatorOptions>, IMessage, IEquatable<StabilizedLogCalculatorOptions>, IDeepCloneable<StabilizedLogCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, StabilizedLogCalculatorOptions> Ext = new Extension<CalculatorOptions, StabilizedLogCalculatorOptions>(101978339, FieldCodec.ForMessage<StabilizedLogCalculatorOptions>(815826714u, Parser));
	}

	private static readonly MessageParser<StabilizedLogCalculatorOptions> _parser = new MessageParser<StabilizedLogCalculatorOptions>((Func<StabilizedLogCalculatorOptions>)(() => new StabilizedLogCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int StabilizerFieldNumber = 1;

	private static readonly float StabilizerDefaultValue = 1E-05f;

	private float stabilizer_;

	public const int CheckNonnegativityFieldNumber = 2;

	private static readonly bool CheckNonnegativityDefaultValue = true;

	private bool checkNonnegativity_;

	public const int OutputScaleFieldNumber = 3;

	private static readonly double OutputScaleDefaultValue = 1.0;

	private double outputScale_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StabilizedLogCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => StabilizedLogCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Stabilizer
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return stabilizer_;
			}
			return StabilizerDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			stabilizer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStabilizer => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CheckNonnegativity
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return checkNonnegativity_;
			}
			return CheckNonnegativityDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			checkNonnegativity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCheckNonnegativity => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double OutputScale
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return outputScale_;
			}
			return OutputScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			outputScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputScale => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StabilizedLogCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StabilizedLogCalculatorOptions(StabilizedLogCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		stabilizer_ = other.stabilizer_;
		checkNonnegativity_ = other.checkNonnegativity_;
		outputScale_ = other.outputScale_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StabilizedLogCalculatorOptions Clone()
	{
		return new StabilizedLogCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStabilizer()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCheckNonnegativity()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputScale()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StabilizedLogCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(StabilizedLogCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Stabilizer, other.Stabilizer))
		{
			return false;
		}
		if (CheckNonnegativity != other.CheckNonnegativity)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(OutputScale, other.OutputScale))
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
		if (HasStabilizer)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Stabilizer);
		}
		if (HasCheckNonnegativity)
		{
			num ^= CheckNonnegativity.GetHashCode();
		}
		if (HasOutputScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(OutputScale);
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
		if (HasStabilizer)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(Stabilizer);
		}
		if (HasCheckNonnegativity)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(CheckNonnegativity);
		}
		if (HasOutputScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)25);
			((WriteContext)(ref output)).WriteDouble(OutputScale);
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
		if (HasStabilizer)
		{
			num += 5;
		}
		if (HasCheckNonnegativity)
		{
			num += 2;
		}
		if (HasOutputScale)
		{
			num += 9;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(StabilizedLogCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasStabilizer)
			{
				Stabilizer = other.Stabilizer;
			}
			if (other.HasCheckNonnegativity)
			{
				CheckNonnegativity = other.CheckNonnegativity;
			}
			if (other.HasOutputScale)
			{
				OutputScale = other.OutputScale;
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
				Stabilizer = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 16u:
				CheckNonnegativity = ((ParseContext)(ref input)).ReadBool();
				break;
			case 25u:
				OutputScale = ((ParseContext)(ref input)).ReadDouble();
				break;
			}
		}
	}
}
