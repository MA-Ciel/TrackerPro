using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ImageTransformationCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ImageTransformationCalculatorReflection()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkFtZWRpYXBpcGUvY2FsY3VsYXRvcnMvaW1hZ2UvaW1hZ2VfdHJhbnNmb3Jt" + "YXRpb25fY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGi9tZWRpYXBpcGUv" + "Y2FsY3VsYXRvcnMvaW1hZ2Uvcm90YXRpb25fbW9kZS5wcm90bxokbWVkaWFw" + "aXBlL2ZyYW1ld29yay9jYWxjdWxhdG9yLnByb3RvGh5tZWRpYXBpcGUvZ3B1" + "L3NjYWxlX21vZGUucHJvdG8iiAQKJEltYWdlVHJhbnNmb3JtYXRpb25DYWxj" + "dWxhdG9yT3B0aW9ucxIXCgxvdXRwdXRfd2lkdGgYASABKAU6ATASGAoNb3V0" + "cHV0X2hlaWdodBgCIAEoBToBMBIzCg1yb3RhdGlvbl9tb2RlGAMgASgOMhwu" + "bWVkaWFwaXBlLlJvdGF0aW9uTW9kZS5Nb2RlEh4KD2ZsaXBfdmVydGljYWxs" + "eRgEIAEoCDoFZmFsc2USIAoRZmxpcF9ob3Jpem9udGFsbHkYBSABKAg6BWZh" + "bHNlEi0KCnNjYWxlX21vZGUYBiABKA4yGS5tZWRpYXBpcGUuU2NhbGVNb2Rl" + "Lk1vZGUSHgoQY29uc3RhbnRfcGFkZGluZxgHIAEoCDoEdHJ1ZRJMCg1wYWRk" + "aW5nX2NvbG9yGAggASgLMjUubWVkaWFwaXBlLkltYWdlVHJhbnNmb3JtYXRp" + "b25DYWxjdWxhdG9yT3B0aW9ucy5Db2xvcho6CgVDb2xvchIOCgNyZWQYASAB" + "KAU6ATASEAoFZ3JlZW4YAiABKAU6ATASDwoEYmx1ZRgDIAEoBToBMDJdCgNl" + "eHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYvv2ReCABKAsyLy5t" + "ZWRpYXBpcGUuSW1hZ2VUcmFuc2Zvcm1hdGlvbkNhbGN1bGF0b3JPcHRpb25z" + "QlIKJWNvbS5nb29nbGUubWVkaWFwaXBlLmNhbGN1bGF0b3IucHJvdG9CKUlt" + "YWdlVHJhbnNmb3JtYXRpb25DYWxjdWxhdG9yT3B0aW9uc1Byb3Rv"), (FileDescriptor[])(object)new FileDescriptor[3]
		{
			RotationModeReflection.Descriptor,
			CalculatorReflection.Descriptor,
			ScaleModeReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ImageTransformationCalculatorOptions), (MessageParser)(object)ImageTransformationCalculatorOptions.Parser, new string[8] { "OutputWidth", "OutputHeight", "RotationMode", "FlipVertically", "FlipHorizontally", "ScaleMode", "ConstantPadding", "PaddingColor" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)ImageTransformationCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(ImageTransformationCalculatorOptions.Types.Color), (MessageParser)(object)ImageTransformationCalculatorOptions.Types.Color.Parser, new string[3] { "Red", "Green", "Blue" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
