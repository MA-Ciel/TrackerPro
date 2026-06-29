using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GateCalculatorOptions : IMessage<GateCalculatorOptions>, IMessage, IEquatable<GateCalculatorOptions>, IDeepCloneable<GateCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum GateState
		{
			[OriginalName("UNSPECIFIED")]
			Unspecified,
			[OriginalName("GATE_UNINITIALIZED")]
			GateUninitialized,
			[OriginalName("GATE_ALLOW")]
			GateAllow,
			[OriginalName("GATE_DISALLOW")]
			GateDisallow
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, GateCalculatorOptions> Ext = new Extension<CalculatorOptions, GateCalculatorOptions>(261754847, FieldCodec.ForMessage<GateCalculatorOptions>(2094038778u, Parser));
	}

	private static readonly MessageParser<GateCalculatorOptions> _parser = new MessageParser<GateCalculatorOptions>((Func<GateCalculatorOptions>)(() => new GateCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EmptyPacketsAsAllowFieldNumber = 1;

	private static readonly bool EmptyPacketsAsAllowDefaultValue = false;

	private bool emptyPacketsAsAllow_;

	public const int AllowFieldNumber = 2;

	private static readonly bool AllowDefaultValue = false;

	private bool allow_;

	public const int InitialGateStateFieldNumber = 3;

	private static readonly Types.GateState InitialGateStateDefaultValue = Types.GateState.GateUninitialized;

	private Types.GateState initialGateState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GateCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GateCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EmptyPacketsAsAllow
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return emptyPacketsAsAllow_;
			}
			return EmptyPacketsAsAllowDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			emptyPacketsAsAllow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEmptyPacketsAsAllow => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Allow
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return allow_;
			}
			return AllowDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			allow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAllow => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.GateState InitialGateState
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return initialGateState_;
			}
			return InitialGateStateDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			initialGateState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInitialGateState => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GateCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GateCalculatorOptions(GateCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		emptyPacketsAsAllow_ = other.emptyPacketsAsAllow_;
		allow_ = other.allow_;
		initialGateState_ = other.initialGateState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GateCalculatorOptions Clone()
	{
		return new GateCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEmptyPacketsAsAllow()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAllow()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInitialGateState()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GateCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GateCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EmptyPacketsAsAllow != other.EmptyPacketsAsAllow)
		{
			return false;
		}
		if (Allow != other.Allow)
		{
			return false;
		}
		if (InitialGateState != other.InitialGateState)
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
		if (HasEmptyPacketsAsAllow)
		{
			num ^= EmptyPacketsAsAllow.GetHashCode();
		}
		if (HasAllow)
		{
			num ^= Allow.GetHashCode();
		}
		if (HasInitialGateState)
		{
			num ^= InitialGateState.GetHashCode();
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
		if (HasEmptyPacketsAsAllow)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(EmptyPacketsAsAllow);
		}
		if (HasAllow)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(Allow);
		}
		if (HasInitialGateState)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteEnum((int)InitialGateState);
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
		if (HasEmptyPacketsAsAllow)
		{
			num += 2;
		}
		if (HasAllow)
		{
			num += 2;
		}
		if (HasInitialGateState)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InitialGateState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GateCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasEmptyPacketsAsAllow)
			{
				EmptyPacketsAsAllow = other.EmptyPacketsAsAllow;
			}
			if (other.HasAllow)
			{
				Allow = other.Allow;
			}
			if (other.HasInitialGateState)
			{
				InitialGateState = other.InitialGateState;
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
				EmptyPacketsAsAllow = ((ParseContext)(ref input)).ReadBool();
				break;
			case 16u:
				Allow = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				InitialGateState = (Types.GateState)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
