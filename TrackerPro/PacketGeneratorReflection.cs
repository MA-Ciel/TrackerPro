using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class PacketGeneratorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PacketGeneratorReflection()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiptZWRpYXBpcGUvZnJhbWV3b3JrL3BhY2tldF9nZW5lcmF0b3IucHJvdG8S" + "CW1lZGlhcGlwZSJEChZQYWNrZXRHZW5lcmF0b3JPcHRpb25zEhoKDG1lcmdl" + "X2ZpZWxkcxgBIAEoCDoEdHJ1ZSoKCKCcARCAgICAAjoCGAEi0wEKFVBhY2tl" + "dEdlbmVyYXRvckNvbmZpZxIYChBwYWNrZXRfZ2VuZXJhdG9yGAEgASgJEhkK" + "EWlucHV0X3NpZGVfcGFja2V0GAIgAygJEhcKDmV4dGVybmFsX2lucHV0GOoH" + "IAMoCRIaChJvdXRwdXRfc2lkZV9wYWNrZXQYAyADKAkSGAoPZXh0ZXJuYWxf" + "b3V0cHV0GOsHIAMoCRIyCgdvcHRpb25zGAQgASgLMiEubWVkaWFwaXBlLlBh" + "Y2tldEdlbmVyYXRvck9wdGlvbnM6AhgBQjIKGmNvbS5nb29nbGUubWVkaWFw" + "aXBlLnByb3RvQhRQYWNrZXRHZW5lcmF0b3JQcm90bw=="), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(PacketGeneratorOptions), (MessageParser)(object)PacketGeneratorOptions.Parser, new string[1] { "MergeFields" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(PacketGeneratorConfig), (MessageParser)(object)PacketGeneratorConfig.Parser, new string[6] { "PacketGenerator", "InputSidePacket", "ExternalInput", "OutputSidePacket", "ExternalOutput", "Options" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
