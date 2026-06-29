using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class GpuOriginReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GpuOriginReflection()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch5tZWRpYXBpcGUvZ3B1L2dwdV9vcmlnaW4ucHJvdG8SCW1lZGlhcGlwZSJA" + "CglHcHVPcmlnaW4iMwoETW9kZRILCgdERUZBVUxUEAASEAoMQ09OVkVOVElP" + "TkFMEAESDAoIVE9QX0xFRlQQAg=="), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(GpuOrigin), (MessageParser)(object)GpuOrigin.Parser, (string[])null, (string[])null, new Type[1] { typeof(GpuOrigin.Types.Mode) }, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
