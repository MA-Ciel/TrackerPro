using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TrackedDetectionManagerCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TrackedDetectionManagerCalculatorReflection()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkZtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vdHJhY2tlZF9kZXRlY3Rp" + "b25fbWFuYWdlcl9jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlh" + "cGlwZS9mcmFtZXdvcmsvY2FsY3VsYXRvci5wcm90bxo+bWVkaWFwaXBlL3V0" + "aWwvdHJhY2tpbmcvdHJhY2tlZF9kZXRlY3Rpb25fbWFuYWdlcl9jb25maWcu" + "cHJvdG8i4wEKKFRyYWNrZWREZXRlY3Rpb25NYW5hZ2VyQ2FsY3VsYXRvck9w" + "dGlvbnMSUwohdHJhY2tlZF9kZXRlY3Rpb25fbWFuYWdlcl9vcHRpb25zGAEg" + "ASgLMigubWVkaWFwaXBlLlRyYWNrZWREZXRlY3Rpb25NYW5hZ2VyQ29uZmln" + "MmIKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxi25v6PASAB" + "KAsyMy5tZWRpYXBpcGUuVHJhY2tlZERldGVjdGlvbk1hbmFnZXJDYWxjdWxh" + "dG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			TrackedDetectionManagerConfigReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TrackedDetectionManagerCalculatorOptions), (MessageParser)(object)TrackedDetectionManagerCalculatorOptions.Parser, new string[1] { "TrackedDetectionManagerOptions" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)TrackedDetectionManagerCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
