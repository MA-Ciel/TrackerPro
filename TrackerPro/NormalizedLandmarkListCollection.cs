using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class NormalizedLandmarkListCollection : IMessage<NormalizedLandmarkListCollection>, IMessage, IEquatable<NormalizedLandmarkListCollection>, IDeepCloneable<NormalizedLandmarkListCollection>, IBufferMessage
{
	private static readonly MessageParser<NormalizedLandmarkListCollection> _parser = new MessageParser<NormalizedLandmarkListCollection>((Func<NormalizedLandmarkListCollection>)(() => new NormalizedLandmarkListCollection()));

	private UnknownFieldSet _unknownFields;

	public const int LandmarkListFieldNumber = 1;

	private static readonly FieldCodec<NormalizedLandmarkList> _repeated_landmarkList_codec = FieldCodec.ForMessage<NormalizedLandmarkList>(10u, NormalizedLandmarkList.Parser);

	private readonly RepeatedField<NormalizedLandmarkList> landmarkList_ = new RepeatedField<NormalizedLandmarkList>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NormalizedLandmarkListCollection> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarkReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NormalizedLandmarkList> LandmarkList => landmarkList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalizedLandmarkListCollection()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalizedLandmarkListCollection(NormalizedLandmarkListCollection other)
		: this()
	{
		landmarkList_ = other.landmarkList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalizedLandmarkListCollection Clone()
	{
		return new NormalizedLandmarkListCollection(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NormalizedLandmarkListCollection);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NormalizedLandmarkListCollection other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!landmarkList_.Equals(other.landmarkList_))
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
		num ^= ((object)landmarkList_).GetHashCode();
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
		landmarkList_.WriteTo(ref output, _repeated_landmarkList_codec);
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
		num += landmarkList_.CalculateSize(_repeated_landmarkList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NormalizedLandmarkListCollection other)
	{
		if (other != null)
		{
			landmarkList_.Add((IEnumerable<NormalizedLandmarkList>)other.landmarkList_);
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
				landmarkList_.AddEntriesFrom(ref input, _repeated_landmarkList_codec);
			}
		}
	}
}
