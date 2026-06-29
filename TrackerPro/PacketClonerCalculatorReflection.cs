using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class PacketClonerCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static PacketClonerCalculatorReflection()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjltZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9wYWNrZXRfY2xvbmVyX2Nh" + "bGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1ld29y" + "ay9jYWxjdWxhdG9yLnByb3RvIukBCh1QYWNrZXRDbG9uZXJDYWxjdWxhdG9y" + "T3B0aW9ucxIzCiRvdXRwdXRfb25seV93aGVuX2FsbF9pbnB1dHNfcmVjZWl2" + "ZWQYASABKAg6BWZhbHNlEjsKLG91dHB1dF9wYWNrZXRzX29ubHlfd2hlbl9h" + "bGxfaW5wdXRzX3JlY2VpdmVkGAIgASgIOgVmYWxzZTJWCgNleHQSHC5tZWRp" + "YXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYlaa4eyABKAsyKC5tZWRpYXBpcGUu" + "UGFja2V0Q2xvbmVyQ2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(PacketClonerCalculatorOptions), (MessageParser)(object)PacketClonerCalculatorOptions.Parser, new string[2] { "OutputOnlyWhenAllInputsReceived", "OutputPacketsOnlyWhenAllInputsReceived" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)PacketClonerCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
