using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ConcatenateVectorCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConcatenateVectorCalculatorReflection()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj5tZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9jb25jYXRlbmF0ZV92ZWN0" + "b3JfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJh" + "bWV3b3JrL2NhbGN1bGF0b3IucHJvdG8iqgEKIkNvbmNhdGVuYXRlVmVjdG9y" + "Q2FsY3VsYXRvck9wdGlvbnMSJwoYb25seV9lbWl0X2lmX2FsbF9wcmVzZW50" + "GAEgASgIOgVmYWxzZTJbCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9w" + "dGlvbnMYz7HYeyABKAsyLS5tZWRpYXBpcGUuQ29uY2F0ZW5hdGVWZWN0b3JD" + "YWxjdWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConcatenateVectorCalculatorOptions), (MessageParser)(object)ConcatenateVectorCalculatorOptions.Parser, new string[1] { "OnlyEmitIfAllPresent" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)ConcatenateVectorCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
