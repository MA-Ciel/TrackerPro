using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class WarpAffineCalculatorOptions : IMessage<WarpAffineCalculatorOptions>, IMessage, IEquatable<WarpAffineCalculatorOptions>, IDeepCloneable<WarpAffineCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum BorderMode
		{
			[OriginalName("BORDER_UNSPECIFIED")]
			BorderUnspecified,
			[OriginalName("BORDER_ZERO")]
			BorderZero,
			[OriginalName("BORDER_REPLICATE")]
			BorderReplicate
		}

		public enum Interpolation
		{
			[OriginalName("INTER_UNSPECIFIED")]
			InterUnspecified,
			[OriginalName("INTER_LINEAR")]
			InterLinear,
			[OriginalName("INTER_CUBIC")]
			InterCubic
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, WarpAffineCalculatorOptions> Ext = new Extension<CalculatorOptions, WarpAffineCalculatorOptions>(373693895, FieldCodec.ForMessage<WarpAffineCalculatorOptions>(2989551162u, Parser));
	}

	private static readonly MessageParser<WarpAffineCalculatorOptions> _parser = new MessageParser<WarpAffineCalculatorOptions>((Func<WarpAffineCalculatorOptions>)(() => new WarpAffineCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int BorderModeFieldNumber = 1;

	private static readonly Types.BorderMode BorderModeDefaultValue = Types.BorderMode.BorderUnspecified;

	private Types.BorderMode borderMode_;

	public const int GpuOriginFieldNumber = 2;

	private static readonly GpuOrigin.Types.Mode GpuOriginDefaultValue = TrackerPro.GpuOrigin.Types.Mode.Default;

	private GpuOrigin.Types.Mode gpuOrigin_;

	public const int InterpolationFieldNumber = 3;

	private static readonly Types.Interpolation InterpolationDefaultValue = Types.Interpolation.InterUnspecified;

	private Types.Interpolation interpolation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WarpAffineCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => WarpAffineCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BorderMode BorderMode
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return borderMode_;
			}
			return BorderModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			borderMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBorderMode => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuOrigin.Types.Mode GpuOrigin
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return gpuOrigin_;
			}
			return GpuOriginDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			gpuOrigin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGpuOrigin => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Interpolation Interpolation
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return interpolation_;
			}
			return InterpolationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			interpolation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInterpolation => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WarpAffineCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WarpAffineCalculatorOptions(WarpAffineCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		borderMode_ = other.borderMode_;
		gpuOrigin_ = other.gpuOrigin_;
		interpolation_ = other.interpolation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WarpAffineCalculatorOptions Clone()
	{
		return new WarpAffineCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBorderMode()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGpuOrigin()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInterpolation()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WarpAffineCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WarpAffineCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BorderMode != other.BorderMode)
		{
			return false;
		}
		if (GpuOrigin != other.GpuOrigin)
		{
			return false;
		}
		if (Interpolation != other.Interpolation)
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
		if (HasBorderMode)
		{
			num ^= BorderMode.GetHashCode();
		}
		if (HasGpuOrigin)
		{
			num ^= GpuOrigin.GetHashCode();
		}
		if (HasInterpolation)
		{
			num ^= Interpolation.GetHashCode();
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
		if (HasBorderMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)BorderMode);
		}
		if (HasGpuOrigin)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteEnum((int)GpuOrigin);
		}
		if (HasInterpolation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteEnum((int)Interpolation);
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
		if (HasBorderMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BorderMode);
		}
		if (HasGpuOrigin)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GpuOrigin);
		}
		if (HasInterpolation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Interpolation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WarpAffineCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasBorderMode)
			{
				BorderMode = other.BorderMode;
			}
			if (other.HasGpuOrigin)
			{
				GpuOrigin = other.GpuOrigin;
			}
			if (other.HasInterpolation)
			{
				Interpolation = other.Interpolation;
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
			case 8u:
				BorderMode = (Types.BorderMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 16u:
				GpuOrigin = (GpuOrigin.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 24u:
				Interpolation = (Types.Interpolation)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
