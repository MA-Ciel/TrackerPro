using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LandmarksToDetectionCalculatorOptions : IMessage<LandmarksToDetectionCalculatorOptions>, IMessage, IEquatable<LandmarksToDetectionCalculatorOptions>, IDeepCloneable<LandmarksToDetectionCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LandmarksToDetectionCalculatorOptions> Ext = new Extension<CalculatorOptions, LandmarksToDetectionCalculatorOptions>(260199669, FieldCodec.ForMessage<LandmarksToDetectionCalculatorOptions>(2081597354u, Parser));
	}

	private static readonly MessageParser<LandmarksToDetectionCalculatorOptions> _parser = new MessageParser<LandmarksToDetectionCalculatorOptions>((Func<LandmarksToDetectionCalculatorOptions>)(() => new LandmarksToDetectionCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int SelectedLandmarkIndicesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_selectedLandmarkIndices_codec = FieldCodec.ForInt32(8u);

	private readonly RepeatedField<int> selectedLandmarkIndices_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LandmarksToDetectionCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarksToDetectionCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectedLandmarkIndices => selectedLandmarkIndices_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToDetectionCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToDetectionCalculatorOptions(LandmarksToDetectionCalculatorOptions other)
		: this()
	{
		selectedLandmarkIndices_ = other.selectedLandmarkIndices_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksToDetectionCalculatorOptions Clone()
	{
		return new LandmarksToDetectionCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LandmarksToDetectionCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandmarksToDetectionCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!selectedLandmarkIndices_.Equals(other.selectedLandmarkIndices_))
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
		num ^= ((object)selectedLandmarkIndices_).GetHashCode();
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
		selectedLandmarkIndices_.WriteTo(ref output, _repeated_selectedLandmarkIndices_codec);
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
		num += selectedLandmarkIndices_.CalculateSize(_repeated_selectedLandmarkIndices_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LandmarksToDetectionCalculatorOptions other)
	{
		if (other != null)
		{
			selectedLandmarkIndices_.Add((IEnumerable<int>)other.selectedLandmarkIndices_);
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
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				selectedLandmarkIndices_.AddEntriesFrom(ref input, _repeated_selectedLandmarkIndices_codec);
			}
		}
	}
}
