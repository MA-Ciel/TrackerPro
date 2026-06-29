using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class PushPullFilteringReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PushPullFilteringReflection()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjFtZWRpYXBpcGUvdXRpbC90cmFja2luZy9wdXNoX3B1bGxfZmlsdGVyaW5n" + "LnByb3RvEgltZWRpYXBpcGUiwAEKD1B1c2hQdWxsT3B0aW9ucxIbCg9iaWxh" + "dGVyYWxfc2lnbWEYASABKAI6AjIwEiEKFnB1bGxfcHJvcGFnYXRpb25fc2Nh" + "bGUYAyABKAI6ATgSIQoWcHVzaF9wcm9wYWdhdGlvbl9zY2FsZRgEIAEoAjoB" + "OBIhChRwdWxsX2JpbGF0ZXJhbF9zY2FsZRgFIAEoAjoDMC43EiEKFHB1c2hf" + "YmlsYXRlcmFsX3NjYWxlGAYgASgCOgMwLjkqBAgCEAM="), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(PushPullOptions), (MessageParser)(object)PushPullOptions.Parser, new string[5] { "BilateralSigma", "PullPropagationScale", "PushPropagationScale", "PullBilateralScale", "PushBilateralScale" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
