using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class VisibilityCopyCalculatorOptions : IMessage<VisibilityCopyCalculatorOptions>, IMessage, IEquatable<VisibilityCopyCalculatorOptions>, IDeepCloneable<VisibilityCopyCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, VisibilityCopyCalculatorOptions> Ext = new Extension<CalculatorOptions, VisibilityCopyCalculatorOptions>(363728421, FieldCodec.ForMessage<VisibilityCopyCalculatorOptions>(2909827370u, Parser));
	}

	private static readonly MessageParser<VisibilityCopyCalculatorOptions> _parser = new MessageParser<VisibilityCopyCalculatorOptions>((Func<VisibilityCopyCalculatorOptions>)(() => new VisibilityCopyCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CopyVisibilityFieldNumber = 1;

	private static readonly bool CopyVisibilityDefaultValue = true;

	private bool copyVisibility_;

	public const int CopyPresenceFieldNumber = 2;

	private static readonly bool CopyPresenceDefaultValue = true;

	private bool copyPresence_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VisibilityCopyCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => VisibilityCopyCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CopyVisibility
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return copyVisibility_;
			}
			return CopyVisibilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			copyVisibility_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCopyVisibility => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CopyPresence
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return copyPresence_;
			}
			return CopyPresenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			copyPresence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCopyPresence => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisibilityCopyCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisibilityCopyCalculatorOptions(VisibilityCopyCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		copyVisibility_ = other.copyVisibility_;
		copyPresence_ = other.copyPresence_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisibilityCopyCalculatorOptions Clone()
	{
		return new VisibilityCopyCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCopyVisibility()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCopyPresence()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisibilityCopyCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisibilityCopyCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CopyVisibility != other.CopyVisibility)
		{
			return false;
		}
		if (CopyPresence != other.CopyPresence)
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
		if (HasCopyVisibility)
		{
			num ^= CopyVisibility.GetHashCode();
		}
		if (HasCopyPresence)
		{
			num ^= CopyPresence.GetHashCode();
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
		if (HasCopyVisibility)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(CopyVisibility);
		}
		if (HasCopyPresence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(CopyPresence);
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
		if (HasCopyVisibility)
		{
			num += 2;
		}
		if (HasCopyPresence)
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
	public void MergeFrom(VisibilityCopyCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasCopyVisibility)
			{
				CopyVisibility = other.CopyVisibility;
			}
			if (other.HasCopyPresence)
			{
				CopyPresence = other.CopyPresence;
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
				CopyVisibility = ((ParseContext)(ref input)).ReadBool();
				break;
			case 16u:
				CopyPresence = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
