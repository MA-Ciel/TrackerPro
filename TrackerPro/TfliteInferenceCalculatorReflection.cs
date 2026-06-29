using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TfliteInferenceCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TfliteInferenceCalculatorReflection()
	{
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj5tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGZsaXRlL3RmbGl0ZV9pbmZlcmVu" + "Y2VfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJh" + "bWV3b3JrL2NhbGN1bGF0b3IucHJvdG8i+wgKIFRmTGl0ZUluZmVyZW5jZUNh" + "bGN1bGF0b3JPcHRpb25zEhIKCm1vZGVsX3BhdGgYASABKAkSGgoHdXNlX2dw" + "dRgCIAEoCDoFZmFsc2VCAhgBEhwKCXVzZV9ubmFwaRgDIAEoCDoFZmFsc2VC" + "AhgBEhoKDmNwdV9udW1fdGhyZWFkGAQgASgFOgItMRJGCghkZWxlZ2F0ZRgF" + "IAEoCzI0Lm1lZGlhcGlwZS5UZkxpdGVJbmZlcmVuY2VDYWxjdWxhdG9yT3B0" + "aW9ucy5EZWxlZ2F0ZRrJBgoIRGVsZWdhdGUSTQoGdGZsaXRlGAEgASgLMjsu" + "bWVkaWFwaXBlLlRmTGl0ZUluZmVyZW5jZUNhbGN1bGF0b3JPcHRpb25zLkRl" + "bGVnYXRlLlRmTGl0ZUgAEkcKA2dwdRgCIAEoCzI4Lm1lZGlhcGlwZS5UZkxp" + "dGVJbmZlcmVuY2VDYWxjdWxhdG9yT3B0aW9ucy5EZWxlZ2F0ZS5HcHVIABJL" + "CgVubmFwaRgDIAEoCzI6Lm1lZGlhcGlwZS5UZkxpdGVJbmZlcmVuY2VDYWxj" + "dWxhdG9yT3B0aW9ucy5EZWxlZ2F0ZS5ObmFwaUgAEk8KB3hubnBhY2sYBCAB" + "KAsyPC5tZWRpYXBpcGUuVGZMaXRlSW5mZXJlbmNlQ2FsY3VsYXRvck9wdGlv" + "bnMuRGVsZWdhdGUuWG5ucGFja0gAGggKBlRmTGl0ZRqbAwoDR3B1EiMKFHVz" + "ZV9hZHZhbmNlZF9ncHVfYXBpGAEgASgIOgVmYWxzZRJOCgNhcGkYBCABKA4y" + "PC5tZWRpYXBpcGUuVGZMaXRlSW5mZXJlbmNlQ2FsY3VsYXRvck9wdGlvbnMu" + "RGVsZWdhdGUuR3B1LkFwaToDQU5ZEiIKFGFsbG93X3ByZWNpc2lvbl9sb3Nz" + "GAMgASgIOgR0cnVlEhoKEmNhY2hlZF9rZXJuZWxfcGF0aBgCIAEoCRJnCgV1" + "c2FnZRgFIAEoDjJHLm1lZGlhcGlwZS5UZkxpdGVJbmZlcmVuY2VDYWxjdWxh" + "dG9yT3B0aW9ucy5EZWxlZ2F0ZS5HcHUuSW5mZXJlbmNlVXNhZ2U6D1NVU1RB" + "SU5FRF9TUEVFRCImCgNBcGkSBwoDQU5ZEAASCgoGT1BFTkdMEAESCgoGT1BF" + "TkNMEAIiTgoOSW5mZXJlbmNlVXNhZ2USDwoLVU5TUEVDSUZJRUQQABIWChJG" + "QVNUX1NJTkdMRV9BTlNXRVIQARITCg9TVVNUQUlORURfU1BFRUQQAhovCgVO" + "bmFwaRIRCgljYWNoZV9kaXIYASABKAkSEwoLbW9kZWxfdG9rZW4YAiABKAka" + "IgoHWG5ucGFjaxIXCgtudW1fdGhyZWFkcxgBIAEoBToCLTFCCgoIZGVsZWdh" + "dGUyWQoDZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGM2Pwm8g" + "ASgLMisubWVkaWFwaXBlLlRmTGl0ZUluZmVyZW5jZUNhbGN1bGF0b3JPcHRp" + "b25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TfLiteInferenceCalculatorOptions), (MessageParser)(object)TfLiteInferenceCalculatorOptions.Parser, new string[5] { "ModelPath", "UseGpu", "UseNnapi", "CpuNumThread", "Delegate" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)TfLiteInferenceCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(TfLiteInferenceCalculatorOptions.Types.Delegate), (MessageParser)(object)TfLiteInferenceCalculatorOptions.Types.Delegate.Parser, new string[4] { "Tflite", "Gpu", "Nnapi", "Xnnpack" }, new string[1] { "Delegate" }, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[4]
				{
					new GeneratedClrTypeInfo(typeof(TfLiteInferenceCalculatorOptions.Types.Delegate.Types.TfLite), (MessageParser)(object)TfLiteInferenceCalculatorOptions.Types.Delegate.Types.TfLite.Parser, (string[])null, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
					new GeneratedClrTypeInfo(typeof(TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Gpu), (MessageParser)(object)TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Gpu.Parser, new string[5] { "UseAdvancedGpuApi", "Api", "AllowPrecisionLoss", "CachedKernelPath", "Usage" }, (string[])null, new Type[2]
					{
						typeof(TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Gpu.Types.Api),
						typeof(TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Gpu.Types.InferenceUsage)
					}, (Extension[])null, (GeneratedClrTypeInfo[])null),
					new GeneratedClrTypeInfo(typeof(TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Nnapi), (MessageParser)(object)TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Nnapi.Parser, new string[2] { "CacheDir", "ModelToken" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
					new GeneratedClrTypeInfo(typeof(TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Xnnpack), (MessageParser)(object)TfLiteInferenceCalculatorOptions.Types.Delegate.Types.Xnnpack.Parser, new string[1] { "NumThreads" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
				})
			})
		}));
	}
}
