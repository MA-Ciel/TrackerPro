using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FaceGeometryPipelineCalculatorOptions : IMessage<FaceGeometryPipelineCalculatorOptions>, IMessage, IEquatable<FaceGeometryPipelineCalculatorOptions>, IDeepCloneable<FaceGeometryPipelineCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FaceGeometryPipelineCalculatorOptions> Ext = new Extension<CalculatorOptions, FaceGeometryPipelineCalculatorOptions>(323693812, FieldCodec.ForMessage<FaceGeometryPipelineCalculatorOptions>(2589550498u, Parser));
	}

	private static readonly MessageParser<FaceGeometryPipelineCalculatorOptions> _parser = new MessageParser<FaceGeometryPipelineCalculatorOptions>((Func<FaceGeometryPipelineCalculatorOptions>)(() => new FaceGeometryPipelineCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int MetadataPathFieldNumber = 1;

	private static readonly string MetadataPathDefaultValue = "";

	private string metadataPath_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FaceGeometryPipelineCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GeometryPipelineCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MetadataPath
	{
		get
		{
			return metadataPath_ ?? MetadataPathDefaultValue;
		}
		set
		{
			metadataPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMetadataPath => metadataPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryPipelineCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryPipelineCalculatorOptions(FaceGeometryPipelineCalculatorOptions other)
		: this()
	{
		metadataPath_ = other.metadataPath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryPipelineCalculatorOptions Clone()
	{
		return new FaceGeometryPipelineCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMetadataPath()
	{
		metadataPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FaceGeometryPipelineCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FaceGeometryPipelineCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MetadataPath != other.MetadataPath)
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
		if (HasMetadataPath)
		{
			num ^= MetadataPath.GetHashCode();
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
		if (HasMetadataPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(MetadataPath);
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
		if (HasMetadataPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MetadataPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FaceGeometryPipelineCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMetadataPath)
			{
				MetadataPath = other.MetadataPath;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				MetadataPath = ((ParseContext)(ref input)).ReadString();
			}
		}
	}
}
