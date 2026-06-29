using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ScaleModeReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ScaleModeReflection()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch5tZWRpYXBpcGUvZ3B1L3NjYWxlX21vZGUucHJvdG8SCW1lZGlhcGlwZSJJ" + "CglTY2FsZU1vZGUiPAoETW9kZRILCgdERUZBVUxUEAASCwoHU1RSRVRDSBAB" + "EgcKA0ZJVBACEhEKDUZJTExfQU5EX0NST1AQAw=="), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ScaleMode), (MessageParser)(object)ScaleMode.Parser, (string[])null, (string[])null, new Type[1] { typeof(ScaleMode.Types.Mode) }, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
