using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MotionBoxInternalState : IMessage<MotionBoxInternalState>, IMessage, IEquatable<MotionBoxInternalState>, IDeepCloneable<MotionBoxInternalState>, IBufferMessage
{
	private static readonly MessageParser<MotionBoxInternalState> _parser = new MessageParser<MotionBoxInternalState>((Func<MotionBoxInternalState>)(() => new MotionBoxInternalState()));

	private UnknownFieldSet _unknownFields;

	public const int PosXFieldNumber = 1;

	private static readonly FieldCodec<float> _repeated_posX_codec = FieldCodec.ForFloat(10u);

	private readonly RepeatedField<float> posX_ = new RepeatedField<float>();

	public const int PosYFieldNumber = 2;

	private static readonly FieldCodec<float> _repeated_posY_codec = FieldCodec.ForFloat(18u);

	private readonly RepeatedField<float> posY_ = new RepeatedField<float>();

	public const int DxFieldNumber = 3;

	private static readonly FieldCodec<float> _repeated_dx_codec = FieldCodec.ForFloat(26u);

	private readonly RepeatedField<float> dx_ = new RepeatedField<float>();

	public const int DyFieldNumber = 4;

	private static readonly FieldCodec<float> _repeated_dy_codec = FieldCodec.ForFloat(34u);

	private readonly RepeatedField<float> dy_ = new RepeatedField<float>();

	public const int CameraDxFieldNumber = 5;

	private static readonly FieldCodec<float> _repeated_cameraDx_codec = FieldCodec.ForFloat(42u);

	private readonly RepeatedField<float> cameraDx_ = new RepeatedField<float>();

	public const int CameraDyFieldNumber = 6;

	private static readonly FieldCodec<float> _repeated_cameraDy_codec = FieldCodec.ForFloat(50u);

	private readonly RepeatedField<float> cameraDy_ = new RepeatedField<float>();

	public const int TrackIdFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_trackId_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> trackId_ = new RepeatedField<int>();

	public const int InlierScoreFieldNumber = 8;

	private static readonly FieldCodec<float> _repeated_inlierScore_codec = FieldCodec.ForFloat(66u);

	private readonly RepeatedField<float> inlierScore_ = new RepeatedField<float>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotionBoxInternalState> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TrackingReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> PosX => posX_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> PosY => posY_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> Dx => dx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> Dy => dy_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> CameraDx => cameraDx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> CameraDy => cameraDy_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TrackId => trackId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> InlierScore => inlierScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxInternalState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxInternalState(MotionBoxInternalState other)
		: this()
	{
		posX_ = other.posX_.Clone();
		posY_ = other.posY_.Clone();
		dx_ = other.dx_.Clone();
		dy_ = other.dy_.Clone();
		cameraDx_ = other.cameraDx_.Clone();
		cameraDy_ = other.cameraDy_.Clone();
		trackId_ = other.trackId_.Clone();
		inlierScore_ = other.inlierScore_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxInternalState Clone()
	{
		return new MotionBoxInternalState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotionBoxInternalState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotionBoxInternalState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!posX_.Equals(other.posX_))
		{
			return false;
		}
		if (!posY_.Equals(other.posY_))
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
		if (!cameraDx_.Equals(other.cameraDx_))
		{
			return false;
		}
		if (!cameraDy_.Equals(other.cameraDy_))
		{
			return false;
		}
		if (!trackId_.Equals(other.trackId_))
		{
			return false;
		}
		if (!inlierScore_.Equals(other.inlierScore_))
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
		num ^= ((object)posX_).GetHashCode();
		num ^= ((object)posY_).GetHashCode();
		num ^= ((object)dx_).GetHashCode();
		num ^= ((object)dy_).GetHashCode();
		num ^= ((object)cameraDx_).GetHashCode();
		num ^= ((object)cameraDy_).GetHashCode();
		num ^= ((object)trackId_).GetHashCode();
		num ^= ((object)inlierScore_).GetHashCode();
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
		posX_.WriteTo(ref output, _repeated_posX_codec);
		posY_.WriteTo(ref output, _repeated_posY_codec);
		dx_.WriteTo(ref output, _repeated_dx_codec);
		dy_.WriteTo(ref output, _repeated_dy_codec);
		cameraDx_.WriteTo(ref output, _repeated_cameraDx_codec);
		cameraDy_.WriteTo(ref output, _repeated_cameraDy_codec);
		trackId_.WriteTo(ref output, _repeated_trackId_codec);
		inlierScore_.WriteTo(ref output, _repeated_inlierScore_codec);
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
		num += posX_.CalculateSize(_repeated_posX_codec);
		num += posY_.CalculateSize(_repeated_posY_codec);
		num += dx_.CalculateSize(_repeated_dx_codec);
		num += dy_.CalculateSize(_repeated_dy_codec);
		num += cameraDx_.CalculateSize(_repeated_cameraDx_codec);
		num += cameraDy_.CalculateSize(_repeated_cameraDy_codec);
		num += trackId_.CalculateSize(_repeated_trackId_codec);
		num += inlierScore_.CalculateSize(_repeated_inlierScore_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotionBoxInternalState other)
	{
		if (other != null)
		{
			posX_.Add((IEnumerable<float>)other.posX_);
			posY_.Add((IEnumerable<float>)other.posY_);
			dx_.Add((IEnumerable<float>)other.dx_);
			dy_.Add((IEnumerable<float>)other.dy_);
			cameraDx_.Add((IEnumerable<float>)other.cameraDx_);
			cameraDy_.Add((IEnumerable<float>)other.cameraDy_);
			trackId_.Add((IEnumerable<int>)other.trackId_);
			inlierScore_.Add((IEnumerable<float>)other.inlierScore_);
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
				posX_.AddEntriesFrom(ref input, _repeated_posX_codec);
				break;
			case 18u:
			case 21u:
				posY_.AddEntriesFrom(ref input, _repeated_posY_codec);
				break;
			case 26u:
			case 29u:
				dx_.AddEntriesFrom(ref input, _repeated_dx_codec);
				break;
			case 34u:
			case 37u:
				dy_.AddEntriesFrom(ref input, _repeated_dy_codec);
				break;
			case 42u:
			case 45u:
				cameraDx_.AddEntriesFrom(ref input, _repeated_cameraDx_codec);
				break;
			case 50u:
			case 53u:
				cameraDy_.AddEntriesFrom(ref input, _repeated_cameraDy_codec);
				break;
			case 56u:
			case 58u:
				trackId_.AddEntriesFrom(ref input, _repeated_trackId_codec);
				break;
			case 66u:
			case 69u:
				inlierScore_.AddEntriesFrom(ref input, _repeated_inlierScore_codec);
				break;
			}
		}
	}
}
