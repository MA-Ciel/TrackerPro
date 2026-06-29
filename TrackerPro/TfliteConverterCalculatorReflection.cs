using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TfliteConverterCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TfliteConverterCalculatorReflection()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj5tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGZsaXRlL3RmbGl0ZV9jb252ZXJ0" + "ZXJfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJh" + "bWV3b3JrL2NhbGN1bGF0b3IucHJvdG8ihAQKIFRmTGl0ZUNvbnZlcnRlckNh" + "bGN1bGF0b3JPcHRpb25zEhkKC3plcm9fY2VudGVyGAEgASgIOgR0cnVlEicK" + "GHVzZV9jdXN0b21fbm9ybWFsaXphdGlvbhgGIAEoCDoFZmFsc2USFgoKY3Vz" + "dG9tX2RpdhgHIAEoAjoCLTESFgoKY3VzdG9tX3N1YhgIIAEoAjoCLTESHgoP" + "ZmxpcF92ZXJ0aWNhbGx5GAIgASgIOgVmYWxzZRIbChBtYXhfbnVtX2NoYW5u" + "ZWxzGAMgASgFOgEzEh8KEHJvd19tYWpvcl9tYXRyaXgYBCABKAg6BWZhbHNl" + "EiQKFXVzZV9xdWFudGl6ZWRfdGVuc29ycxgFIAEoCDoFZmFsc2USXwoZb3V0" + "cHV0X3RlbnNvcl9mbG9hdF9yYW5nZRgJIAEoCzI8Lm1lZGlhcGlwZS5UZkxp" + "dGVDb252ZXJ0ZXJDYWxjdWxhdG9yT3B0aW9ucy5UZW5zb3JGbG9hdFJhbmdl" + "GiwKEFRlbnNvckZsb2F0UmFuZ2USCwoDbWluGAEgASgCEgsKA21heBgCIAEo" + "AjJZCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYxcObdSAB" + "KAsyKy5tZWRpYXBpcGUuVGZMaXRlQ29udmVydGVyQ2FsY3VsYXRvck9wdGlv" + "bnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TfLiteConverterCalculatorOptions), (MessageParser)(object)TfLiteConverterCalculatorOptions.Parser, new string[9] { "ZeroCenter", "UseCustomNormalization", "CustomDiv", "CustomSub", "FlipVertically", "MaxNumChannels", "RowMajorMatrix", "UseQuantizedTensors", "OutputTensorFloatRange" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)TfLiteConverterCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(TfLiteConverterCalculatorOptions.Types.TensorFloatRange), (MessageParser)(object)TfLiteConverterCalculatorOptions.Types.TensorFloatRange.Parser, new string[2] { "Min", "Max" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
