using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class CalculatorOptions : IExtendableMessage<CalculatorOptions>, IMessage<CalculatorOptions>, IMessage, IEquatable<CalculatorOptions>, IDeepCloneable<CalculatorOptions>, IBufferMessage
{
	private static readonly MessageParser<CalculatorOptions> _parser = new MessageParser<CalculatorOptions>((Func<CalculatorOptions>)(() => new CalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<CalculatorOptions> _extensions;

	private int _hasBits0;

	public const int MergeFieldsFieldNumber = 1;

	private static readonly bool MergeFieldsDefaultValue = false;

	private bool mergeFields_;

	private ExtensionSet<CalculatorOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorOptionsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MergeFields
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return mergeFields_;
			}
			return MergeFieldsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			mergeFields_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMergeFields => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorOptions(CalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		mergeFields_ = other.mergeFields_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<CalculatorOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorOptions Clone()
	{
		return new CalculatorOptions(this);
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMergeFields()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MergeFields != other.MergeFields)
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
		if (HasMergeFields)
		{
			num ^= MergeFields.GetHashCode();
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
		if (HasMergeFields)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(MergeFields);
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
		if (HasMergeFields)
		{
			num += 2;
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
	public void MergeFrom(CalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMergeFields)
			{
				MergeFields = other.MergeFields;
			}
			ExtensionSet.MergeFrom<CalculatorOptions>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<CalculatorOptions>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
			}
			else
			{
				MergeFields = ((ParseContext)(ref input)).ReadBool();
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<CalculatorOptions, TValue> extension)
	{
		return ExtensionSet.Get<CalculatorOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<CalculatorOptions, TValue> extension)
	{
		return ExtensionSet.Get<CalculatorOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<CalculatorOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<CalculatorOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<CalculatorOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<CalculatorOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<CalculatorOptions, TValue> extension)
	{
		return ExtensionSet.Has<CalculatorOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<CalculatorOptions, TValue> extension)
	{
		ExtensionSet.Clear<CalculatorOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<CalculatorOptions, TValue> extension)
	{
		ExtensionSet.Clear<CalculatorOptions, TValue>(ref _extensions, extension);
	}
}
