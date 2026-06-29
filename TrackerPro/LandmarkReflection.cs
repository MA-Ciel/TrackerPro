using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LandmarkReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LandmarkReflection()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiptZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMvbGFuZG1hcmsucHJvdG8S" + "CW1lZGlhcGlwZSJRCghMYW5kbWFyaxIJCgF4GAEgASgCEgkKAXkYAiABKAIS" + "CQoBehgDIAEoAhISCgp2aXNpYmlsaXR5GAQgASgCEhAKCHByZXNlbmNlGAUg" + "ASgCIjUKDExhbmRtYXJrTGlzdBIlCghsYW5kbWFyaxgBIAMoCzITLm1lZGlh" + "cGlwZS5MYW5kbWFyayJIChZMYW5kbWFya0xpc3RDb2xsZWN0aW9uEi4KDWxh" + "bmRtYXJrX2xpc3QYASADKAsyFy5tZWRpYXBpcGUuTGFuZG1hcmtMaXN0IlsK" + "Ek5vcm1hbGl6ZWRMYW5kbWFyaxIJCgF4GAEgASgCEgkKAXkYAiABKAISCQoB" + "ehgDIAEoAhISCgp2aXNpYmlsaXR5GAQgASgCEhAKCHByZXNlbmNlGAUgASgC" + "IkkKFk5vcm1hbGl6ZWRMYW5kbWFya0xpc3QSLwoIbGFuZG1hcmsYASADKAsy" + "HS5tZWRpYXBpcGUuTm9ybWFsaXplZExhbmRtYXJrIlwKIE5vcm1hbGl6ZWRM" + "YW5kbWFya0xpc3RDb2xsZWN0aW9uEjgKDWxhbmRtYXJrX2xpc3QYASADKAsy" + "IS5tZWRpYXBpcGUuTm9ybWFsaXplZExhbmRtYXJrTGlzdEIzCiJjb20uZ29v" + "Z2xlLm1lZGlhcGlwZS5mb3JtYXRzLnByb3RvQg1MYW5kbWFya1Byb3Rv"), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(Landmark), (MessageParser)(object)Landmark.Parser, new string[5] { "X", "Y", "Z", "Visibility", "Presence" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(LandmarkList), (MessageParser)(object)LandmarkList.Parser, new string[1] { "Landmark" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(LandmarkListCollection), (MessageParser)(object)LandmarkListCollection.Parser, new string[1] { "LandmarkList" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(NormalizedLandmark), (MessageParser)(object)NormalizedLandmark.Parser, new string[5] { "X", "Y", "Z", "Visibility", "Presence" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(NormalizedLandmarkList), (MessageParser)(object)NormalizedLandmarkList.Parser, new string[1] { "Landmark" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(NormalizedLandmarkListCollection), (MessageParser)(object)NormalizedLandmarkListCollection.Parser, new string[1] { "LandmarkList" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
