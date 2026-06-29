using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class OpticalFlowFieldData : IMessage<OpticalFlowFieldData>, IMessage, IEquatable<OpticalFlowFieldData>, IDeepCloneable<OpticalFlowFieldData>, IBufferMessage
{
	private static readonly MessageParser<OpticalFlowFieldData> _parser = new MessageParser<OpticalFlowFieldData>((Func<OpticalFlowFieldData>)(() => new OpticalFlowFieldData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int WidthFieldNumber = 1;

	private static readonly int WidthDefaultValue = 0;

	private int width_;

	public const int HeightFieldNumber = 2;

	private static readonly int HeightDefaultValue = 0;

	private int height_;

	public const int DxFieldNumber = 3;

	private static readonly FieldCodec<float> _repeated_dx_codec = FieldCodec.ForFloat(26u);

	private readonly RepeatedField<float> dx_ = new RepeatedField<float>();

	public const int DyFieldNumber = 4;

	private static readonly FieldCodec<float> _repeated_dy_codec = FieldCodec.ForFloat(34u);

	private readonly RepeatedField<float> dy_ = new RepeatedField<float>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OpticalFlowFieldData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OpticalFlowFieldDataReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Width
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return width_;
			}
			return WidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			width_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Height
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return height_;
			}
			return HeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			height_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> Dx => dx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> Dy => dy_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpticalFlowFieldData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpticalFlowFieldData(OpticalFlowFieldData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		width_ = other.width_;
		height_ = other.height_;
		dx_ = other.dx_.Clone();
		dy_ = other.dy_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpticalFlowFieldData Clone()
	{
		return new OpticalFlowFieldData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OpticalFlowFieldData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OpticalFlowFieldData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Width != other.Width)
		{
			return false;
		}
		if (Height != other.Height)
		{
			return false;
		}
		if (!dx_.Equals(other.dx_))
		{
			return false;
		}
		if (!dy_.Equals(other.dy_))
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
		if (HasWidth)
		{
			num ^= Width.GetHashCode();
		}
		if (HasHeight)
		{
			num ^= Height.GetHashCode();
		}
		num ^= ((object)dx_).GetHashCode();
		num ^= ((object)dy_).GetHashCode();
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
		if (HasWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(Width);
		}
		if (HasHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(Height);
		}
		dx_.WriteTo(ref output, _repeated_dx_codec);
		dy_.WriteTo(ref output, _repeated_dy_codec);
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
		if (HasWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (HasHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Height);
		}
		num += dx_.CalculateSize(_repeated_dx_codec);
		num += dy_.CalculateSize(_repeated_dy_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OpticalFlowFieldData other)
	{
		if (other != null)
		{
			if (other.HasWidth)
			{
				Width = other.Width;
			}
			if (other.HasHeight)
			{
				Height = other.Height;
			}
			dx_.Add((IEnumerable<float>)other.dx_);
			dy_.Add((IEnumerable<float>)other.dy_);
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
				Width = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				Height = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
			case 29u:
				dx_.AddEntriesFrom(ref input, _repeated_dx_codec);
				break;
			case 34u:
			case 37u:
				dy_.AddEntriesFrom(ref input, _repeated_dy_codec);
				break;
			}
		}
	}
}
