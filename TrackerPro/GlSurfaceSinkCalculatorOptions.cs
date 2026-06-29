using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GlSurfaceSinkCalculatorOptions : IMessage<GlSurfaceSinkCalculatorOptions>, IMessage, IEquatable<GlSurfaceSinkCalculatorOptions>, IDeepCloneable<GlSurfaceSinkCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, GlSurfaceSinkCalculatorOptions> Ext = new Extension<CalculatorOptions, GlSurfaceSinkCalculatorOptions>(243334538, FieldCodec.ForMessage<GlSurfaceSinkCalculatorOptions>(1946676306u, Parser));
	}

	private static readonly MessageParser<GlSurfaceSinkCalculatorOptions> _parser = new MessageParser<GlSurfaceSinkCalculatorOptions>((Func<GlSurfaceSinkCalculatorOptions>)(() => new GlSurfaceSinkCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FrameScaleModeFieldNumber = 1;

	private static readonly ScaleMode.Types.Mode FrameScaleModeDefaultValue = ScaleMode.Types.Mode.Default;

	private ScaleMode.Types.Mode frameScaleMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GlSurfaceSinkCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GlSurfaceSinkCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScaleMode.Types.Mode FrameScaleMode
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return frameScaleMode_;
			}
			return FrameScaleModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			frameScaleMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameScaleMode => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlSurfaceSinkCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlSurfaceSinkCalculatorOptions(GlSurfaceSinkCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		frameScaleMode_ = other.frameScaleMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlSurfaceSinkCalculatorOptions Clone()
	{
		return new GlSurfaceSinkCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameScaleMode()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GlSurfaceSinkCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GlSurfaceSinkCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FrameScaleMode != other.FrameScaleMode)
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
		if (HasFrameScaleMode)
		{
			num ^= FrameScaleMode.GetHashCode();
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
		if (HasFrameScaleMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)FrameScaleMode);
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
		if (HasFrameScaleMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FrameScaleMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GlSurfaceSinkCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasFrameScaleMode)
			{
				FrameScaleMode = other.FrameScaleMode;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				FrameScaleMode = (ScaleMode.Types.Mode)((ParseContext)(ref input)).ReadEnum();
			}
		}
	}
}
