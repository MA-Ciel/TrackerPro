using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RegionFlowFeature : IExtendableMessage<RegionFlowFeature>, IMessage<RegionFlowFeature>, IMessage, IEquatable<RegionFlowFeature>, IDeepCloneable<RegionFlowFeature>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Flags
		{
			[OriginalName("FLAG_BROKEN_TRACK")]
			FlagBrokenTrack = 1
		}
	}

	private static readonly MessageParser<RegionFlowFeature> _parser = new MessageParser<RegionFlowFeature>((Func<RegionFlowFeature>)(() => new RegionFlowFeature()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<RegionFlowFeature> _extensions;

	private int _hasBits0;

	public const int XFieldNumber = 1;

	private static readonly float XDefaultValue = 0f;

	private float x_;

	public const int YFieldNumber = 2;

	private static readonly float YDefaultValue = 0f;

	private float y_;

	public const int DxFieldNumber = 3;

	private static readonly float DxDefaultValue = 0f;

	private float dx_;

	public const int DyFieldNumber = 4;

	private static readonly float DyDefaultValue = 0f;

	private float dy_;

	public const int TrackIdFieldNumber = 13;

	private static readonly int TrackIdDefaultValue = -1;

	private int trackId_;

	public const int TrackingErrorFieldNumber = 5;

	private static readonly float TrackingErrorDefaultValue = 0f;

	private float trackingError_;

	public const int IrlsWeightFieldNumber = 6;

	private static readonly float IrlsWeightDefaultValue = 1f;

	private float irlsWeight_;

	public const int CornerResponseFieldNumber = 11;

	private static readonly float CornerResponseDefaultValue = 0f;

	private float cornerResponse_;

	public const int FeatureDescriptorFieldNumber = 7;

	private PatchDescriptor featureDescriptor_;

	public const int FeatureMatchDescriptorFieldNumber = 8;

	private PatchDescriptor featureMatchDescriptor_;

	public const int InternalIrlsFieldNumber = 10;

	private TemporalIRLSSmoothing internalIrls_;

	public const int LabelFieldNumber = 14;

	private static readonly string LabelDefaultValue = "";

	private string label_;

	public const int FlagsFieldNumber = 15;

	private static readonly int FlagsDefaultValue = 0;

	private int flags_;

	public const int FeatureIdFieldNumber = 16;

	private static readonly int FeatureIdDefaultValue = 0;

	private int featureId_;

	public const int OctaveFieldNumber = 17;

	private static readonly int OctaveDefaultValue = 0;

	private int octave_;

	public const int BinaryFeatureDescriptorFieldNumber = 18;

	private BinaryFeatureDescriptor binaryFeatureDescriptor_;

	private ExtensionSet<RegionFlowFeature> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RegionFlowFeature> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float X
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return x_;
			}
			return XDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			x_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasX => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Y
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return y_;
			}
			return YDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			y_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasY => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dx
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return dx_;
			}
			return DxDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			dx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDx => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dy
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return dy_;
			}
			return DyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			dy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDy => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrackId
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return trackId_;
			}
			return TrackIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			trackId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackId => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TrackingError
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return trackingError_;
			}
			return TrackingErrorDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			trackingError_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackingError => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IrlsWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return irlsWeight_;
			}
			return IrlsWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			irlsWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsWeight => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CornerResponse
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return cornerResponse_;
			}
			return CornerResponseDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			cornerResponse_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCornerResponse => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatchDescriptor FeatureDescriptor
	{
		get
		{
			return featureDescriptor_;
		}
		set
		{
			featureDescriptor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatchDescriptor FeatureMatchDescriptor
	{
		get
		{
			return featureMatchDescriptor_;
		}
		set
		{
			featureMatchDescriptor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporalIRLSSmoothing InternalIrls
	{
		get
		{
			return internalIrls_;
		}
		set
		{
			internalIrls_ = value;
		}
	}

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
	public int Flags
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return flags_;
			}
			return FlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			flags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlags => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FeatureId
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return featureId_;
			}
			return FeatureIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			featureId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFeatureId => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Octave
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return octave_;
			}
			return OctaveDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			octave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOctave => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BinaryFeatureDescriptor BinaryFeatureDescriptor
	{
		get
		{
			return binaryFeatureDescriptor_;
		}
		set
		{
			binaryFeatureDescriptor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeature()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeature(RegionFlowFeature other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		x_ = other.x_;
		y_ = other.y_;
		dx_ = other.dx_;
		dy_ = other.dy_;
		trackId_ = other.trackId_;
		trackingError_ = other.trackingError_;
		irlsWeight_ = other.irlsWeight_;
		cornerResponse_ = other.cornerResponse_;
		featureDescriptor_ = ((other.featureDescriptor_ != null) ? other.featureDescriptor_.Clone() : null);
		featureMatchDescriptor_ = ((other.featureMatchDescriptor_ != null) ? other.featureMatchDescriptor_.Clone() : null);
		internalIrls_ = ((other.internalIrls_ != null) ? other.internalIrls_.Clone() : null);
		label_ = other.label_;
		flags_ = other.flags_;
		featureId_ = other.featureId_;
		octave_ = other.octave_;
		binaryFeatureDescriptor_ = ((other.binaryFeatureDescriptor_ != null) ? other.binaryFeatureDescriptor_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<RegionFlowFeature>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeature Clone()
	{
		return new RegionFlowFeature(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearX()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearY()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDx()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDy()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackId()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackingError()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsWeight()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCornerResponse()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
		label_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlags()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFeatureId()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOctave()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegionFlowFeature);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegionFlowFeature other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, other.X))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, other.Y))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dx, other.Dx))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dy, other.Dy))
		{
			return false;
		}
		if (TrackId != other.TrackId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TrackingError, other.TrackingError))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IrlsWeight, other.IrlsWeight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CornerResponse, other.CornerResponse))
		{
			return false;
		}
		if (!object.Equals(FeatureDescriptor, other.FeatureDescriptor))
		{
			return false;
		}
		if (!object.Equals(FeatureMatchDescriptor, other.FeatureMatchDescriptor))
		{
			return false;
		}
		if (!object.Equals(InternalIrls, other.InternalIrls))
		{
			return false;
		}
		if (Label != other.Label)
		{
			return false;
		}
		if (Flags != other.Flags)
		{
			return false;
		}
		if (FeatureId != other.FeatureId)
		{
			return false;
		}
		if (Octave != other.Octave)
		{
			return false;
		}
		if (!object.Equals(BinaryFeatureDescriptor, other.BinaryFeatureDescriptor))
		{
			return false;
		}
		if (!object.Equals(_extensions, other._extensions))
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
		if (HasX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
		}
		if (HasY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
		}
		if (HasDx)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dx);
		}
		if (HasDy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dy);
		}
		if (HasTrackId)
		{
			num ^= TrackId.GetHashCode();
		}
		if (HasTrackingError)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TrackingError);
		}
		if (HasIrlsWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IrlsWeight);
		}
		if (HasCornerResponse)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CornerResponse);
		}
		if (featureDescriptor_ != null)
		{
			num ^= FeatureDescriptor.GetHashCode();
		}
		if (featureMatchDescriptor_ != null)
		{
			num ^= FeatureMatchDescriptor.GetHashCode();
		}
		if (internalIrls_ != null)
		{
			num ^= InternalIrls.GetHashCode();
		}
		if (HasLabel)
		{
			num ^= Label.GetHashCode();
		}
		if (HasFlags)
		{
			num ^= Flags.GetHashCode();
		}
		if (HasFeatureId)
		{
			num ^= FeatureId.GetHashCode();
		}
		if (HasOctave)
		{
			num ^= Octave.GetHashCode();
		}
		if (binaryFeatureDescriptor_ != null)
		{
			num ^= BinaryFeatureDescriptor.GetHashCode();
		}
		if (_extensions != null)
		{
			num ^= ((object)_extensions).GetHashCode();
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
		if (HasX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(X);
		}
		if (HasY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Y);
		}
		if (HasDx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Dx);
		}
		if (HasDy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(Dy);
		}
		if (HasTrackingError)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(TrackingError);
		}
		if (HasIrlsWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(IrlsWeight);
		}
		if (featureDescriptor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)58);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FeatureDescriptor);
		}
		if (featureMatchDescriptor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)66);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FeatureMatchDescriptor);
		}
		if (internalIrls_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)82);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)InternalIrls);
		}
		if (HasCornerResponse)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)93);
			((WriteContext)(ref output)).WriteFloat(CornerResponse);
		}
		if (HasTrackId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteInt32(TrackId);
		}
		if (HasLabel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)114);
			((WriteContext)(ref output)).WriteString(Label);
		}
		if (HasFlags)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteInt32(Flags);
		}
		if (HasFeatureId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)1);
			((WriteContext)(ref output)).WriteInt32(FeatureId);
		}
		if (HasOctave)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteInt32(Octave);
		}
		if (binaryFeatureDescriptor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BinaryFeatureDescriptor);
		}
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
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
		if (HasX)
		{
			num += 5;
		}
		if (HasY)
		{
			num += 5;
		}
		if (HasDx)
		{
			num += 5;
		}
		if (HasDy)
		{
			num += 5;
		}
		if (HasTrackId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackId);
		}
		if (HasTrackingError)
		{
			num += 5;
		}
		if (HasIrlsWeight)
		{
			num += 5;
		}
		if (HasCornerResponse)
		{
			num += 5;
		}
		if (featureDescriptor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FeatureDescriptor);
		}
		if (featureMatchDescriptor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FeatureMatchDescriptor);
		}
		if (internalIrls_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InternalIrls);
		}
		if (HasLabel)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Label);
		}
		if (HasFlags)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Flags);
		}
		if (HasFeatureId)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FeatureId);
		}
		if (HasOctave)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Octave);
		}
		if (binaryFeatureDescriptor_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BinaryFeatureDescriptor);
		}
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RegionFlowFeature other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasX)
		{
			X = other.X;
		}
		if (other.HasY)
		{
			Y = other.Y;
		}
		if (other.HasDx)
		{
			Dx = other.Dx;
		}
		if (other.HasDy)
		{
			Dy = other.Dy;
		}
		if (other.HasTrackId)
		{
			TrackId = other.TrackId;
		}
		if (other.HasTrackingError)
		{
			TrackingError = other.TrackingError;
		}
		if (other.HasIrlsWeight)
		{
			IrlsWeight = other.IrlsWeight;
		}
		if (other.HasCornerResponse)
		{
			CornerResponse = other.CornerResponse;
		}
		if (other.featureDescriptor_ != null)
		{
			if (featureDescriptor_ == null)
			{
				FeatureDescriptor = new PatchDescriptor();
			}
			FeatureDescriptor.MergeFrom(other.FeatureDescriptor);
		}
		if (other.featureMatchDescriptor_ != null)
		{
			if (featureMatchDescriptor_ == null)
			{
				FeatureMatchDescriptor = new PatchDescriptor();
			}
			FeatureMatchDescriptor.MergeFrom(other.FeatureMatchDescriptor);
		}
		if (other.internalIrls_ != null)
		{
			if (internalIrls_ == null)
			{
				InternalIrls = new TemporalIRLSSmoothing();
			}
			InternalIrls.MergeFrom(other.InternalIrls);
		}
		if (other.HasLabel)
		{
			Label = other.Label;
		}
		if (other.HasFlags)
		{
			Flags = other.Flags;
		}
		if (other.HasFeatureId)
		{
			FeatureId = other.FeatureId;
		}
		if (other.HasOctave)
		{
			Octave = other.Octave;
		}
		if (other.binaryFeatureDescriptor_ != null)
		{
			if (binaryFeatureDescriptor_ == null)
			{
				BinaryFeatureDescriptor = new BinaryFeatureDescriptor();
			}
			BinaryFeatureDescriptor.MergeFrom(other.BinaryFeatureDescriptor);
		}
		ExtensionSet.MergeFrom<RegionFlowFeature>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<RegionFlowFeature>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 13u:
				X = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				Y = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Dx = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				Dy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				TrackingError = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				IrlsWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 58u:
				if (featureDescriptor_ == null)
				{
					FeatureDescriptor = new PatchDescriptor();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)FeatureDescriptor);
				break;
			case 66u:
				if (featureMatchDescriptor_ == null)
				{
					FeatureMatchDescriptor = new PatchDescriptor();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)FeatureMatchDescriptor);
				break;
			case 82u:
				if (internalIrls_ == null)
				{
					InternalIrls = new TemporalIRLSSmoothing();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)InternalIrls);
				break;
			case 93u:
				CornerResponse = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 104u:
				TrackId = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 114u:
				Label = ((ParseContext)(ref input)).ReadString();
				break;
			case 120u:
				Flags = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 128u:
				FeatureId = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 136u:
				Octave = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 146u:
				if (binaryFeatureDescriptor_ == null)
				{
					BinaryFeatureDescriptor = new BinaryFeatureDescriptor();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BinaryFeatureDescriptor);
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<RegionFlowFeature, TValue> extension)
	{
		return ExtensionSet.Get<RegionFlowFeature, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<RegionFlowFeature, TValue> extension)
	{
		return ExtensionSet.Get<RegionFlowFeature, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<RegionFlowFeature, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<RegionFlowFeature, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<RegionFlowFeature, TValue> extension, TValue value)
	{
		ExtensionSet.Set<RegionFlowFeature, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<RegionFlowFeature, TValue> extension)
	{
		return ExtensionSet.Has<RegionFlowFeature, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<RegionFlowFeature, TValue> extension)
	{
		ExtensionSet.Clear<RegionFlowFeature, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<RegionFlowFeature, TValue> extension)
	{
		ExtensionSet.Clear<RegionFlowFeature, TValue>(ref _extensions, extension);
	}
}
