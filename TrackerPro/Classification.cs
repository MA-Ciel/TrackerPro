using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Classification : IMessage<Classification>, IMessage, IEquatable<Classification>, IDeepCloneable<Classification>, IBufferMessage
{
	private static readonly MessageParser<Classification> _parser = new MessageParser<Classification>((Func<Classification>)(() => new Classification()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IndexFieldNumber = 1;

	private static readonly int IndexDefaultValue = 0;

	private int index_;

	public const int ScoreFieldNumber = 2;

	private static readonly float ScoreDefaultValue = 0f;

	private float score_;

	public const int LabelFieldNumber = 3;

	private static readonly string LabelDefaultValue = "";

	private string label_;

	public const int DisplayNameFieldNumber = 4;

	private static readonly string DisplayNameDefaultValue = "";

	private string displayName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Classification> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ClassificationReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return index_;
			}
			return IndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIndex => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Score
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return score_;
			}
			return ScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScore => (_hasBits0 & 2) != 0;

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
	public string DisplayName
	{
		get
		{
			return displayName_ ?? DisplayNameDefaultValue;
		}
		set
		{
			displayName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDisplayName => displayName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Classification()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Classification(Classification other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		index_ = other.index_;
		score_ = other.score_;
		label_ = other.label_;
		displayName_ = other.displayName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Classification Clone()
	{
		return new Classification(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIndex()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScore()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
		label_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDisplayName()
	{
		displayName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Classification);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Classification other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Score, other.Score))
		{
			return false;
		}
		if (Label != other.Label)
		{
			return false;
		}
		if (DisplayName != other.DisplayName)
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
		if (HasIndex)
		{
			num ^= Index.GetHashCode();
		}
		if (HasScore)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Score);
		}
		if (HasLabel)
		{
			num ^= Label.GetHashCode();
		}
		if (HasDisplayName)
		{
			num ^= DisplayName.GetHashCode();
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
		if (HasIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(Index);
		}
		if (HasScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Score);
		}
		if (HasLabel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteString(Label);
		}
		if (HasDisplayName)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteString(DisplayName);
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
		if (HasIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (HasScore)
		{
			num += 5;
		}
		if (HasLabel)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Label);
		}
		if (HasDisplayName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DisplayName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Classification other)
	{
		if (other != null)
		{
			if (other.HasIndex)
			{
				Index = other.Index;
			}
			if (other.HasScore)
			{
				Score = other.Score;
			}
			if (other.HasLabel)
			{
				Label = other.Label;
			}
			if (other.HasDisplayName)
			{
				DisplayName = other.DisplayName;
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
				Index = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 21u:
				Score = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 26u:
				Label = ((ParseContext)(ref input)).ReadString();
				break;
			case 34u:
				DisplayName = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
