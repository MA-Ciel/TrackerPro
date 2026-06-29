using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ImageCloneCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ImageCloneCalculatorReflection()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjhtZWRpYXBpcGUvY2FsY3VsYXRvcnMvaW1hZ2UvaW1hZ2VfY2xvbmVfY2Fs" + "Y3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJhbWV3b3Jr" + "L2NhbGN1bGF0b3IucHJvdG8ikgEKG0ltYWdlQ2xvbmVDYWxjdWxhdG9yT3B0" + "aW9ucxIcCg1vdXRwdXRfb25fZ3B1GAEgASgIOgVmYWxzZTJVCgNleHQSHC5t" + "ZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYxubgsQEgASgLMiYubWVkaWFw" + "aXBlLkltYWdlQ2xvbmVDYWxjdWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ImageCloneCalculatorOptions), (MessageParser)(object)ImageCloneCalculatorOptions.Parser, new string[1] { "OutputOnGpu" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)ImageCloneCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
