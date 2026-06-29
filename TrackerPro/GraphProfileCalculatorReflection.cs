using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class GraphProfileCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GraphProfileCalculatorReflection()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjltZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9ncmFwaF9wcm9maWxlX2Nh" + "bGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1ld29y" + "ay9jYWxjdWxhdG9yLnByb3RvIpsBCh1HcmFwaFByb2ZpbGVDYWxjdWxhdG9y" + "T3B0aW9ucxIhChBwcm9maWxlX2ludGVydmFsGAEgASgDOgcxMDAwMDAwMlcK" + "A2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxjXp52vASABKAsy" + "KC5tZWRpYXBpcGUuR3JhcGhQcm9maWxlQ2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(GraphProfileCalculatorOptions), (MessageParser)(object)GraphProfileCalculatorOptions.Parser, new string[1] { "ProfileInterval" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)GraphProfileCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
