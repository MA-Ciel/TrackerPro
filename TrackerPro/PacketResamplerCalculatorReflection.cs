using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class PacketResamplerCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PacketResamplerCalculatorReflection()
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjxtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9wYWNrZXRfcmVzYW1wbGVy" + "X2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1l" + "d29yay9jYWxjdWxhdG9yLnByb3RvIokECiBQYWNrZXRSZXNhbXBsZXJDYWxj" + "dWxhdG9yT3B0aW9ucxIWCgpmcmFtZV9yYXRlGAEgASgBOgItMRJVCg1vdXRw" + "dXRfaGVhZGVyGAIgASgOMjgubWVkaWFwaXBlLlBhY2tldFJlc2FtcGxlckNh" + "bGN1bGF0b3JPcHRpb25zLk91dHB1dEhlYWRlcjoETk9ORRIfChFmbHVzaF9s" + "YXN0X3BhY2tldBgDIAEoCDoEdHJ1ZRIOCgZqaXR0ZXIYBCABKAESJQoWaml0" + "dGVyX3dpdGhfcmVmbGVjdGlvbhgJIAEoCDoFZmFsc2USJAoVcmVwcm9kdWNp" + "YmxlX3NhbXBsaW5nGAogASgIOgVmYWxzZRIWCg5iYXNlX3RpbWVzdGFtcBgF" + "IAEoAxISCgpzdGFydF90aW1lGAYgASgDEhAKCGVuZF90aW1lGAcgASgDEhsK" + "DHJvdW5kX2xpbWl0cxgIIAEoCDoFZmFsc2UiQgoMT3V0cHV0SGVhZGVyEggK" + "BE5PTkUQABIPCgtQQVNTX0hFQURFUhABEhcKE1VQREFURV9WSURFT19IRUFE" + "RVIQAjJZCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMY5N7T" + "LSABKAsyKy5tZWRpYXBpcGUuUGFja2V0UmVzYW1wbGVyQ2FsY3VsYXRvck9w" + "dGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(PacketResamplerCalculatorOptions), (MessageParser)(object)PacketResamplerCalculatorOptions.Parser, new string[10] { "FrameRate", "OutputHeader", "FlushLastPacket", "Jitter", "JitterWithReflection", "ReproducibleSampling", "BaseTimestamp", "StartTime", "EndTime", "RoundLimits" }, (string[])null, new Type[1] { typeof(PacketResamplerCalculatorOptions.Types.OutputHeader) }, (Extension[])(object)new Extension[1] { (Extension)PacketResamplerCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
