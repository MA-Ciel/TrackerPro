using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LandmarksToFloatsCalculatorOptions : IMessage<LandmarksToFloatsCalculatorOptions>, IMessage, IEquatable<LandmarksToFloatsCalculatorOptions>, IDeepCloneable<LandmarksToFloatsCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LandmarksToFloatsCalculatorOptions> Ext = new Extension<CalculatorOptions, LandmarksToFloatsCalculatorOptions>(274035660, FieldCodec.ForMessage<LandmarksToFloatsCalculatorOptions>(2192285282u, Parser));
	}

	private static readonly MessageParser<LandmarksToFloatsCalculatorOptions> _parser = new MessageParser<LandmarksToFloatsCalculatorOptions>((Func<LandmarksToFloatsCalculatorOptions>)(() => new LandmarksToFloatsCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumDimensionsFieldNumber = 1;

	private static readonly int NumDimensionsDefaultValue = 2;

	private int numDimensions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LandmarksToFloatsCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarksToFloatsCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumDimensions
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numDimensions_;
			}
			return NumDimensionsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numDimensions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumDimensions => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToFloatsCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToFloatsCalculatorOptions(LandmarksToFloatsCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numDimensions_ = other.numDimensions_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToFloatsCalculatorOptions Clone()
	{
		return new LandmarksToFloatsCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumDimensions()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LandmarksToFloatsCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandmarksToFloatsCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumDimensions != other.NumDimensions)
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
		if (HasNumDimensions)
		{
			num ^= NumDimensions.GetHashCode();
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
		if (HasNumDimensions)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(NumDimensions);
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
		if (HasNumDimensions)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumDimensions);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LandmarksToFloatsCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasNumDimensions)
			{
				NumDimensions = other.NumDimensions;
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
				NumDimensions = ((ParseContext)(ref input)).ReadInt32();
			}
		}
	}
}
