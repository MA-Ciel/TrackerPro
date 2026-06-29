using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LandmarksToRenderDataCalculatorOptions : IMessage<LandmarksToRenderDataCalculatorOptions>, IMessage, IEquatable<LandmarksToRenderDataCalculatorOptions>, IDeepCloneable<LandmarksToRenderDataCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LandmarksToRenderDataCalculatorOptions> Ext = new Extension<CalculatorOptions, LandmarksToRenderDataCalculatorOptions>(258435389, FieldCodec.ForMessage<LandmarksToRenderDataCalculatorOptions>(2067483114u, Parser));
	}

	private static readonly MessageParser<LandmarksToRenderDataCalculatorOptions> _parser = new MessageParser<LandmarksToRenderDataCalculatorOptions>((Func<LandmarksToRenderDataCalculatorOptions>)(() => new LandmarksToRenderDataCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LandmarkConnectionsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_landmarkConnections_codec = FieldCodec.ForInt32(8u);

	private readonly RepeatedField<int> landmarkConnections_ = new RepeatedField<int>();

	public const int LandmarkColorFieldNumber = 2;

	private Color landmarkColor_;

	public const int ConnectionColorFieldNumber = 3;

	private Color connectionColor_;

	public const int ThicknessFieldNumber = 4;

	private static readonly double ThicknessDefaultValue = 1.0;

	private double thickness_;

	public const int VisualizeLandmarkDepthFieldNumber = 5;

	private static readonly bool VisualizeLandmarkDepthDefaultValue = true;

	private bool visualizeLandmarkDepth_;

	public const int UtilizeVisibilityFieldNumber = 6;

	private static readonly bool UtilizeVisibilityDefaultValue = false;

	private bool utilizeVisibility_;

	public const int VisibilityThresholdFieldNumber = 7;

	private static readonly double VisibilityThresholdDefaultValue = 0.0;

	private double visibilityThreshold_;

	public const int UtilizePresenceFieldNumber = 8;

	private static readonly bool UtilizePresenceDefaultValue = false;

	private bool utilizePresence_;

	public const int PresenceThresholdFieldNumber = 9;

	private static readonly double PresenceThresholdDefaultValue = 0.0;

	private double presenceThreshold_;

	public const int MinDepthCircleThicknessFieldNumber = 10;

	private static readonly double MinDepthCircleThicknessDefaultValue = 0.0;

	private double minDepthCircleThickness_;

	public const int MaxDepthCircleThicknessFieldNumber = 11;

	private static readonly double MaxDepthCircleThicknessDefaultValue = 18.0;

	private double maxDepthCircleThickness_;

	public const int MinDepthLineColorFieldNumber = 12;

	private Color minDepthLineColor_;

	public const int MaxDepthLineColorFieldNumber = 13;

	private Color maxDepthLineColor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LandmarksToRenderDataCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarksToRenderDataCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LandmarkConnections => landmarkConnections_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color LandmarkColor
	{
		get
		{
			return landmarkColor_;
		}
		set
		{
			landmarkColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color ConnectionColor
	{
		get
		{
			return connectionColor_;
		}
		set
		{
			connectionColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Thickness
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return thickness_;
			}
			return ThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			thickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThickness => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VisualizeLandmarkDepth
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return visualizeLandmarkDepth_;
			}
			return VisualizeLandmarkDepthDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			visualizeLandmarkDepth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisualizeLandmarkDepth => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UtilizeVisibility
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return utilizeVisibility_;
			}
			return UtilizeVisibilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			utilizeVisibility_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUtilizeVisibility => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double VisibilityThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return visibilityThreshold_;
			}
			return VisibilityThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			visibilityThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisibilityThreshold => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UtilizePresence
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return utilizePresence_;
			}
			return UtilizePresenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			utilizePresence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUtilizePresence => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double PresenceThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return presenceThreshold_;
			}
			return PresenceThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			presenceThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPresenceThreshold => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double MinDepthCircleThickness
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return minDepthCircleThickness_;
			}
			return MinDepthCircleThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			minDepthCircleThickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinDepthCircleThickness => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double MaxDepthCircleThickness
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return maxDepthCircleThickness_;
			}
			return MaxDepthCircleThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			maxDepthCircleThickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxDepthCircleThickness => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color MinDepthLineColor
	{
		get
		{
			return minDepthLineColor_;
		}
		set
		{
			minDepthLineColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color MaxDepthLineColor
	{
		get
		{
			return maxDepthLineColor_;
		}
		set
		{
			maxDepthLineColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToRenderDataCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToRenderDataCalculatorOptions(LandmarksToRenderDataCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		landmarkConnections_ = other.landmarkConnections_.Clone();
		landmarkColor_ = ((other.landmarkColor_ != null) ? other.landmarkColor_.Clone() : null);
		connectionColor_ = ((other.connectionColor_ != null) ? other.connectionColor_.Clone() : null);
		thickness_ = other.thickness_;
		visualizeLandmarkDepth_ = other.visualizeLandmarkDepth_;
		utilizeVisibility_ = other.utilizeVisibility_;
		visibilityThreshold_ = other.visibilityThreshold_;
		utilizePresence_ = other.utilizePresence_;
		presenceThreshold_ = other.presenceThreshold_;
		minDepthCircleThickness_ = other.minDepthCircleThickness_;
		maxDepthCircleThickness_ = other.maxDepthCircleThickness_;
		minDepthLineColor_ = ((other.minDepthLineColor_ != null) ? other.minDepthLineColor_.Clone() : null);
		maxDepthLineColor_ = ((other.maxDepthLineColor_ != null) ? other.maxDepthLineColor_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToRenderDataCalculatorOptions Clone()
	{
		return new LandmarksToRenderDataCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThickness()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisualizeLandmarkDepth()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUtilizeVisibility()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisibilityThreshold()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUtilizePresence()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPresenceThreshold()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinDepthCircleThickness()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxDepthCircleThickness()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LandmarksToRenderDataCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandmarksToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!landmarkConnections_.Equals(other.landmarkConnections_))
		{
			return false;
		}
		if (!object.Equals(LandmarkColor, other.LandmarkColor))
		{
			return false;
		}
		if (!object.Equals(ConnectionColor, other.ConnectionColor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Thickness, other.Thickness))
		{
			return false;
		}
		if (VisualizeLandmarkDepth != other.VisualizeLandmarkDepth)
		{
			return false;
		}
		if (UtilizeVisibility != other.UtilizeVisibility)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(VisibilityThreshold, other.VisibilityThreshold))
		{
			return false;
		}
		if (UtilizePresence != other.UtilizePresence)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(PresenceThreshold, other.PresenceThreshold))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(MinDepthCircleThickness, other.MinDepthCircleThickness))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(MaxDepthCircleThickness, other.MaxDepthCircleThickness))
		{
			return false;
		}
		if (!object.Equals(MinDepthLineColor, other.MinDepthLineColor))
		{
			return false;
		}
		if (!object.Equals(MaxDepthLineColor, other.MaxDepthLineColor))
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
		num ^= ((object)landmarkConnections_).GetHashCode();
		if (landmarkColor_ != null)
		{
			num ^= LandmarkColor.GetHashCode();
		}
		if (connectionColor_ != null)
		{
			num ^= ConnectionColor.GetHashCode();
		}
		if (HasThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Thickness);
		}
		if (HasVisualizeLandmarkDepth)
		{
			num ^= VisualizeLandmarkDepth.GetHashCode();
		}
		if (HasUtilizeVisibility)
		{
			num ^= UtilizeVisibility.GetHashCode();
		}
		if (HasVisibilityThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(VisibilityThreshold);
		}
		if (HasUtilizePresence)
		{
			num ^= UtilizePresence.GetHashCode();
		}
		if (HasPresenceThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(PresenceThreshold);
		}
		if (HasMinDepthCircleThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(MinDepthCircleThickness);
		}
		if (HasMaxDepthCircleThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(MaxDepthCircleThickness);
		}
		if (minDepthLineColor_ != null)
		{
			num ^= MinDepthLineColor.GetHashCode();
		}
		if (maxDepthLineColor_ != null)
		{
			num ^= MaxDepthLineColor.GetHashCode();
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
		landmarkConnections_.WriteTo(ref output, _repeated_landmarkConnections_codec);
		if (landmarkColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LandmarkColor);
		}
		if (connectionColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ConnectionColor);
		}
		if (HasThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)33);
			((WriteContext)(ref output)).WriteDouble(Thickness);
		}
		if (HasVisualizeLandmarkDepth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(VisualizeLandmarkDepth);
		}
		if (HasUtilizeVisibility)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(UtilizeVisibility);
		}
		if (HasVisibilityThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)57);
			((WriteContext)(ref output)).WriteDouble(VisibilityThreshold);
		}
		if (HasUtilizePresence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(UtilizePresence);
		}
		if (HasPresenceThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)73);
			((WriteContext)(ref output)).WriteDouble(PresenceThreshold);
		}
		if (HasMinDepthCircleThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)81);
			((WriteContext)(ref output)).WriteDouble(MinDepthCircleThickness);
		}
		if (HasMaxDepthCircleThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)89);
			((WriteContext)(ref output)).WriteDouble(MaxDepthCircleThickness);
		}
		if (minDepthLineColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)98);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MinDepthLineColor);
		}
		if (maxDepthLineColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)106);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MaxDepthLineColor);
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
		num += landmarkConnections_.CalculateSize(_repeated_landmarkConnections_codec);
		if (landmarkColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LandmarkColor);
		}
		if (connectionColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConnectionColor);
		}
		if (HasThickness)
		{
			num += 9;
		}
		if (HasVisualizeLandmarkDepth)
		{
			num += 2;
		}
		if (HasUtilizeVisibility)
		{
			num += 2;
		}
		if (HasVisibilityThreshold)
		{
			num += 9;
		}
		if (HasUtilizePresence)
		{
			num += 2;
		}
		if (HasPresenceThreshold)
		{
			num += 9;
		}
		if (HasMinDepthCircleThickness)
		{
			num += 9;
		}
		if (HasMaxDepthCircleThickness)
		{
			num += 9;
		}
		if (minDepthLineColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MinDepthLineColor);
		}
		if (maxDepthLineColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MaxDepthLineColor);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LandmarksToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		landmarkConnections_.Add((IEnumerable<int>)other.landmarkConnections_);
		if (other.landmarkColor_ != null)
		{
			if (landmarkColor_ == null)
			{
				LandmarkColor = new Color();
			}
			LandmarkColor.MergeFrom(other.LandmarkColor);
		}
		if (other.connectionColor_ != null)
		{
			if (connectionColor_ == null)
			{
				ConnectionColor = new Color();
			}
			ConnectionColor.MergeFrom(other.ConnectionColor);
		}
		if (other.HasThickness)
		{
			Thickness = other.Thickness;
		}
		if (other.HasVisualizeLandmarkDepth)
		{
			VisualizeLandmarkDepth = other.VisualizeLandmarkDepth;
		}
		if (other.HasUtilizeVisibility)
		{
			UtilizeVisibility = other.UtilizeVisibility;
		}
		if (other.HasVisibilityThreshold)
		{
			VisibilityThreshold = other.VisibilityThreshold;
		}
		if (other.HasUtilizePresence)
		{
			UtilizePresence = other.UtilizePresence;
		}
		if (other.HasPresenceThreshold)
		{
			PresenceThreshold = other.PresenceThreshold;
		}
		if (other.HasMinDepthCircleThickness)
		{
			MinDepthCircleThickness = other.MinDepthCircleThickness;
		}
		if (other.HasMaxDepthCircleThickness)
		{
			MaxDepthCircleThickness = other.MaxDepthCircleThickness;
		}
		if (other.minDepthLineColor_ != null)
		{
			if (minDepthLineColor_ == null)
			{
				MinDepthLineColor = new Color();
			}
			MinDepthLineColor.MergeFrom(other.MinDepthLineColor);
		}
		if (other.maxDepthLineColor_ != null)
		{
			if (maxDepthLineColor_ == null)
			{
				MaxDepthLineColor = new Color();
			}
			MaxDepthLineColor.MergeFrom(other.MaxDepthLineColor);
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
			case 8u:
			case 10u:
				landmarkConnections_.AddEntriesFrom(ref input, _repeated_landmarkConnections_codec);
				break;
			case 18u:
				if (landmarkColor_ == null)
				{
					LandmarkColor = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LandmarkColor);
				break;
			case 26u:
				if (connectionColor_ == null)
				{
					ConnectionColor = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ConnectionColor);
				break;
			case 33u:
				Thickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 40u:
				VisualizeLandmarkDepth = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				UtilizeVisibility = ((ParseContext)(ref input)).ReadBool();
				break;
			case 57u:
				VisibilityThreshold = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 64u:
				UtilizePresence = ((ParseContext)(ref input)).ReadBool();
				break;
			case 73u:
				PresenceThreshold = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 81u:
				MinDepthCircleThickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 89u:
				MaxDepthCircleThickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 98u:
				if (minDepthLineColor_ == null)
				{
					MinDepthLineColor = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MinDepthLineColor);
				break;
			case 106u:
				if (maxDepthLineColor_ == null)
				{
					MaxDepthLineColor = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MaxDepthLineColor);
				break;
			}
		}
	}
}
