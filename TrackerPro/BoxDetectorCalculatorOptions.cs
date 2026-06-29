using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BoxDetectorCalculatorOptions : IMessage<BoxDetectorCalculatorOptions>, IMessage, IEquatable<BoxDetectorCalculatorOptions>, IDeepCloneable<BoxDetectorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, BoxDetectorCalculatorOptions> Ext = new Extension<CalculatorOptions, BoxDetectorCalculatorOptions>(289746530, FieldCodec.ForMessage<BoxDetectorCalculatorOptions>(2317972242u, Parser));
	}

	private static readonly MessageParser<BoxDetectorCalculatorOptions> _parser = new MessageParser<BoxDetectorCalculatorOptions>((Func<BoxDetectorCalculatorOptions>)(() => new BoxDetectorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int DetectorOptionsFieldNumber = 1;

	private BoxDetectorOptions detectorOptions_;

	public const int IndexProtoFilenameFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_indexProtoFilename_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> indexProtoFilename_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoxDetectorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BoxDetectorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorOptions DetectorOptions
	{
		get
		{
			return detectorOptions_;
		}
		set
		{
			detectorOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> IndexProtoFilename => indexProtoFilename_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorCalculatorOptions(BoxDetectorCalculatorOptions other)
		: this()
	{
		detectorOptions_ = ((other.detectorOptions_ != null) ? other.detectorOptions_.Clone() : null);
		indexProtoFilename_ = other.indexProtoFilename_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorCalculatorOptions Clone()
	{
		return new BoxDetectorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoxDetectorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoxDetectorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(DetectorOptions, other.DetectorOptions))
		{
			return false;
		}
		if (!indexProtoFilename_.Equals(other.indexProtoFilename_))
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
		if (detectorOptions_ != null)
		{
			num ^= DetectorOptions.GetHashCode();
		}
		num ^= ((object)indexProtoFilename_).GetHashCode();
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
		if (detectorOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)DetectorOptions);
		}
		indexProtoFilename_.WriteTo(ref output, _repeated_indexProtoFilename_codec);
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
		if (detectorOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DetectorOptions);
		}
		num += indexProtoFilename_.CalculateSize(_repeated_indexProtoFilename_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoxDetectorCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.detectorOptions_ != null)
		{
			if (detectorOptions_ == null)
			{
				DetectorOptions = new BoxDetectorOptions();
			}
			DetectorOptions.MergeFrom(other.DetectorOptions);
		}
		indexProtoFilename_.Add((IEnumerable<string>)other.indexProtoFilename_);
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
			case 10u:
				if (detectorOptions_ == null)
				{
					DetectorOptions = new BoxDetectorOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)DetectorOptions);
				break;
			case 18u:
				indexProtoFilename_.AddEntriesFrom(ref input, _repeated_indexProtoFilename_codec);
				break;
			}
		}
	}
}
