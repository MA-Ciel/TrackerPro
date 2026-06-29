using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FrameSelectionSolutionEvaluatorOptions : IExtendableMessage<FrameSelectionSolutionEvaluatorOptions>, IMessage<FrameSelectionSolutionEvaluatorOptions>, IMessage, IEquatable<FrameSelectionSolutionEvaluatorOptions>, IDeepCloneable<FrameSelectionSolutionEvaluatorOptions>, IBufferMessage
{
	private static readonly MessageParser<FrameSelectionSolutionEvaluatorOptions> _parser = new MessageParser<FrameSelectionSolutionEvaluatorOptions>((Func<FrameSelectionSolutionEvaluatorOptions>)(() => new FrameSelectionSolutionEvaluatorOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<FrameSelectionSolutionEvaluatorOptions> _extensions;

	private ExtensionSet<FrameSelectionSolutionEvaluatorOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FrameSelectionSolutionEvaluatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FrameSelectionSolutionEvaluatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorOptions(FrameSelectionSolutionEvaluatorOptions other)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<FrameSelectionSolutionEvaluatorOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorOptions Clone()
	{
		return new FrameSelectionSolutionEvaluatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FrameSelectionSolutionEvaluatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FrameSelectionSolutionEvaluatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
	public void MergeFrom(FrameSelectionSolutionEvaluatorOptions other)
	{
		if (other != null)
		{
			ExtensionSet.MergeFrom<FrameSelectionSolutionEvaluatorOptions>(ref _extensions, other._extensions);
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
		while (((ParseContext)(ref input)).ReadTag() != 0)
		{
			if (!ExtensionSet.TryMergeFieldFrom<FrameSelectionSolutionEvaluatorOptions>(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<FrameSelectionSolutionEvaluatorOptions, TValue> extension)
	{
		return ExtensionSet.Get<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FrameSelectionSolutionEvaluatorOptions, TValue> extension)
	{
		return ExtensionSet.Get<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FrameSelectionSolutionEvaluatorOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<FrameSelectionSolutionEvaluatorOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<FrameSelectionSolutionEvaluatorOptions, TValue> extension)
	{
		return ExtensionSet.Has<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<FrameSelectionSolutionEvaluatorOptions, TValue> extension)
	{
		ExtensionSet.Clear<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<FrameSelectionSolutionEvaluatorOptions, TValue> extension)
	{
		ExtensionSet.Clear<FrameSelectionSolutionEvaluatorOptions, TValue>(ref _extensions, extension);
	}
}
