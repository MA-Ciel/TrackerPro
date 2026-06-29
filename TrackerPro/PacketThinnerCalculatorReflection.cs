using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class PacketThinnerCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PacketThinnerCalculatorReflection()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjptZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9wYWNrZXRfdGhpbm5lcl9j" + "YWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFtZXdv" + "cmsvY2FsY3VsYXRvci5wcm90byLzAgoeUGFja2V0VGhpbm5lckNhbGN1bGF0" + "b3JPcHRpb25zElIKDHRoaW5uZXJfdHlwZRgBIAEoDjI1Lm1lZGlhcGlwZS5Q" + "YWNrZXRUaGlubmVyQ2FsY3VsYXRvck9wdGlvbnMuVGhpbm5lclR5cGU6BUFT" + "WU5DEhEKBnBlcmlvZBgCIAEoAzoBMRISCgpzdGFydF90aW1lGAMgASgDEhAK" + "CGVuZF90aW1lGAQgASgDEiQKFnN5bmNfb3V0cHV0X3RpbWVzdGFtcHMYBSAB" + "KAg6BHRydWUSIAoRdXBkYXRlX2ZyYW1lX3JhdGUYBiABKAg6BWZhbHNlIiIK" + "C1RoaW5uZXJUeXBlEgkKBUFTWU5DEAESCAoEU1lOQxACMlgKA2V4dBIcLm1l" + "ZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxiE2MqJASABKAsyKS5tZWRpYXBp" + "cGUuUGFja2V0VGhpbm5lckNhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(PacketThinnerCalculatorOptions), (MessageParser)(object)PacketThinnerCalculatorOptions.Parser, new string[6] { "ThinnerType", "Period", "StartTime", "EndTime", "SyncOutputTimestamps", "UpdateFrameRate" }, (string[])null, new Type[1] { typeof(PacketThinnerCalculatorOptions.Types.ThinnerType) }, (Extension[])(object)new Extension[1] { (Extension)PacketThinnerCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
