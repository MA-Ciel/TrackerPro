using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using TrackerPro.FaceGeometry;

namespace TrackerPro;

public sealed class FaceGeometryEnvGeneratorCalculatorOptions : IMessage<FaceGeometryEnvGeneratorCalculatorOptions>, IMessage, IEquatable<FaceGeometryEnvGeneratorCalculatorOptions>, IDeepCloneable<FaceGeometryEnvGeneratorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FaceGeometryEnvGeneratorCalculatorOptions> Ext = new Extension<CalculatorOptions, FaceGeometryEnvGeneratorCalculatorOptions>(323693810, FieldCodec.ForMessage<FaceGeometryEnvGeneratorCalculatorOptions>(2589550482u, Parser));
	}

	private static readonly MessageParser<FaceGeometryEnvGeneratorCalculatorOptions> _parser = new MessageParser<FaceGeometryEnvGeneratorCalculatorOptions>((Func<FaceGeometryEnvGeneratorCalculatorOptions>)(() => new FaceGeometryEnvGeneratorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int EnvironmentFieldNumber = 1;

	private TrackerPro.FaceGeometry.Environment environment_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FaceGeometryEnvGeneratorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => EnvGeneratorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackerPro.FaceGeometry.Environment Environment
	{
		get
		{
			return environment_;
		}
		set
		{
			environment_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryEnvGeneratorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryEnvGeneratorCalculatorOptions(FaceGeometryEnvGeneratorCalculatorOptions other)
		: this()
	{
		environment_ = ((other.environment_ != null) ? other.environment_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometryEnvGeneratorCalculatorOptions Clone()
	{
		return new FaceGeometryEnvGeneratorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FaceGeometryEnvGeneratorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FaceGeometryEnvGeneratorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Environment, other.Environment))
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
		if (environment_ != null)
		{
			num ^= Environment.GetHashCode();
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
		if (environment_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Environment);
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
		if (environment_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Environment);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FaceGeometryEnvGeneratorCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.environment_ != null)
		{
			if (environment_ == null)
			{
				Environment = new TrackerPro.FaceGeometry.Environment();
			}
			Environment.MergeFrom(other.Environment);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (environment_ == null)
			{
				Environment = new TrackerPro.FaceGeometry.Environment();
			}
			((ParseContext)(ref input)).ReadMessage((IMessage)(object)Environment);
		}
	}
}
