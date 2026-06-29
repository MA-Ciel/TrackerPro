using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MixtureHomography : IMessage<MixtureHomography>, IMessage, IEquatable<MixtureHomography>, IDeepCloneable<MixtureHomography>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum VariableDOF
		{
			[OriginalName("ALL_DOF")]
			AllDof,
			[OriginalName("TRANSLATION_DOF")]
			TranslationDof,
			[OriginalName("SKEW_ROTATION_DOF")]
			SkewRotationDof,
			[OriginalName("CONST_DOF")]
			ConstDof
		}
	}

	private static readonly MessageParser<MixtureHomography> _parser = new MessageParser<MixtureHomography>((Func<MixtureHomography>)(() => new MixtureHomography()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ModelFieldNumber = 1;

	private static readonly FieldCodec<Homography> _repeated_model_codec = FieldCodec.ForMessage<Homography>(10u, Homography.Parser);

	private readonly RepeatedField<Homography> model_ = new RepeatedField<Homography>();

	public const int DofFieldNumber = 2;

	private static readonly Types.VariableDOF DofDefaultValue = Types.VariableDOF.AllDof;

	private Types.VariableDOF dof_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MixtureHomography> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionModelsReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Homography> Model => model_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.VariableDOF Dof
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return dof_;
			}
			return DofDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			dof_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDof => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixtureHomography()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixtureHomography(MixtureHomography other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		model_ = other.model_.Clone();
		dof_ = other.dof_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixtureHomography Clone()
	{
		return new MixtureHomography(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDof()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MixtureHomography);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MixtureHomography other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!model_.Equals(other.model_))
		{
			return false;
		}
		if (Dof != other.Dof)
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
		num ^= ((object)model_).GetHashCode();
		if (HasDof)
		{
			num ^= Dof.GetHashCode();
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
		model_.WriteTo(ref output, _repeated_model_codec);
		if (HasDof)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteEnum((int)Dof);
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
		num += model_.CalculateSize(_repeated_model_codec);
		if (HasDof)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Dof);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MixtureHomography other)
	{
		if (other != null)
		{
			model_.Add((IEnumerable<Homography>)other.model_);
			if (other.HasDof)
			{
				Dof = other.Dof;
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
				model_.AddEntriesFrom(ref input, _repeated_model_codec);
				break;
			case 16u:
				Dof = (Types.VariableDOF)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
