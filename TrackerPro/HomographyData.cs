using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class HomographyData : IMessage<HomographyData>, IMessage, IEquatable<HomographyData>, IDeepCloneable<HomographyData>, IBufferMessage
{
	private static readonly MessageParser<HomographyData> _parser = new MessageParser<HomographyData>((Func<HomographyData>)(() => new HomographyData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MotionHomographyDataFieldNumber = 1;

	private static readonly FieldCodec<float> _repeated_motionHomographyData_codec = FieldCodec.ForFloat(10u);

	private readonly RepeatedField<float> motionHomographyData_ = new RepeatedField<float>();

	public const int HistogramCountDataFieldNumber = 2;

	private static readonly FieldCodec<uint> _repeated_histogramCountData_codec = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> histogramCountData_ = new RepeatedField<uint>();

	public const int FrameWidthFieldNumber = 3;

	private static readonly int FrameWidthDefaultValue = 0;

	private int frameWidth_;

	public const int FrameHeightFieldNumber = 4;

	private static readonly int FrameHeightDefaultValue = 0;

	private int frameHeight_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HomographyData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionAnalysisCalculatorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> MotionHomographyData => motionHomographyData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HistogramCountData => histogramCountData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return frameWidth_;
			}
			return FrameWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			frameWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return frameHeight_;
			}
			return FrameHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			frameHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HomographyData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HomographyData(HomographyData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		motionHomographyData_ = other.motionHomographyData_.Clone();
		histogramCountData_ = other.histogramCountData_.Clone();
		frameWidth_ = other.frameWidth_;
		frameHeight_ = other.frameHeight_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HomographyData Clone()
	{
		return new HomographyData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HomographyData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HomographyData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!motionHomographyData_.Equals(other.motionHomographyData_))
		{
			return false;
		}
		if (!histogramCountData_.Equals(other.histogramCountData_))
		{
			return false;
		}
		if (FrameWidth != other.FrameWidth)
		{
			return false;
		}
		if (FrameHeight != other.FrameHeight)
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
		num ^= ((object)motionHomographyData_).GetHashCode();
		num ^= ((object)histogramCountData_).GetHashCode();
		if (HasFrameWidth)
		{
			num ^= FrameWidth.GetHashCode();
		}
		if (HasFrameHeight)
		{
			num ^= FrameHeight.GetHashCode();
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
		motionHomographyData_.WriteTo(ref output, _repeated_motionHomographyData_codec);
		histogramCountData_.WriteTo(ref output, _repeated_histogramCountData_codec);
		if (HasFrameWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(FrameWidth);
		}
		if (HasFrameHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(FrameHeight);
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
		num += motionHomographyData_.CalculateSize(_repeated_motionHomographyData_codec);
		num += histogramCountData_.CalculateSize(_repeated_histogramCountData_codec);
		if (HasFrameWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameWidth);
		}
		if (HasFrameHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameHeight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HomographyData other)
	{
		if (other != null)
		{
			motionHomographyData_.Add((IEnumerable<float>)other.motionHomographyData_);
			histogramCountData_.Add((IEnumerable<uint>)other.histogramCountData_);
			if (other.HasFrameWidth)
			{
				FrameWidth = other.FrameWidth;
			}
			if (other.HasFrameHeight)
			{
				FrameHeight = other.FrameHeight;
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
			case 13u:
				motionHomographyData_.AddEntriesFrom(ref input, _repeated_motionHomographyData_codec);
				break;
			case 16u:
			case 18u:
				histogramCountData_.AddEntriesFrom(ref input, _repeated_histogramCountData_codec);
				break;
			case 24u:
				FrameWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				FrameHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
