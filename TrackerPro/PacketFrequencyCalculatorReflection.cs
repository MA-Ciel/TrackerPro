using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class PacketFrequencyCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PacketFrequencyCalculatorReflection()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjxtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdXRpbC9wYWNrZXRfZnJlcXVlbmN5" + "X2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1l" + "d29yay9jYWxjdWxhdG9yLnByb3RvIqgBCiBQYWNrZXRGcmVxdWVuY3lDYWxj" + "dWxhdG9yT3B0aW9ucxIaCg90aW1lX3dpbmRvd19zZWMYASABKAE6ATMSDQoF" + "bGFiZWwYAiADKAkyWQoDZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRp" + "b25zGLbDqlAgASgLMisubWVkaWFwaXBlLlBhY2tldEZyZXF1ZW5jeUNhbGN1" + "bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(PacketFrequencyCalculatorOptions), (MessageParser)(object)PacketFrequencyCalculatorOptions.Parser, new string[2] { "TimeWindowSec", "Label" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)PacketFrequencyCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
