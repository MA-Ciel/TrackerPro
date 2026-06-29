using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class RectReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RectReflection()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiZtZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMvcmVjdC5wcm90bxIJbWVk" + "aWFwaXBlIm8KBFJlY3QSEAoIeF9jZW50ZXIYASACKAUSEAoIeV9jZW50ZXIY" + "AiACKAUSDgoGaGVpZ2h0GAMgAigFEg0KBXdpZHRoGAQgAigFEhMKCHJvdGF0" + "aW9uGAUgASgCOgEwEg8KB3JlY3RfaWQYBiABKAMieQoOTm9ybWFsaXplZFJl" + "Y3QSEAoIeF9jZW50ZXIYASACKAISEAoIeV9jZW50ZXIYAiACKAISDgoGaGVp" + "Z2h0GAMgAigCEg0KBXdpZHRoGAQgAigCEhMKCHJvdGF0aW9uGAUgASgCOgEw" + "Eg8KB3JlY3RfaWQYBiABKANCLwoiY29tLmdvb2dsZS5tZWRpYXBpcGUuZm9y" + "bWF0cy5wcm90b0IJUmVjdFByb3Rv"), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Rect), (MessageParser)(object)Rect.Parser, new string[6] { "XCenter", "YCenter", "Height", "Width", "Rotation", "RectId" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(NormalizedRect), (MessageParser)(object)NormalizedRect.Parser, new string[6] { "XCenter", "YCenter", "Height", "Width", "Rotation", "RectId" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
