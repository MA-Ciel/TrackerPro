using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LandmarksToFloatsCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LandmarksToFloatsCalculatorReflection()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj9tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdXRpbC9sYW5kbWFya3NfdG9fZmxv" + "YXRzX2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2Zy" + "YW1ld29yay9jYWxjdWxhdG9yLnByb3RvIp0BCiJMYW5kbWFya3NUb0Zsb2F0" + "c0NhbGN1bGF0b3JPcHRpb25zEhkKDm51bV9kaW1lbnNpb25zGAEgASgFOgEy" + "MlwKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxjM59WCASAB" + "KAsyLS5tZWRpYXBpcGUuTGFuZG1hcmtzVG9GbG9hdHNDYWxjdWxhdG9yT3B0" + "aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LandmarksToFloatsCalculatorOptions), (MessageParser)(object)LandmarksToFloatsCalculatorOptions.Parser, new string[1] { "NumDimensions" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)LandmarksToFloatsCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
