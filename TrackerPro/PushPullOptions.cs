using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PushPullOptions : IExtendableMessage<PushPullOptions>, IMessage<PushPullOptions>, IMessage, IEquatable<PushPullOptions>, IDeepCloneable<PushPullOptions>, IBufferMessage
{
	private static readonly MessageParser<PushPullOptions> _parser = new MessageParser<PushPullOptions>((Func<PushPullOptions>)(() => new PushPullOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<PushPullOptions> _extensions;

	private int _hasBits0;

	public const int BilateralSigmaFieldNumber = 1;

	private static readonly float BilateralSigmaDefaultValue = 20f;

	private float bilateralSigma_;

	public const int PullPropagationScaleFieldNumber = 3;

	private static readonly float PullPropagationScaleDefaultValue = 8f;

	private float pullPropagationScale_;

	public const int PushPropagationScaleFieldNumber = 4;

	private static readonly float PushPropagationScaleDefaultValue = 8f;

	private float pushPropagationScale_;

	public const int PullBilateralScaleFieldNumber = 5;

	private static readonly float PullBilateralScaleDefaultValue = 0.7f;

	private float pullBilateralScale_;

	public const int PushBilateralScaleFieldNumber = 6;

	private static readonly float PushBilateralScaleDefaultValue = 0.9f;

	private float pushBilateralScale_;

	private ExtensionSet<PushPullOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PushPullOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PushPullFilteringReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BilateralSigma
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return bilateralSigma_;
			}
			return BilateralSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			bilateralSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBilateralSigma => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PullPropagationScale
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return pullPropagationScale_;
			}
			return PullPropagationScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			pullPropagationScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPullPropagationScale => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PushPropagationScale
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return pushPropagationScale_;
			}
			return PushPropagationScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			pushPropagationScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPushPropagationScale => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PullBilateralScale
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return pullBilateralScale_;
			}
			return PullBilateralScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			pullBilateralScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPullBilateralScale => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PushBilateralScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return pushBilateralScale_;
			}
			return PushBilateralScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			pushBilateralScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPushBilateralScale => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PushPullOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PushPullOptions(PushPullOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		bilateralSigma_ = other.bilateralSigma_;
		pullPropagationScale_ = other.pullPropagationScale_;
		pushPropagationScale_ = other.pushPropagationScale_;
		pullBilateralScale_ = other.pullBilateralScale_;
		pushBilateralScale_ = other.pushBilateralScale_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<PushPullOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PushPullOptions Clone()
	{
		return new PushPullOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBilateralSigma()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPullPropagationScale()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPushPropagationScale()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPullBilateralScale()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPushBilateralScale()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PushPullOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PushPullOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BilateralSigma, other.BilateralSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PullPropagationScale, other.PullPropagationScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PushPropagationScale, other.PushPropagationScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PullBilateralScale, other.PullBilateralScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PushBilateralScale, other.PushBilateralScale))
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
		if (HasBilateralSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BilateralSigma);
		}
		if (HasPullPropagationScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PullPropagationScale);
		}
		if (HasPushPropagationScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PushPropagationScale);
		}
		if (HasPullBilateralScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PullBilateralScale);
		}
		if (HasPushBilateralScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PushBilateralScale);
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
		if (HasBilateralSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(BilateralSigma);
		}
		if (HasPullPropagationScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(PullPropagationScale);
		}
		if (HasPushPropagationScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(PushPropagationScale);
		}
		if (HasPullBilateralScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(PullBilateralScale);
		}
		if (HasPushBilateralScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(PushBilateralScale);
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
		if (HasBilateralSigma)
		{
			num += 5;
		}
		if (HasPullPropagationScale)
		{
			num += 5;
		}
		if (HasPushPropagationScale)
		{
			num += 5;
		}
		if (HasPullBilateralScale)
		{
			num += 5;
		}
		if (HasPushBilateralScale)
		{
			num += 5;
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
	public void MergeFrom(PushPullOptions other)
	{
		if (other != null)
		{
			if (other.HasBilateralSigma)
			{
				BilateralSigma = other.BilateralSigma;
			}
			if (other.HasPullPropagationScale)
			{
				PullPropagationScale = other.PullPropagationScale;
			}
			if (other.HasPushPropagationScale)
			{
				PushPropagationScale = other.PushPropagationScale;
			}
			if (other.HasPullBilateralScale)
			{
				PullBilateralScale = other.PullBilateralScale;
			}
			if (other.HasPushBilateralScale)
			{
				PushBilateralScale = other.PushBilateralScale;
			}
			ExtensionSet.MergeFrom<PushPullOptions>(ref _extensions, other._extensions);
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
			case 13u:
				BilateralSigma = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 29u:
				PullPropagationScale = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 37u:
				PushPropagationScale = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 45u:
				PullBilateralScale = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 53u:
				PushBilateralScale = ((ParseContext)(ref input)).ReadFloat();
				continue;
			}
			if (!ExtensionSet.TryMergeFieldFrom<PushPullOptions>(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<PushPullOptions, TValue> extension)
	{
		return ExtensionSet.Get<PushPullOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<PushPullOptions, TValue> extension)
	{
		return ExtensionSet.Get<PushPullOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<PushPullOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<PushPullOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<PushPullOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<PushPullOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<PushPullOptions, TValue> extension)
	{
		return ExtensionSet.Has<PushPullOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<PushPullOptions, TValue> extension)
	{
		ExtensionSet.Clear<PushPullOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<PushPullOptions, TValue> extension)
	{
		ExtensionSet.Clear<PushPullOptions, TValue>(ref _extensions, extension);
	}
}
