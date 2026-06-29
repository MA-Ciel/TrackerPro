using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SalientPointFrame : IExtendableMessage<SalientPointFrame>, IMessage<SalientPointFrame>, IMessage, IEquatable<SalientPointFrame>, IDeepCloneable<SalientPointFrame>, IBufferMessage
{
	private static readonly MessageParser<SalientPointFrame> _parser = new MessageParser<SalientPointFrame>((Func<SalientPointFrame>)(() => new SalientPointFrame()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<SalientPointFrame> _extensions;

	public const int PointFieldNumber = 1;

	private static readonly FieldCodec<SalientPoint> _repeated_point_codec = FieldCodec.ForMessage<SalientPoint>(10u, SalientPoint.Parser);

	private readonly RepeatedField<SalientPoint> point_ = new RepeatedField<SalientPoint>();

	private ExtensionSet<SalientPointFrame> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SalientPointFrame> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SalientPoint> Point => point_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SalientPointFrame()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SalientPointFrame(SalientPointFrame other)
		: this()
	{
		point_ = other.point_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<SalientPointFrame>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SalientPointFrame Clone()
	{
		return new SalientPointFrame(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SalientPointFrame);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SalientPointFrame other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!point_.Equals(other.point_))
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
		num ^= ((object)point_).GetHashCode();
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
		point_.WriteTo(ref output, _repeated_point_codec);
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
		num += point_.CalculateSize(_repeated_point_codec);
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
	public void MergeFrom(SalientPointFrame other)
	{
		if (other != null)
		{
			point_.Add((IEnumerable<SalientPoint>)other.point_);
			ExtensionSet.MergeFrom<SalientPointFrame>(ref _extensions, other._extensions);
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
			if (num != 10)
			{
				if (!ExtensionSet.TryMergeFieldFrom<SalientPointFrame>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
			}
			else
			{
				point_.AddEntriesFrom(ref input, _repeated_point_codec);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<SalientPointFrame, TValue> extension)
	{
		return ExtensionSet.Get<SalientPointFrame, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<SalientPointFrame, TValue> extension)
	{
		return ExtensionSet.Get<SalientPointFrame, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<SalientPointFrame, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<SalientPointFrame, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<SalientPointFrame, TValue> extension, TValue value)
	{
		ExtensionSet.Set<SalientPointFrame, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<SalientPointFrame, TValue> extension)
	{
		return ExtensionSet.Has<SalientPointFrame, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<SalientPointFrame, TValue> extension)
	{
		ExtensionSet.Clear<SalientPointFrame, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<SalientPointFrame, TValue> extension)
	{
		ExtensionSet.Clear<SalientPointFrame, TValue>(ref _extensions, extension);
	}
}
