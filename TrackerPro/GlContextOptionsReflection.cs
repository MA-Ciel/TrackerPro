using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class GlContextOptionsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GlContextOptionsReflection()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiZtZWRpYXBpcGUvZ3B1L2dsX2NvbnRleHRfb3B0aW9ucy5wcm90bxIJbWVk" + "aWFwaXBlGiRtZWRpYXBpcGUvZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8i" + "dgoQR2xDb250ZXh0T3B0aW9ucxIXCg9nbF9jb250ZXh0X25hbWUYASABKAky" + "SQoDZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGIKJgmogASgL" + "MhsubWVkaWFwaXBlLkdsQ29udGV4dE9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(GlContextOptions), (MessageParser)(object)GlContextOptions.Parser, new string[1] { "GlContextName" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)GlContextOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
