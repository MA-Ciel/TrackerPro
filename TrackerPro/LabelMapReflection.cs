using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LabelMapReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LabelMapReflection()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ch5tZWRpYXBpcGUvdXRpbC9sYWJlbF9tYXAucHJvdG8SCW1lZGlhcGlwZSJG" + "CgxMYWJlbE1hcEl0ZW0SDAoEbmFtZRgBIAEoCRIUCgxkaXNwbGF5X25hbWUY" + "AiABKAkSEgoKY2hpbGRfbmFtZRgDIAMoCUIwCh9jb20uZ29vZ2xlLm1lZGlh" + "cGlwZS51dGlsLnByb3RvQg1MYWJlbE1hcFByb3Rv"), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LabelMapItem), (MessageParser)(object)LabelMapItem.Parser, new string[3] { "Name", "DisplayName", "ChildName" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
