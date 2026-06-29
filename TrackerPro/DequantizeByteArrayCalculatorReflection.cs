using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class DequantizeByteArrayCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DequantizeByteArrayCalculatorReflection()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkFtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9kZXF1YW50aXplX2J5dGVf" + "YXJyYXlfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUv" + "ZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8iwAEKJERlcXVhbnRpemVCeXRl" + "QXJyYXlDYWxjdWxhdG9yT3B0aW9ucxIbChNtYXhfcXVhbnRpemVkX3ZhbHVl" + "GAEgASgCEhsKE21pbl9xdWFudGl6ZWRfdmFsdWUYAiABKAIyXgoDZXh0Ehwu" + "bWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGLfv7IEBIAEoCzIvLm1lZGlh" + "cGlwZS5EZXF1YW50aXplQnl0ZUFycmF5Q2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(DequantizeByteArrayCalculatorOptions), (MessageParser)(object)DequantizeByteArrayCalculatorOptions.Parser, new string[2] { "MaxQuantizedValue", "MinQuantizedValue" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)DequantizeByteArrayCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
