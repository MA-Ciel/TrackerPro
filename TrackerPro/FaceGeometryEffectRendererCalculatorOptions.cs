using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FaceGeometryEffectRendererCalculatorOptions : IMessage<FaceGeometryEffectRendererCalculatorOptions>, IMessage, IEquatable<FaceGeometryEffectRendererCalculatorOptions>, IDeepCloneable<FaceGeometryEffectRendererCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FaceGeometryEffectRendererCalculatorOptions> Ext = new Extension<CalculatorOptions, FaceGeometryEffectRendererCalculatorOptions>(323693808, FieldCodec.ForMessage<FaceGeometryEffectRendererCalculatorOptions>(2589550466u, Parser));
	}

	private static readonly MessageParser<FaceGeometryEffectRendererCalculatorOptions> _parser = new MessageParser<FaceGeometryEffectRendererCalculatorOptions>((Func<FaceGeometryEffectRendererCalculatorOptions>)(() => new FaceGeometryEffectRendererCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int EffectTexturePathFieldNumber = 1;

	private static readonly string EffectTexturePathDefaultValue = "";

	private string effectTexturePath_;

	public const int EffectMesh3DPathFieldNumber = 2;

	private static readonly string EffectMesh3DPathDefaultValue = "";

	private string effectMesh3DPath_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FaceGeometryEffectRendererCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => EffectRendererCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EffectTexturePath
	{
		get
		{
			return effectTexturePath_ ?? EffectTexturePathDefaultValue;
		}
		set
		{
			effectTexturePath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEffectTexturePath => effectTexturePath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EffectMesh3DPath
	{
		get
		{
			return effectMesh3DPath_ ?? EffectMesh3DPathDefaultValue;
		}
		set
		{
			effectMesh3DPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEffectMesh3DPath => effectMesh3DPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryEffectRendererCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryEffectRendererCalculatorOptions(FaceGeometryEffectRendererCalculatorOptions other)
		: this()
	{
		effectTexturePath_ = other.effectTexturePath_;
		effectMesh3DPath_ = other.effectMesh3DPath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryEffectRendererCalculatorOptions Clone()
	{
		return new FaceGeometryEffectRendererCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEffectTexturePath()
	{
		effectTexturePath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEffectMesh3DPath()
	{
		effectMesh3DPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FaceGeometryEffectRendererCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FaceGeometryEffectRendererCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EffectTexturePath != other.EffectTexturePath)
		{
			return false;
		}
		if (EffectMesh3DPath != other.EffectMesh3DPath)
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
		if (HasEffectTexturePath)
		{
			num ^= EffectTexturePath.GetHashCode();
		}
		if (HasEffectMesh3DPath)
		{
			num ^= EffectMesh3DPath.GetHashCode();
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
		if (HasEffectTexturePath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(EffectTexturePath);
		}
		if (HasEffectMesh3DPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(EffectMesh3DPath);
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
		if (HasEffectTexturePath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectTexturePath);
		}
		if (HasEffectMesh3DPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectMesh3DPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FaceGeometryEffectRendererCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasEffectTexturePath)
			{
				EffectTexturePath = other.EffectTexturePath;
			}
			if (other.HasEffectMesh3DPath)
			{
				EffectMesh3DPath = other.EffectMesh3DPath;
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
			case 10u:
				EffectTexturePath = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				EffectMesh3DPath = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
