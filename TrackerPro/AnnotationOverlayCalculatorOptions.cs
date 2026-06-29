using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class AnnotationOverlayCalculatorOptions : IMessage<AnnotationOverlayCalculatorOptions>, IMessage, IEquatable<AnnotationOverlayCalculatorOptions>, IDeepCloneable<AnnotationOverlayCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, AnnotationOverlayCalculatorOptions> Ext = new Extension<CalculatorOptions, AnnotationOverlayCalculatorOptions>(250607623, FieldCodec.ForMessage<AnnotationOverlayCalculatorOptions>(2004860986u, Parser));
	}

	private static readonly MessageParser<AnnotationOverlayCalculatorOptions> _parser = new MessageParser<AnnotationOverlayCalculatorOptions>((Func<AnnotationOverlayCalculatorOptions>)(() => new AnnotationOverlayCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CanvasWidthPxFieldNumber = 2;

	private static readonly int CanvasWidthPxDefaultValue = 1920;

	private int canvasWidthPx_;

	public const int CanvasHeightPxFieldNumber = 3;

	private static readonly int CanvasHeightPxDefaultValue = 1080;

	private int canvasHeightPx_;

	public const int CanvasColorFieldNumber = 4;

	private Color canvasColor_;

	public const int FlipTextVerticallyFieldNumber = 5;

	private static readonly bool FlipTextVerticallyDefaultValue = false;

	private bool flipTextVertically_;

	public const int GpuUsesTopLeftOriginFieldNumber = 6;

	private static readonly bool GpuUsesTopLeftOriginDefaultValue = true;

	private bool gpuUsesTopLeftOrigin_;

	public const int GpuScaleFactorFieldNumber = 7;

	private static readonly float GpuScaleFactorDefaultValue = 1f;

	private float gpuScaleFactor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AnnotationOverlayCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AnnotationOverlayCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CanvasWidthPx
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return canvasWidthPx_;
			}
			return CanvasWidthPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			canvasWidthPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCanvasWidthPx => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CanvasHeightPx
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return canvasHeightPx_;
			}
			return CanvasHeightPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			canvasHeightPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCanvasHeightPx => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color CanvasColor
	{
		get
		{
			return canvasColor_;
		}
		set
		{
			canvasColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipTextVertically
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return flipTextVertically_;
			}
			return FlipTextVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			flipTextVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipTextVertically => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GpuUsesTopLeftOrigin
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return gpuUsesTopLeftOrigin_;
			}
			return GpuUsesTopLeftOriginDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			gpuUsesTopLeftOrigin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGpuUsesTopLeftOrigin => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float GpuScaleFactor
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return gpuScaleFactor_;
			}
			return GpuScaleFactorDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			gpuScaleFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGpuScaleFactor => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnnotationOverlayCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnnotationOverlayCalculatorOptions(AnnotationOverlayCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		canvasWidthPx_ = other.canvasWidthPx_;
		canvasHeightPx_ = other.canvasHeightPx_;
		canvasColor_ = ((other.canvasColor_ != null) ? other.canvasColor_.Clone() : null);
		flipTextVertically_ = other.flipTextVertically_;
		gpuUsesTopLeftOrigin_ = other.gpuUsesTopLeftOrigin_;
		gpuScaleFactor_ = other.gpuScaleFactor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnnotationOverlayCalculatorOptions Clone()
	{
		return new AnnotationOverlayCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCanvasWidthPx()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCanvasHeightPx()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipTextVertically()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGpuUsesTopLeftOrigin()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGpuScaleFactor()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AnnotationOverlayCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AnnotationOverlayCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CanvasWidthPx != other.CanvasWidthPx)
		{
			return false;
		}
		if (CanvasHeightPx != other.CanvasHeightPx)
		{
			return false;
		}
		if (!object.Equals(CanvasColor, other.CanvasColor))
		{
			return false;
		}
		if (FlipTextVertically != other.FlipTextVertically)
		{
			return false;
		}
		if (GpuUsesTopLeftOrigin != other.GpuUsesTopLeftOrigin)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GpuScaleFactor, other.GpuScaleFactor))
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
		if (HasCanvasWidthPx)
		{
			num ^= CanvasWidthPx.GetHashCode();
		}
		if (HasCanvasHeightPx)
		{
			num ^= CanvasHeightPx.GetHashCode();
		}
		if (canvasColor_ != null)
		{
			num ^= CanvasColor.GetHashCode();
		}
		if (HasFlipTextVertically)
		{
			num ^= FlipTextVertically.GetHashCode();
		}
		if (HasGpuUsesTopLeftOrigin)
		{
			num ^= GpuUsesTopLeftOrigin.GetHashCode();
		}
		if (HasGpuScaleFactor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GpuScaleFactor);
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
		if (HasCanvasWidthPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(CanvasWidthPx);
		}
		if (HasCanvasHeightPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(CanvasHeightPx);
		}
		if (canvasColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)CanvasColor);
		}
		if (HasFlipTextVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(FlipTextVertically);
		}
		if (HasGpuUsesTopLeftOrigin)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(GpuUsesTopLeftOrigin);
		}
		if (HasGpuScaleFactor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(GpuScaleFactor);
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
		if (HasCanvasWidthPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanvasWidthPx);
		}
		if (HasCanvasHeightPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanvasHeightPx);
		}
		if (canvasColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CanvasColor);
		}
		if (HasFlipTextVertically)
		{
			num += 2;
		}
		if (HasGpuUsesTopLeftOrigin)
		{
			num += 2;
		}
		if (HasGpuScaleFactor)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AnnotationOverlayCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasCanvasWidthPx)
		{
			CanvasWidthPx = other.CanvasWidthPx;
		}
		if (other.HasCanvasHeightPx)
		{
			CanvasHeightPx = other.CanvasHeightPx;
		}
		if (other.canvasColor_ != null)
		{
			if (canvasColor_ == null)
			{
				CanvasColor = new Color();
			}
			CanvasColor.MergeFrom(other.CanvasColor);
		}
		if (other.HasFlipTextVertically)
		{
			FlipTextVertically = other.FlipTextVertically;
		}
		if (other.HasGpuUsesTopLeftOrigin)
		{
			GpuUsesTopLeftOrigin = other.GpuUsesTopLeftOrigin;
		}
		if (other.HasGpuScaleFactor)
		{
			GpuScaleFactor = other.GpuScaleFactor;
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
			case 16u:
				CanvasWidthPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				CanvasHeightPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 34u:
				if (canvasColor_ == null)
				{
					CanvasColor = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)CanvasColor);
				break;
			case 40u:
				FlipTextVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				GpuUsesTopLeftOrigin = ((ParseContext)(ref input)).ReadBool();
				break;
			case 61u:
				GpuScaleFactor = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
