using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class BoxDetectorCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BoxDetectorCalculatorReflection()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjltZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vYm94X2RldGVjdG9yX2Nh" + "bGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1ld29y" + "ay9jYWxjdWxhdG9yLnByb3RvGiptZWRpYXBpcGUvdXRpbC90cmFja2luZy9i" + "b3hfZGV0ZWN0b3IucHJvdG8izQEKHEJveERldGVjdG9yQ2FsY3VsYXRvck9w" + "dGlvbnMSNwoQZGV0ZWN0b3Jfb3B0aW9ucxgBIAEoCzIdLm1lZGlhcGlwZS5C" + "b3hEZXRlY3Rvck9wdGlvbnMSHAoUaW5kZXhfcHJvdG9fZmlsZW5hbWUYAiAD" + "KAkyVgoDZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGOLclIoB" + "IAEoCzInLm1lZGlhcGlwZS5Cb3hEZXRlY3RvckNhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			BoxDetectorReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(BoxDetectorCalculatorOptions), (MessageParser)(object)BoxDetectorCalculatorOptions.Parser, new string[2] { "DetectorOptions", "IndexProtoFilename" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)BoxDetectorCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
