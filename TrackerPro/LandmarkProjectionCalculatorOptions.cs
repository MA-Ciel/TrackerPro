using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LandmarkProjectionCalculatorOptions : IMessage<LandmarkProjectionCalculatorOptions>, IMessage, IEquatable<LandmarkProjectionCalculatorOptions>, IDeepCloneable<LandmarkProjectionCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LandmarkProjectionCalculatorOptions> Ext = new Extension<CalculatorOptions, LandmarkProjectionCalculatorOptions>(263371892, FieldCodec.ForMessage<LandmarkProjectionCalculatorOptions>(2106975138u, Parser));
	}

	private static readonly MessageParser<LandmarkProjectionCalculatorOptions> _parser = new MessageParser<LandmarkProjectionCalculatorOptions>((Func<LandmarkProjectionCalculatorOptions>)(() => new LandmarkProjectionCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IgnoreRotationFieldNumber = 1;

	private static readonly bool IgnoreRotationDefaultValue = false;

	private bool ignoreRotation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LandmarkProjectionCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarkProjectionCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IgnoreRotation
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return ignoreRotation_;
			}
			return IgnoreRotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			ignoreRotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIgnoreRotation => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarkProjectionCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarkProjectionCalculatorOptions(LandmarkProjectionCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		ignoreRotation_ = other.ignoreRotation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarkProjectionCalculatorOptions Clone()
	{
		return new LandmarkProjectionCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIgnoreRotation()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LandmarkProjectionCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandmarkProjectionCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IgnoreRotation != other.IgnoreRotation)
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
		if (HasIgnoreRotation)
		{
			num ^= IgnoreRotation.GetHashCode();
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
		if (HasIgnoreRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(IgnoreRotation);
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
		if (HasIgnoreRotation)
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
	public void MergeFrom(LandmarkProjectionCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasIgnoreRotation)
			{
				IgnoreRotation = other.IgnoreRotation;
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
				IgnoreRotation = ((ParseContext)(ref input)).ReadBool();
			}
		}
	}
}
