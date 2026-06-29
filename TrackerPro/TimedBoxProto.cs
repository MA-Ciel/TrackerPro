using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TimedBoxProto : IMessage<TimedBoxProto>, IMessage, IEquatable<TimedBoxProto>, IDeepCloneable<TimedBoxProto>, IBufferMessage
{
	private static readonly MessageParser<TimedBoxProto> _parser = new MessageParser<TimedBoxProto>((Func<TimedBoxProto>)(() => new TimedBoxProto()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TopFieldNumber = 1;

	private static readonly float TopDefaultValue = 0f;

	private float top_;

	public const int LeftFieldNumber = 2;

	private static readonly float LeftDefaultValue = 0f;

	private float left_;

	public const int BottomFieldNumber = 3;

	private static readonly float BottomDefaultValue = 0f;

	private float bottom_;

	public const int RightFieldNumber = 4;

	private static readonly float RightDefaultValue = 0f;

	private float right_;

	public const int RotationFieldNumber = 7;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	public const int QuadFieldNumber = 9;

	private MotionBoxState.Types.Quad quad_;

	public const int TimeMsecFieldNumber = 5;

	private static readonly long TimeMsecDefaultValue = 0L;

	private long timeMsec_;

	public const int IdFieldNumber = 6;

	private static readonly int IdDefaultValue = -1;

	private int id_;

	public const int LabelFieldNumber = 13;

	private static readonly string LabelDefaultValue = "";

	private string label_;

	public const int ConfidenceFieldNumber = 8;

	private static readonly float ConfidenceDefaultValue = 0f;

	private float confidence_;

	public const int AspectRatioFieldNumber = 10;

	private static readonly float AspectRatioDefaultValue = 0f;

	private float aspectRatio_;

	public const int ReacquisitionFieldNumber = 11;

	private static readonly bool ReacquisitionDefaultValue = false;

	private bool reacquisition_;

	public const int RequestGroupingFieldNumber = 12;

	private static readonly bool RequestGroupingDefaultValue = false;

	private bool requestGrouping_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimedBoxProto> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BoxTrackerReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Top
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return top_;
			}
			return TopDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			top_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTop => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Left
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return left_;
			}
			return LeftDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			left_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeft => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Bottom
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return bottom_;
			}
			return BottomDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			bottom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBottom => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Right
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return right_;
			}
			return RightDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			right_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRight => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxState.Types.Quad Quad
	{
		get
		{
			return quad_;
		}
		set
		{
			quad_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimeMsec
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return timeMsec_;
			}
			return TimeMsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			timeMsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimeMsec => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return id_;
			}
			return IdDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasId => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Label
	{
		get
		{
			return label_ ?? LabelDefaultValue;
		}
		set
		{
			label_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabel => label_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Confidence
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return confidence_;
			}
			return ConfidenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			confidence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConfidence => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AspectRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return aspectRatio_;
			}
			return AspectRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			aspectRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAspectRatio => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Reacquisition
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return reacquisition_;
			}
			return ReacquisitionDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			reacquisition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReacquisition => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RequestGrouping
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return requestGrouping_;
			}
			return RequestGroupingDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			requestGrouping_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRequestGrouping => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxProto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxProto(TimedBoxProto other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		top_ = other.top_;
		left_ = other.left_;
		bottom_ = other.bottom_;
		right_ = other.right_;
		rotation_ = other.rotation_;
		quad_ = ((other.quad_ != null) ? other.quad_.Clone() : null);
		timeMsec_ = other.timeMsec_;
		id_ = other.id_;
		label_ = other.label_;
		confidence_ = other.confidence_;
		aspectRatio_ = other.aspectRatio_;
		reacquisition_ = other.reacquisition_;
		requestGrouping_ = other.requestGrouping_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxProto Clone()
	{
		return new TimedBoxProto(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTop()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeft()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBottom()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRight()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimeMsec()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
		label_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConfidence()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAspectRatio()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReacquisition()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRequestGrouping()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimedBoxProto);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimedBoxProto other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Top, other.Top))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Left, other.Left))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Bottom, other.Bottom))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Right, other.Right))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!object.Equals(Quad, other.Quad))
		{
			return false;
		}
		if (TimeMsec != other.TimeMsec)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Label != other.Label)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Confidence, other.Confidence))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AspectRatio, other.AspectRatio))
		{
			return false;
		}
		if (Reacquisition != other.Reacquisition)
		{
			return false;
		}
		if (RequestGrouping != other.RequestGrouping)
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
		if (HasTop)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Top);
		}
		if (HasLeft)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Left);
		}
		if (HasBottom)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Bottom);
		}
		if (HasRight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Right);
		}
		if (HasRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rotation);
		}
		if (quad_ != null)
		{
			num ^= Quad.GetHashCode();
		}
		if (HasTimeMsec)
		{
			num ^= TimeMsec.GetHashCode();
		}
		if (HasId)
		{
			num ^= Id.GetHashCode();
		}
		if (HasLabel)
		{
			num ^= Label.GetHashCode();
		}
		if (HasConfidence)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Confidence);
		}
		if (HasAspectRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AspectRatio);
		}
		if (HasReacquisition)
		{
			num ^= Reacquisition.GetHashCode();
		}
		if (HasRequestGrouping)
		{
			num ^= RequestGrouping.GetHashCode();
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
		if (HasTop)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(Top);
		}
		if (HasLeft)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Left);
		}
		if (HasBottom)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Bottom);
		}
		if (HasRight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(Right);
		}
		if (HasTimeMsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt64(TimeMsec);
		}
		if (HasId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt32(Id);
		}
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(Rotation);
		}
		if (HasConfidence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(Confidence);
		}
		if (quad_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)74);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Quad);
		}
		if (HasAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(AspectRatio);
		}
		if (HasReacquisition)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteBool(Reacquisition);
		}
		if (HasRequestGrouping)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteBool(RequestGrouping);
		}
		if (HasLabel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)106);
			((WriteContext)(ref output)).WriteString(Label);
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
		if (HasTop)
		{
			num += 5;
		}
		if (HasLeft)
		{
			num += 5;
		}
		if (HasBottom)
		{
			num += 5;
		}
		if (HasRight)
		{
			num += 5;
		}
		if (HasRotation)
		{
			num += 5;
		}
		if (quad_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Quad);
		}
		if (HasTimeMsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimeMsec);
		}
		if (HasId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (HasLabel)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Label);
		}
		if (HasConfidence)
		{
			num += 5;
		}
		if (HasAspectRatio)
		{
			num += 5;
		}
		if (HasReacquisition)
		{
			num += 2;
		}
		if (HasRequestGrouping)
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
	public void MergeFrom(TimedBoxProto other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasTop)
		{
			Top = other.Top;
		}
		if (other.HasLeft)
		{
			Left = other.Left;
		}
		if (other.HasBottom)
		{
			Bottom = other.Bottom;
		}
		if (other.HasRight)
		{
			Right = other.Right;
		}
		if (other.HasRotation)
		{
			Rotation = other.Rotation;
		}
		if (other.quad_ != null)
		{
			if (quad_ == null)
			{
				Quad = new MotionBoxState.Types.Quad();
			}
			Quad.MergeFrom(other.Quad);
		}
		if (other.HasTimeMsec)
		{
			TimeMsec = other.TimeMsec;
		}
		if (other.HasId)
		{
			Id = other.Id;
		}
		if (other.HasLabel)
		{
			Label = other.Label;
		}
		if (other.HasConfidence)
		{
			Confidence = other.Confidence;
		}
		if (other.HasAspectRatio)
		{
			AspectRatio = other.AspectRatio;
		}
		if (other.HasReacquisition)
		{
			Reacquisition = other.Reacquisition;
		}
		if (other.HasRequestGrouping)
		{
			RequestGrouping = other.RequestGrouping;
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
			case 13u:
				Top = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				Left = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Bottom = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				Right = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 40u:
				TimeMsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 48u:
				Id = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 61u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				Confidence = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 74u:
				if (quad_ == null)
				{
					Quad = new MotionBoxState.Types.Quad();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Quad);
				break;
			case 85u:
				AspectRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 88u:
				Reacquisition = ((ParseContext)(ref input)).ReadBool();
				break;
			case 96u:
				RequestGrouping = ((ParseContext)(ref input)).ReadBool();
				break;
			case 106u:
				Label = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
