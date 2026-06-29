using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class OpenCvEncodedImageToImageFrameCalculatorOptions : IMessage<OpenCvEncodedImageToImageFrameCalculatorOptions>, IMessage, IEquatable<OpenCvEncodedImageToImageFrameCalculatorOptions>, IDeepCloneable<OpenCvEncodedImageToImageFrameCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, OpenCvEncodedImageToImageFrameCalculatorOptions> Ext = new Extension<CalculatorOptions, OpenCvEncodedImageToImageFrameCalculatorOptions>(303447308, FieldCodec.ForMessage<OpenCvEncodedImageToImageFrameCalculatorOptions>(2427578466u, Parser));
	}

	private static readonly MessageParser<OpenCvEncodedImageToImageFrameCalculatorOptions> _parser = new MessageParser<OpenCvEncodedImageToImageFrameCalculatorOptions>((Func<OpenCvEncodedImageToImageFrameCalculatorOptions>)(() => new OpenCvEncodedImageToImageFrameCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ApplyOrientationFromExifDataFieldNumber = 1;

	private static readonly bool ApplyOrientationFromExifDataDefaultValue = false;

	private bool applyOrientationFromExifData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OpenCvEncodedImageToImageFrameCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OpencvEncodedImageToImageFrameCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ApplyOrientationFromExifData
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return applyOrientationFromExifData_;
			}
			return ApplyOrientationFromExifDataDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			applyOrientationFromExifData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasApplyOrientationFromExifData => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvEncodedImageToImageFrameCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvEncodedImageToImageFrameCalculatorOptions(OpenCvEncodedImageToImageFrameCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		applyOrientationFromExifData_ = other.applyOrientationFromExifData_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvEncodedImageToImageFrameCalculatorOptions Clone()
	{
		return new OpenCvEncodedImageToImageFrameCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearApplyOrientationFromExifData()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OpenCvEncodedImageToImageFrameCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OpenCvEncodedImageToImageFrameCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ApplyOrientationFromExifData != other.ApplyOrientationFromExifData)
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
		if (HasApplyOrientationFromExifData)
		{
			num ^= ApplyOrientationFromExifData.GetHashCode();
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
		if (HasApplyOrientationFromExifData)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(ApplyOrientationFromExifData);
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
		if (HasApplyOrientationFromExifData)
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
	public void MergeFrom(OpenCvEncodedImageToImageFrameCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasApplyOrientationFromExifData)
			{
				ApplyOrientationFromExifData = other.ApplyOrientationFromExifData;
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
				ApplyOrientationFromExifData = ((ParseContext)(ref input)).ReadBool();
			}
		}
	}
}
