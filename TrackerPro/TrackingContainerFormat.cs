using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackingContainerFormat : IMessage<TrackingContainerFormat>, IMessage, IEquatable<TrackingContainerFormat>, IDeepCloneable<TrackingContainerFormat>, IBufferMessage
{
	private static readonly MessageParser<TrackingContainerFormat> _parser = new MessageParser<TrackingContainerFormat>((Func<TrackingContainerFormat>)(() => new TrackingContainerFormat()));

	private UnknownFieldSet _unknownFields;

	public const int MetaDataFieldNumber = 1;

	private TrackingContainer metaData_;

	public const int TrackDataFieldNumber = 2;

	private static readonly FieldCodec<TrackingContainer> _repeated_trackData_codec = FieldCodec.ForMessage<TrackingContainer>(18u, TrackingContainer.Parser);

	private readonly RepeatedField<TrackingContainer> trackData_ = new RepeatedField<TrackingContainer>();

	public const int TermDataFieldNumber = 3;

	private TrackingContainer termData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackingContainerFormat> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainer MetaData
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
	public RepeatedField<TrackingContainer> TrackData => trackData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainer TermData
	{
		get
		{
			return termData_;
		}
		set
		{
			termData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainerFormat()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainerFormat(TrackingContainerFormat other)
		: this()
	{
		metaData_ = ((other.metaData_ != null) ? other.metaData_.Clone() : null);
		trackData_ = other.trackData_.Clone();
		termData_ = ((other.termData_ != null) ? other.termData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainerFormat Clone()
	{
		return new TrackingContainerFormat(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackingContainerFormat);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackingContainerFormat other)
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
		if (!object.Equals(TermData, other.TermData))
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
		if (termData_ != null)
		{
			num ^= TermData.GetHashCode();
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
		if (metaData_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MetaData);
		}
		trackData_.WriteTo(ref output, _repeated_trackData_codec);
		if (termData_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TermData);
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
		if (metaData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MetaData);
		}
		num += trackData_.CalculateSize(_repeated_trackData_codec);
		if (termData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TermData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackingContainerFormat other)
	{
		if (other == null)
		{
			return;
		}
		if (other.metaData_ != null)
		{
			if (metaData_ == null)
			{
				MetaData = new TrackingContainer();
			}
			MetaData.MergeFrom(other.MetaData);
		}
		trackData_.Add((IEnumerable<TrackingContainer>)other.trackData_);
		if (other.termData_ != null)
		{
			if (termData_ == null)
			{
				TermData = new TrackingContainer();
			}
			TermData.MergeFrom(other.TermData);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				if (metaData_ == null)
				{
					MetaData = new TrackingContainer();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MetaData);
				break;
			case 18u:
				trackData_.AddEntriesFrom(ref input, _repeated_trackData_codec);
				break;
			case 26u:
				if (termData_ == null)
				{
					TermData = new TrackingContainer();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)TermData);
				break;
			}
		}
	}
}
