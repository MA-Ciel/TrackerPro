using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackingContainerProto : IMessage<TrackingContainerProto>, IMessage, IEquatable<TrackingContainerProto>, IDeepCloneable<TrackingContainerProto>, IBufferMessage
{
	private static readonly MessageParser<TrackingContainerProto> _parser = new MessageParser<TrackingContainerProto>((Func<TrackingContainerProto>)(() => new TrackingContainerProto()));

	private UnknownFieldSet _unknownFields;

	public const int MetaDataFieldNumber = 1;

	private MetaData metaData_;

	public const int TrackDataFieldNumber = 2;

	private static readonly FieldCodec<BinaryTrackingData> _repeated_trackData_codec = FieldCodec.ForMessage<BinaryTrackingData>(18u, BinaryTrackingData.Parser);

	private readonly RepeatedField<BinaryTrackingData> trackData_ = new RepeatedField<BinaryTrackingData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackingContainerProto> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MetaData MetaData
	{
		get
		{
			return metaData_;
		}
		set
		{
			metaData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BinaryTrackingData> TrackData => trackData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainerProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainerProto(TrackingContainerProto other)
		: this()
	{
		metaData_ = ((other.metaData_ != null) ? other.metaData_.Clone() : null);
		trackData_ = other.trackData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainerProto Clone()
	{
		return new TrackingContainerProto(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackingContainerProto);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackingContainerProto other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MetaData, other.MetaData))
		{
			return false;
		}
		if (!trackData_.Equals(other.trackData_))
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
		if (metaData_ != null)
		{
			num ^= MetaData.GetHashCode();
		}
		num ^= ((object)trackData_).GetHashCode();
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
		if (metaData_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MetaData);
		}
		trackData_.WriteTo(ref output, _repeated_trackData_codec);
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
		if (metaData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MetaData);
		}
		num += trackData_.CalculateSize(_repeated_trackData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackingContainerProto other)
	{
		if (other == null)
		{
			return;
		}
		if (other.metaData_ != null)
		{
			if (metaData_ == null)
			{
				MetaData = new MetaData();
			}
			MetaData.MergeFrom(other.MetaData);
		}
		trackData_.Add((IEnumerable<BinaryTrackingData>)other.trackData_);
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
				if (metaData_ == null)
				{
					MetaData = new MetaData();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MetaData);
				break;
			case 18u:
				trackData_.AddEntriesFrom(ref input, _repeated_trackData_codec);
				break;
			}
		}
	}
}
