using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public sealed class GeometryPipelineMetadata : IMessage<GeometryPipelineMetadata>, IMessage, IEquatable<GeometryPipelineMetadata>, IDeepCloneable<GeometryPipelineMetadata>, IBufferMessage
{
	private static readonly MessageParser<GeometryPipelineMetadata> _parser = new MessageParser<GeometryPipelineMetadata>((Func<GeometryPipelineMetadata>)(() => new GeometryPipelineMetadata()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int InputSourceFieldNumber = 3;

	private static readonly InputSource InputSourceDefaultValue = InputSource.Default;

	private InputSource inputSource_;

	public const int CanonicalMeshFieldNumber = 1;

	private Mesh3d canonicalMesh_;

	public const int ProcrustesLandmarkBasisFieldNumber = 2;

	private static readonly FieldCodec<WeightedLandmarkRef> _repeated_procrustesLandmarkBasis_codec = FieldCodec.ForMessage<WeightedLandmarkRef>(18u, WeightedLandmarkRef.Parser);

	private readonly RepeatedField<WeightedLandmarkRef> procrustesLandmarkBasis_ = new RepeatedField<WeightedLandmarkRef>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GeometryPipelineMetadata> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GeometryPipelineMetadataReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputSource InputSource
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return inputSource_;
			}
			return InputSourceDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			inputSource_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputSource => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mesh3d CanonicalMesh
	{
		get
		{
			return canonicalMesh_;
		}
		set
		{
			canonicalMesh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WeightedLandmarkRef> ProcrustesLandmarkBasis => procrustesLandmarkBasis_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeometryPipelineMetadata()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeometryPipelineMetadata(GeometryPipelineMetadata other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		inputSource_ = other.inputSource_;
		canonicalMesh_ = ((other.canonicalMesh_ != null) ? other.canonicalMesh_.Clone() : null);
		procrustesLandmarkBasis_ = other.procrustesLandmarkBasis_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GeometryPipelineMetadata Clone()
	{
		return new GeometryPipelineMetadata(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputSource()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GeometryPipelineMetadata);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GeometryPipelineMetadata other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InputSource != other.InputSource)
		{
			return false;
		}
		if (!object.Equals(CanonicalMesh, other.CanonicalMesh))
		{
			return false;
		}
		if (!procrustesLandmarkBasis_.Equals(other.procrustesLandmarkBasis_))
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
		if (HasInputSource)
		{
			num ^= InputSource.GetHashCode();
		}
		if (canonicalMesh_ != null)
		{
			num ^= CanonicalMesh.GetHashCode();
		}
		num ^= ((object)procrustesLandmarkBasis_).GetHashCode();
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
		if (canonicalMesh_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)CanonicalMesh);
		}
		procrustesLandmarkBasis_.WriteTo(ref output, _repeated_procrustesLandmarkBasis_codec);
		if (HasInputSource)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteEnum((int)InputSource);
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
		if (HasInputSource)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InputSource);
		}
		if (canonicalMesh_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CanonicalMesh);
		}
		num += procrustesLandmarkBasis_.CalculateSize(_repeated_procrustesLandmarkBasis_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GeometryPipelineMetadata other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasInputSource)
		{
			InputSource = other.InputSource;
		}
		if (other.canonicalMesh_ != null)
		{
			if (canonicalMesh_ == null)
			{
				CanonicalMesh = new Mesh3d();
			}
			CanonicalMesh.MergeFrom(other.CanonicalMesh);
		}
		procrustesLandmarkBasis_.Add((IEnumerable<WeightedLandmarkRef>)other.procrustesLandmarkBasis_);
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
				if (canonicalMesh_ == null)
				{
					CanonicalMesh = new Mesh3d();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)CanonicalMesh);
				break;
			case 18u:
				procrustesLandmarkBasis_.AddEntriesFrom(ref input, _repeated_procrustesLandmarkBasis_codec);
				break;
			case 24u:
				InputSource = (InputSource)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
