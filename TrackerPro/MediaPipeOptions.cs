using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MediaPipeOptions : IExtendableMessage<MediaPipeOptions>, IMessage<MediaPipeOptions>, IMessage, IEquatable<MediaPipeOptions>, IDeepCloneable<MediaPipeOptions>, IBufferMessage
{
	private static readonly MessageParser<MediaPipeOptions> _parser = new MessageParser<MediaPipeOptions>((Func<MediaPipeOptions>)(() => new MediaPipeOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<MediaPipeOptions> _extensions;

	private ExtensionSet<MediaPipeOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MediaPipeOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MediapipeOptionsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MediaPipeOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MediaPipeOptions(MediaPipeOptions other)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<MediaPipeOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MediaPipeOptions Clone()
	{
		return new MediaPipeOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MediaPipeOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MediaPipeOptions other)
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
	public void MergeFrom(MediaPipeOptions other)
	{
		if (other != null)
		{
			ExtensionSet.MergeFrom<MediaPipeOptions>(ref _extensions, other._extensions);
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
			if (!ExtensionSet.TryMergeFieldFrom<MediaPipeOptions>(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<MediaPipeOptions, TValue> extension)
	{
		return ExtensionSet.Get<MediaPipeOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<MediaPipeOptions, TValue> extension)
	{
		return ExtensionSet.Get<MediaPipeOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<MediaPipeOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<MediaPipeOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<MediaPipeOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<MediaPipeOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<MediaPipeOptions, TValue> extension)
	{
		return ExtensionSet.Has<MediaPipeOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<MediaPipeOptions, TValue> extension)
	{
		ExtensionSet.Clear<MediaPipeOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<MediaPipeOptions, TValue> extension)
	{
		ExtensionSet.Clear<MediaPipeOptions, TValue>(ref _extensions, extension);
	}
}
