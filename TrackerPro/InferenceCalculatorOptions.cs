using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class InferenceCalculatorOptions : IMessage<InferenceCalculatorOptions>, IMessage, IEquatable<InferenceCalculatorOptions>, IDeepCloneable<InferenceCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Delegate : IMessage<Delegate>, IMessage, IEquatable<Delegate>, IDeepCloneable<Delegate>, IBufferMessage
		{
			public enum DelegateOneofCase
			{
				None,
				Tflite,
				Gpu,
				Nnapi,
				Xnnpack
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public sealed class TfLite : IMessage<TfLite>, IMessage, IEquatable<TfLite>, IDeepCloneable<TfLite>, IBufferMessage
				{
					private static readonly MessageParser<TfLite> _parser = new MessageParser<TfLite>((Func<TfLite>)(() => new TfLite()));

					private UnknownFieldSet _unknownFields;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<TfLite> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => Delegate.Descriptor.NestedTypes[0];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public TfLite()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public TfLite(TfLite other)
						: this()
					{
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public TfLite Clone()
					{
						return new TfLite(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as TfLite);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(TfLite other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						return object.Equals(_unknownFields, other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override int GetHashCode()
					{
						int num = 1;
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
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(TfLite other)
					{
						if (other != null)
						{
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
							_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						}
					}
				}

				public sealed class Gpu : IMessage<Gpu>, IMessage, IEquatable<Gpu>, IDeepCloneable<Gpu>, IBufferMessage
				{
					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static class Types
					{
						public enum Api
						{
							[OriginalName("ANY")]
							Any,
							[OriginalName("OPENGL")]
							Opengl,
							[OriginalName("OPENCL")]
							Opencl
						}

						public enum InferenceUsage
						{
							[OriginalName("UNSPECIFIED")]
							Unspecified,
							[OriginalName("FAST_SINGLE_ANSWER")]
							FastSingleAnswer,
							[OriginalName("SUSTAINED_SPEED")]
							SustainedSpeed
						}
					}

					private static readonly MessageParser<Gpu> _parser = new MessageParser<Gpu>((Func<Gpu>)(() => new Gpu()));

					private UnknownFieldSet _unknownFields;

					private int _hasBits0;

					public const int UseAdvancedGpuApiFieldNumber = 1;

					private static readonly bool UseAdvancedGpuApiDefaultValue = false;

					private bool useAdvancedGpuApi_;

					public const int ApiFieldNumber = 4;

					private static readonly Types.Api ApiDefaultValue = Types.Api.Any;

					private Types.Api api_;

					public const int AllowPrecisionLossFieldNumber = 3;

					private static readonly bool AllowPrecisionLossDefaultValue = true;

					private bool allowPrecisionLoss_;

					public const int CachedKernelPathFieldNumber = 2;

					private static readonly string CachedKernelPathDefaultValue = "";

					private string cachedKernelPath_;

					public const int SerializedModelDirFieldNumber = 7;

					private static readonly string SerializedModelDirDefaultValue = "";

					private string serializedModelDir_;

					public const int ModelTokenFieldNumber = 8;

					private static readonly string ModelTokenDefaultValue = "";

					private string modelToken_;

					public const int UsageFieldNumber = 5;

					private static readonly Types.InferenceUsage UsageDefaultValue = Types.InferenceUsage.SustainedSpeed;

					private Types.InferenceUsage usage_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<Gpu> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => Delegate.Descriptor.NestedTypes[1];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool UseAdvancedGpuApi
					{
						get
						{
							if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
							{
								return useAdvancedGpuApi_;
							}
							return UseAdvancedGpuApiDefaultValue;
						}
						set
						{
							_hasBits0 |= 1;
							useAdvancedGpuApi_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasUseAdvancedGpuApi => (_hasBits0 & 1) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Types.Api Api
					{
						get
						{
							if (((uint)_hasBits0 & 4u) != 0)
							{
								return api_;
							}
							return ApiDefaultValue;
						}
						set
						{
							_hasBits0 |= 4;
							api_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasApi => (_hasBits0 & 4) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool AllowPrecisionLoss
					{
						get
						{
							if (((uint)_hasBits0 & 2u) != 0)
							{
								return allowPrecisionLoss_;
							}
							return AllowPrecisionLossDefaultValue;
						}
						set
						{
							_hasBits0 |= 2;
							allowPrecisionLoss_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasAllowPrecisionLoss => (_hasBits0 & 2) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string CachedKernelPath
					{
						get
						{
							return cachedKernelPath_ ?? CachedKernelPathDefaultValue;
						}
						set
						{
							cachedKernelPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasCachedKernelPath => cachedKernelPath_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string SerializedModelDir
					{
						get
						{
							return serializedModelDir_ ?? SerializedModelDirDefaultValue;
						}
						set
						{
							serializedModelDir_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasSerializedModelDir => serializedModelDir_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string ModelToken
					{
						get
						{
							return modelToken_ ?? ModelTokenDefaultValue;
						}
						set
						{
							modelToken_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasModelToken => modelToken_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Types.InferenceUsage Usage
					{
						get
						{
							if (((uint)_hasBits0 & 8u) != 0)
							{
								return usage_;
							}
							return UsageDefaultValue;
						}
						set
						{
							_hasBits0 |= 8;
							usage_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasUsage => (_hasBits0 & 8) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Gpu()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Gpu(Gpu other)
						: this()
					{
						_hasBits0 = other._hasBits0;
						useAdvancedGpuApi_ = other.useAdvancedGpuApi_;
						api_ = other.api_;
						allowPrecisionLoss_ = other.allowPrecisionLoss_;
						cachedKernelPath_ = other.cachedKernelPath_;
						serializedModelDir_ = other.serializedModelDir_;
						modelToken_ = other.modelToken_;
						usage_ = other.usage_;
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Gpu Clone()
					{
						return new Gpu(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearUseAdvancedGpuApi()
					{
						_hasBits0 &= -2;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearApi()
					{
						_hasBits0 &= -5;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearAllowPrecisionLoss()
					{
						_hasBits0 &= -3;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearCachedKernelPath()
					{
						cachedKernelPath_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearSerializedModelDir()
					{
						serializedModelDir_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearModelToken()
					{
						modelToken_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearUsage()
					{
						_hasBits0 &= -9;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as Gpu);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(Gpu other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						if (UseAdvancedGpuApi != other.UseAdvancedGpuApi)
						{
							return false;
						}
						if (Api != other.Api)
						{
							return false;
						}
						if (AllowPrecisionLoss != other.AllowPrecisionLoss)
						{
							return false;
						}
						if (CachedKernelPath != other.CachedKernelPath)
						{
							return false;
						}
						if (SerializedModelDir != other.SerializedModelDir)
						{
							return false;
						}
						if (ModelToken != other.ModelToken)
						{
							return false;
						}
						if (Usage != other.Usage)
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
						if (HasUseAdvancedGpuApi)
						{
							num ^= UseAdvancedGpuApi.GetHashCode();
						}
						if (HasApi)
						{
							num ^= Api.GetHashCode();
						}
						if (HasAllowPrecisionLoss)
						{
							num ^= AllowPrecisionLoss.GetHashCode();
						}
						if (HasCachedKernelPath)
						{
							num ^= CachedKernelPath.GetHashCode();
						}
						if (HasSerializedModelDir)
						{
							num ^= SerializedModelDir.GetHashCode();
						}
						if (HasModelToken)
						{
							num ^= ModelToken.GetHashCode();
						}
						if (HasUsage)
						{
							num ^= Usage.GetHashCode();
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
						if (HasUseAdvancedGpuApi)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)8);
							((WriteContext)(ref output)).WriteBool(UseAdvancedGpuApi);
						}
						if (HasCachedKernelPath)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)18);
							((WriteContext)(ref output)).WriteString(CachedKernelPath);
						}
						if (HasAllowPrecisionLoss)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)24);
							((WriteContext)(ref output)).WriteBool(AllowPrecisionLoss);
						}
						if (HasApi)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)32);
							((WriteContext)(ref output)).WriteEnum((int)Api);
						}
						if (HasUsage)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)40);
							((WriteContext)(ref output)).WriteEnum((int)Usage);
						}
						if (HasSerializedModelDir)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)58);
							((WriteContext)(ref output)).WriteString(SerializedModelDir);
						}
						if (HasModelToken)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)66);
							((WriteContext)(ref output)).WriteString(ModelToken);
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
						if (HasUseAdvancedGpuApi)
						{
							num += 2;
						}
						if (HasApi)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)Api);
						}
						if (HasAllowPrecisionLoss)
						{
							num += 2;
						}
						if (HasCachedKernelPath)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(CachedKernelPath);
						}
						if (HasSerializedModelDir)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(SerializedModelDir);
						}
						if (HasModelToken)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(ModelToken);
						}
						if (HasUsage)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)Usage);
						}
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(Gpu other)
					{
						if (other != null)
						{
							if (other.HasUseAdvancedGpuApi)
							{
								UseAdvancedGpuApi = other.UseAdvancedGpuApi;
							}
							if (other.HasApi)
							{
								Api = other.Api;
							}
							if (other.HasAllowPrecisionLoss)
							{
								AllowPrecisionLoss = other.AllowPrecisionLoss;
							}
							if (other.HasCachedKernelPath)
							{
								CachedKernelPath = other.CachedKernelPath;
							}
							if (other.HasSerializedModelDir)
							{
								SerializedModelDir = other.SerializedModelDir;
							}
							if (other.HasModelToken)
							{
								ModelToken = other.ModelToken;
							}
							if (other.HasUsage)
							{
								Usage = other.Usage;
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
								UseAdvancedGpuApi = ((ParseContext)(ref input)).ReadBool();
								break;
							case 18u:
								CachedKernelPath = ((ParseContext)(ref input)).ReadString();
								break;
							case 24u:
								AllowPrecisionLoss = ((ParseContext)(ref input)).ReadBool();
								break;
							case 32u:
								Api = (Types.Api)((ParseContext)(ref input)).ReadEnum();
								break;
							case 40u:
								Usage = (Types.InferenceUsage)((ParseContext)(ref input)).ReadEnum();
								break;
							case 58u:
								SerializedModelDir = ((ParseContext)(ref input)).ReadString();
								break;
							case 66u:
								ModelToken = ((ParseContext)(ref input)).ReadString();
								break;
							}
						}
					}
				}

				public sealed class Nnapi : IMessage<Nnapi>, IMessage, IEquatable<Nnapi>, IDeepCloneable<Nnapi>, IBufferMessage
				{
					private static readonly MessageParser<Nnapi> _parser = new MessageParser<Nnapi>((Func<Nnapi>)(() => new Nnapi()));

					private UnknownFieldSet _unknownFields;

					public const int CacheDirFieldNumber = 1;

					private static readonly string CacheDirDefaultValue = "";

					private string cacheDir_;

					public const int ModelTokenFieldNumber = 2;

					private static readonly string ModelTokenDefaultValue = "";

					private string modelToken_;

					public const int AcceleratorNameFieldNumber = 3;

					private static readonly string AcceleratorNameDefaultValue = "";

					private string acceleratorName_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<Nnapi> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => Delegate.Descriptor.NestedTypes[2];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string CacheDir
					{
						get
						{
							return cacheDir_ ?? CacheDirDefaultValue;
						}
						set
						{
							cacheDir_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasCacheDir => cacheDir_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string ModelToken
					{
						get
						{
							return modelToken_ ?? ModelTokenDefaultValue;
						}
						set
						{
							modelToken_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasModelToken => modelToken_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string AcceleratorName
					{
						get
						{
							return acceleratorName_ ?? AcceleratorNameDefaultValue;
						}
						set
						{
							acceleratorName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasAcceleratorName => acceleratorName_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Nnapi()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Nnapi(Nnapi other)
						: this()
					{
						cacheDir_ = other.cacheDir_;
						modelToken_ = other.modelToken_;
						acceleratorName_ = other.acceleratorName_;
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Nnapi Clone()
					{
						return new Nnapi(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearCacheDir()
					{
						cacheDir_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearModelToken()
					{
						modelToken_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearAcceleratorName()
					{
						acceleratorName_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as Nnapi);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(Nnapi other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						if (CacheDir != other.CacheDir)
						{
							return false;
						}
						if (ModelToken != other.ModelToken)
						{
							return false;
						}
						if (AcceleratorName != other.AcceleratorName)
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
						if (HasCacheDir)
						{
							num ^= CacheDir.GetHashCode();
						}
						if (HasModelToken)
						{
							num ^= ModelToken.GetHashCode();
						}
						if (HasAcceleratorName)
						{
							num ^= AcceleratorName.GetHashCode();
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
						if (HasCacheDir)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)10);
							((WriteContext)(ref output)).WriteString(CacheDir);
						}
						if (HasModelToken)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)18);
							((WriteContext)(ref output)).WriteString(ModelToken);
						}
						if (HasAcceleratorName)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)26);
							((WriteContext)(ref output)).WriteString(AcceleratorName);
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
						if (HasCacheDir)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(CacheDir);
						}
						if (HasModelToken)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(ModelToken);
						}
						if (HasAcceleratorName)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(AcceleratorName);
						}
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(Nnapi other)
					{
						if (other != null)
						{
							if (other.HasCacheDir)
							{
								CacheDir = other.CacheDir;
							}
							if (other.HasModelToken)
							{
								ModelToken = other.ModelToken;
							}
							if (other.HasAcceleratorName)
							{
								AcceleratorName = other.AcceleratorName;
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
								CacheDir = ((ParseContext)(ref input)).ReadString();
								break;
							case 18u:
								ModelToken = ((ParseContext)(ref input)).ReadString();
								break;
							case 26u:
								AcceleratorName = ((ParseContext)(ref input)).ReadString();
								break;
							}
						}
					}
				}

				public sealed class Xnnpack : IMessage<Xnnpack>, IMessage, IEquatable<Xnnpack>, IDeepCloneable<Xnnpack>, IBufferMessage
				{
					private static readonly MessageParser<Xnnpack> _parser = new MessageParser<Xnnpack>((Func<Xnnpack>)(() => new Xnnpack()));

					private UnknownFieldSet _unknownFields;

					private int _hasBits0;

					public const int NumThreadsFieldNumber = 1;

					private static readonly int NumThreadsDefaultValue = -1;

					private int numThreads_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<Xnnpack> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => Delegate.Descriptor.NestedTypes[3];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int NumThreads
					{
						get
						{
							if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
							{
								return numThreads_;
							}
							return NumThreadsDefaultValue;
						}
						set
						{
							_hasBits0 |= 1;
							numThreads_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasNumThreads => (_hasBits0 & 1) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Xnnpack()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Xnnpack(Xnnpack other)
						: this()
					{
						_hasBits0 = other._hasBits0;
						numThreads_ = other.numThreads_;
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Xnnpack Clone()
					{
						return new Xnnpack(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearNumThreads()
					{
						_hasBits0 &= -2;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as Xnnpack);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(Xnnpack other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						if (NumThreads != other.NumThreads)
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
						if (HasNumThreads)
						{
							num ^= NumThreads.GetHashCode();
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
						if (HasNumThreads)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)8);
							((WriteContext)(ref output)).WriteInt32(NumThreads);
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
						if (HasNumThreads)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(NumThreads);
						}
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(Xnnpack other)
					{
						if (other != null)
						{
							if (other.HasNumThreads)
							{
								NumThreads = other.NumThreads;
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
							if (num != 8)
							{
								_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
							}
							else
							{
								NumThreads = ((ParseContext)(ref input)).ReadInt32();
							}
						}
					}
				}
			}

			private static readonly MessageParser<Delegate> _parser = new MessageParser<Delegate>((Func<Delegate>)(() => new Delegate()));

			private UnknownFieldSet _unknownFields;

			public const int TfliteFieldNumber = 1;

			public const int GpuFieldNumber = 2;

			public const int NnapiFieldNumber = 3;

			public const int XnnpackFieldNumber = 4;

			private object delegate_;

			private DelegateOneofCase delegateCase_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Delegate> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => InferenceCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.TfLite Tflite
			{
				get
				{
					if (delegateCase_ != DelegateOneofCase.Tflite)
					{
						return null;
					}
					return (Types.TfLite)delegate_;
				}
				set
				{
					delegate_ = value;
					delegateCase_ = ((value != null) ? DelegateOneofCase.Tflite : DelegateOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.Gpu Gpu
			{
				get
				{
					if (delegateCase_ != DelegateOneofCase.Gpu)
					{
						return null;
					}
					return (Types.Gpu)delegate_;
				}
				set
				{
					delegate_ = value;
					delegateCase_ = ((value != null) ? DelegateOneofCase.Gpu : DelegateOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.Nnapi Nnapi
			{
				get
				{
					if (delegateCase_ != DelegateOneofCase.Nnapi)
					{
						return null;
					}
					return (Types.Nnapi)delegate_;
				}
				set
				{
					delegate_ = value;
					delegateCase_ = ((value != null) ? DelegateOneofCase.Nnapi : DelegateOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.Xnnpack Xnnpack
			{
				get
				{
					if (delegateCase_ != DelegateOneofCase.Xnnpack)
					{
						return null;
					}
					return (Types.Xnnpack)delegate_;
				}
				set
				{
					delegate_ = value;
					delegateCase_ = ((value != null) ? DelegateOneofCase.Xnnpack : DelegateOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DelegateOneofCase DelegateCase => delegateCase_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Delegate()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Delegate(Delegate other)
				: this()
			{
				switch (other.DelegateCase)
				{
				case DelegateOneofCase.Tflite:
					Tflite = other.Tflite.Clone();
					break;
				case DelegateOneofCase.Gpu:
					Gpu = other.Gpu.Clone();
					break;
				case DelegateOneofCase.Nnapi:
					Nnapi = other.Nnapi.Clone();
					break;
				case DelegateOneofCase.Xnnpack:
					Xnnpack = other.Xnnpack.Clone();
					break;
				}
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Delegate Clone()
			{
				return new Delegate(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDelegate()
			{
				delegateCase_ = DelegateOneofCase.None;
				delegate_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Delegate);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Delegate other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(Tflite, other.Tflite))
				{
					return false;
				}
				if (!object.Equals(Gpu, other.Gpu))
				{
					return false;
				}
				if (!object.Equals(Nnapi, other.Nnapi))
				{
					return false;
				}
				if (!object.Equals(Xnnpack, other.Xnnpack))
				{
					return false;
				}
				if (DelegateCase != other.DelegateCase)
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
				if (delegateCase_ == DelegateOneofCase.Tflite)
				{
					num ^= Tflite.GetHashCode();
				}
				if (delegateCase_ == DelegateOneofCase.Gpu)
				{
					num ^= Gpu.GetHashCode();
				}
				if (delegateCase_ == DelegateOneofCase.Nnapi)
				{
					num ^= Nnapi.GetHashCode();
				}
				if (delegateCase_ == DelegateOneofCase.Xnnpack)
				{
					num ^= Xnnpack.GetHashCode();
				}
				num ^= (int)delegateCase_;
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
				if (delegateCase_ == DelegateOneofCase.Tflite)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Tflite);
				}
				if (delegateCase_ == DelegateOneofCase.Gpu)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)18);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Gpu);
				}
				if (delegateCase_ == DelegateOneofCase.Nnapi)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)26);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Nnapi);
				}
				if (delegateCase_ == DelegateOneofCase.Xnnpack)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)34);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Xnnpack);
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
				if (delegateCase_ == DelegateOneofCase.Tflite)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Tflite);
				}
				if (delegateCase_ == DelegateOneofCase.Gpu)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Gpu);
				}
				if (delegateCase_ == DelegateOneofCase.Nnapi)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Nnapi);
				}
				if (delegateCase_ == DelegateOneofCase.Xnnpack)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Xnnpack);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Delegate other)
			{
				if (other == null)
				{
					return;
				}
				switch (other.DelegateCase)
				{
				case DelegateOneofCase.Tflite:
					if (Tflite == null)
					{
						Tflite = new Types.TfLite();
					}
					Tflite.MergeFrom(other.Tflite);
					break;
				case DelegateOneofCase.Gpu:
					if (Gpu == null)
					{
						Gpu = new Types.Gpu();
					}
					Gpu.MergeFrom(other.Gpu);
					break;
				case DelegateOneofCase.Nnapi:
					if (Nnapi == null)
					{
						Nnapi = new Types.Nnapi();
					}
					Nnapi.MergeFrom(other.Nnapi);
					break;
				case DelegateOneofCase.Xnnpack:
					if (Xnnpack == null)
					{
						Xnnpack = new Types.Xnnpack();
					}
					Xnnpack.MergeFrom(other.Xnnpack);
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
					{
						Types.TfLite tfLite = new Types.TfLite();
						if (delegateCase_ == DelegateOneofCase.Tflite)
						{
							tfLite.MergeFrom(Tflite);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)tfLite);
						Tflite = tfLite;
						break;
					}
					case 18u:
					{
						Types.Gpu gpu = new Types.Gpu();
						if (delegateCase_ == DelegateOneofCase.Gpu)
						{
							gpu.MergeFrom(Gpu);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)gpu);
						Gpu = gpu;
						break;
					}
					case 26u:
					{
						Types.Nnapi nnapi = new Types.Nnapi();
						if (delegateCase_ == DelegateOneofCase.Nnapi)
						{
							nnapi.MergeFrom(Nnapi);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)nnapi);
						Nnapi = nnapi;
						break;
					}
					case 34u:
					{
						Types.Xnnpack xnnpack = new Types.Xnnpack();
						if (delegateCase_ == DelegateOneofCase.Xnnpack)
						{
							xnnpack.MergeFrom(Xnnpack);
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)xnnpack);
						Xnnpack = xnnpack;
						break;
					}
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, InferenceCalculatorOptions> Ext = new Extension<CalculatorOptions, InferenceCalculatorOptions>(336783863, FieldCodec.ForMessage<InferenceCalculatorOptions>(2694270906u, Parser));
	}

	private static readonly MessageParser<InferenceCalculatorOptions> _parser = new MessageParser<InferenceCalculatorOptions>((Func<InferenceCalculatorOptions>)(() => new InferenceCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ModelPathFieldNumber = 1;

	private static readonly string ModelPathDefaultValue = "";

	private string modelPath_;

	public const int UseGpuFieldNumber = 2;

	private static readonly bool UseGpuDefaultValue = false;

	private bool useGpu_;

	public const int UseNnapiFieldNumber = 3;

	private static readonly bool UseNnapiDefaultValue = false;

	private bool useNnapi_;

	public const int CpuNumThreadFieldNumber = 4;

	private static readonly int CpuNumThreadDefaultValue = -1;

	private int cpuNumThread_;

	public const int DelegateFieldNumber = 5;

	private Types.Delegate delegate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InferenceCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => InferenceCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ModelPath
	{
		get
		{
			return modelPath_ ?? ModelPathDefaultValue;
		}
		set
		{
			modelPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasModelPath => modelPath_ != null;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseGpu
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return useGpu_;
			}
			return UseGpuDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			useGpu_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseGpu => (_hasBits0 & 1) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseNnapi
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return useNnapi_;
			}
			return UseNnapiDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			useNnapi_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseNnapi => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CpuNumThread
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return cpuNumThread_;
			}
			return CpuNumThreadDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			cpuNumThread_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCpuNumThread => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Delegate Delegate
	{
		get
		{
			return delegate_;
		}
		set
		{
			delegate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InferenceCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InferenceCalculatorOptions(InferenceCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		modelPath_ = other.modelPath_;
		useGpu_ = other.useGpu_;
		useNnapi_ = other.useNnapi_;
		cpuNumThread_ = other.cpuNumThread_;
		delegate_ = ((other.delegate_ != null) ? other.delegate_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InferenceCalculatorOptions Clone()
	{
		return new InferenceCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearModelPath()
	{
		modelPath_ = null;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseGpu()
	{
		_hasBits0 &= -2;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseNnapi()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCpuNumThread()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InferenceCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InferenceCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelPath != other.ModelPath)
		{
			return false;
		}
		if (UseGpu != other.UseGpu)
		{
			return false;
		}
		if (UseNnapi != other.UseNnapi)
		{
			return false;
		}
		if (CpuNumThread != other.CpuNumThread)
		{
			return false;
		}
		if (!object.Equals(Delegate, other.Delegate))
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
		if (HasModelPath)
		{
			num ^= ModelPath.GetHashCode();
		}
		if (HasUseGpu)
		{
			num ^= UseGpu.GetHashCode();
		}
		if (HasUseNnapi)
		{
			num ^= UseNnapi.GetHashCode();
		}
		if (HasCpuNumThread)
		{
			num ^= CpuNumThread.GetHashCode();
		}
		if (delegate_ != null)
		{
			num ^= Delegate.GetHashCode();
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
		if (HasModelPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(ModelPath);
		}
		if (HasUseGpu)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(UseGpu);
		}
		if (HasUseNnapi)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(UseNnapi);
		}
		if (HasCpuNumThread)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(CpuNumThread);
		}
		if (delegate_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Delegate);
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
		if (HasModelPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModelPath);
		}
		if (HasUseGpu)
		{
			num += 2;
		}
		if (HasUseNnapi)
		{
			num += 2;
		}
		if (HasCpuNumThread)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CpuNumThread);
		}
		if (delegate_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Delegate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InferenceCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasModelPath)
		{
			ModelPath = other.ModelPath;
		}
		if (other.HasUseGpu)
		{
			UseGpu = other.UseGpu;
		}
		if (other.HasUseNnapi)
		{
			UseNnapi = other.UseNnapi;
		}
		if (other.HasCpuNumThread)
		{
			CpuNumThread = other.CpuNumThread;
		}
		if (other.delegate_ != null)
		{
			if (delegate_ == null)
			{
				Delegate = new Types.Delegate();
			}
			Delegate.MergeFrom(other.Delegate);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				ModelPath = ((ParseContext)(ref input)).ReadString();
				break;
			case 16u:
				UseGpu = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				UseNnapi = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				CpuNumThread = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 42u:
				if (delegate_ == null)
				{
					Delegate = new Types.Delegate();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Delegate);
				break;
			}
		}
	}
}
