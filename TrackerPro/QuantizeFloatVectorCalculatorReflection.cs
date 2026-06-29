using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class QuantizeFloatVectorCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static QuantizeFloatVectorCalculatorReflection()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkFtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9xdWFudGl6ZV9mbG9hdF92" + "ZWN0b3JfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUv" + "ZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8ivwEKJFF1YW50aXplRmxvYXRW" + "ZWN0b3JDYWxjdWxhdG9yT3B0aW9ucxIbChNtYXhfcXVhbnRpemVkX3ZhbHVl" + "GAEgASgCEhsKE21pbl9xdWFudGl6ZWRfdmFsdWUYAiABKAIyXQoDZXh0Ehwu" + "bWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGP3u83sgASgLMi8ubWVkaWFw" + "aXBlLlF1YW50aXplRmxvYXRWZWN0b3JDYWxjdWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(QuantizeFloatVectorCalculatorOptions), (MessageParser)(object)QuantizeFloatVectorCalculatorOptions.Parser, new string[2] { "MaxQuantizedValue", "MinQuantizedValue" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)QuantizeFloatVectorCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
