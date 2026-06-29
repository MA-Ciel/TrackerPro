using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class InferenceCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static InferenceCalculatorReflection()
	{
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjdtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGVuc29yL2luZmVyZW5jZV9jYWxj" + "dWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFtZXdvcmsv" + "Y2FsY3VsYXRvci5wcm90bxosbWVkaWFwaXBlL2ZyYW1ld29yay9jYWxjdWxh" + "dG9yX29wdGlvbnMucHJvdG8ikwkKGkluZmVyZW5jZUNhbGN1bGF0b3JPcHRp" + "b25zEhIKCm1vZGVsX3BhdGgYASABKAkSGgoHdXNlX2dwdRgCIAEoCDoFZmFs" + "c2VCAhgBEhwKCXVzZV9ubmFwaRgDIAEoCDoFZmFsc2VCAhgBEhoKDmNwdV9u" + "dW1fdGhyZWFkGAQgASgFOgItMRJACghkZWxlZ2F0ZRgFIAEoCzIuLm1lZGlh" + "cGlwZS5JbmZlcmVuY2VDYWxjdWxhdG9yT3B0aW9ucy5EZWxlZ2F0ZRryBgoI" + "RGVsZWdhdGUSRwoGdGZsaXRlGAEgASgLMjUubWVkaWFwaXBlLkluZmVyZW5j" + "ZUNhbGN1bGF0b3JPcHRpb25zLkRlbGVnYXRlLlRmTGl0ZUgAEkEKA2dwdRgC" + "IAEoCzIyLm1lZGlhcGlwZS5JbmZlcmVuY2VDYWxjdWxhdG9yT3B0aW9ucy5E" + "ZWxlZ2F0ZS5HcHVIABJFCgVubmFwaRgDIAEoCzI0Lm1lZGlhcGlwZS5JbmZl" + "cmVuY2VDYWxjdWxhdG9yT3B0aW9ucy5EZWxlZ2F0ZS5ObmFwaUgAEkkKB3hu" + "bnBhY2sYBCABKAsyNi5tZWRpYXBpcGUuSW5mZXJlbmNlQ2FsY3VsYXRvck9w" + "dGlvbnMuRGVsZWdhdGUuWG5ucGFja0gAGggKBlRmTGl0ZRrCAwoDR3B1EiMK" + "FHVzZV9hZHZhbmNlZF9ncHVfYXBpGAEgASgIOgVmYWxzZRJICgNhcGkYBCAB" + "KA4yNi5tZWRpYXBpcGUuSW5mZXJlbmNlQ2FsY3VsYXRvck9wdGlvbnMuRGVs" + "ZWdhdGUuR3B1LkFwaToDQU5ZEiIKFGFsbG93X3ByZWNpc2lvbl9sb3NzGAMg" + "ASgIOgR0cnVlEhoKEmNhY2hlZF9rZXJuZWxfcGF0aBgCIAEoCRIcChRzZXJp" + "YWxpemVkX21vZGVsX2RpchgHIAEoCRITCgttb2RlbF90b2tlbhgIIAEoCRJh" + "CgV1c2FnZRgFIAEoDjJBLm1lZGlhcGlwZS5JbmZlcmVuY2VDYWxjdWxhdG9y" + "T3B0aW9ucy5EZWxlZ2F0ZS5HcHUuSW5mZXJlbmNlVXNhZ2U6D1NVU1RBSU5F" + "RF9TUEVFRCImCgNBcGkSBwoDQU5ZEAASCgoGT1BFTkdMEAESCgoGT1BFTkNM" + "EAIiTgoOSW5mZXJlbmNlVXNhZ2USDwoLVU5TUEVDSUZJRUQQABIWChJGQVNU" + "X1NJTkdMRV9BTlNXRVIQARITCg9TVVNUQUlORURfU1BFRUQQAhpJCgVObmFw" + "aRIRCgljYWNoZV9kaXIYASABKAkSEwoLbW9kZWxfdG9rZW4YAiABKAkSGAoQ" + "YWNjZWxlcmF0b3JfbmFtZRgDIAEoCRoiCgdYbm5wYWNrEhcKC251bV90aHJl" + "YWRzGAEgASgFOgItMUIKCghkZWxlZ2F0ZTJUCgNleHQSHC5tZWRpYXBpcGUu" + "Q2FsY3VsYXRvck9wdGlvbnMY99PLoAEgASgLMiUubWVkaWFwaXBlLkluZmVy" + "ZW5jZUNhbGN1bGF0b3JPcHRpb25zQkEKJWNvbS5nb29nbGUubWVkaWFwaXBl" + "LmNhbGN1bGF0b3IucHJvdG9CGEluZmVyZW5jZUNhbGN1bGF0b3JQcm90bw=="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			CalculatorOptionsReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(InferenceCalculatorOptions), (MessageParser)(object)InferenceCalculatorOptions.Parser, new string[5] { "ModelPath", "UseGpu", "UseNnapi", "CpuNumThread", "Delegate" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)InferenceCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(InferenceCalculatorOptions.Types.Delegate), (MessageParser)(object)InferenceCalculatorOptions.Types.Delegate.Parser, new string[4] { "Tflite", "Gpu", "Nnapi", "Xnnpack" }, new string[1] { "Delegate" }, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[4]
				{
					new GeneratedClrTypeInfo(typeof(InferenceCalculatorOptions.Types.Delegate.Types.TfLite), (MessageParser)(object)InferenceCalculatorOptions.Types.Delegate.Types.TfLite.Parser, (string[])null, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
					new GeneratedClrTypeInfo(typeof(InferenceCalculatorOptions.Types.Delegate.Types.Gpu), (MessageParser)(object)InferenceCalculatorOptions.Types.Delegate.Types.Gpu.Parser, new string[7] { "UseAdvancedGpuApi", "Api", "AllowPrecisionLoss", "CachedKernelPath", "SerializedModelDir", "ModelToken", "Usage" }, (string[])null, new Type[2]
					{
						typeof(InferenceCalculatorOptions.Types.Delegate.Types.Gpu.Types.Api),
						typeof(InferenceCalculatorOptions.Types.Delegate.Types.Gpu.Types.InferenceUsage)
					}, (Extension[])null, (GeneratedClrTypeInfo[])null),
					new GeneratedClrTypeInfo(typeof(InferenceCalculatorOptions.Types.Delegate.Types.Nnapi), (MessageParser)(object)InferenceCalculatorOptions.Types.Delegate.Types.Nnapi.Parser, new string[3] { "CacheDir", "ModelToken", "AcceleratorName" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
					new GeneratedClrTypeInfo(typeof(InferenceCalculatorOptions.Types.Delegate.Types.Xnnpack), (MessageParser)(object)InferenceCalculatorOptions.Types.Delegate.Types.Xnnpack.Parser, new string[1] { "NumThreads" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
				})
			})
		}));
	}
}
