using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class SequenceShiftCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SequenceShiftCalculatorReflection()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjptZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9zZXF1ZW5jZV9zaGlmdF9j" + "YWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFtZXdv" + "cmsvY2FsY3VsYXRvci5wcm90byLLAQoeU2VxdWVuY2VTaGlmdENhbGN1bGF0" + "b3JPcHRpb25zEhkKDXBhY2tldF9vZmZzZXQYASABKAU6Ai0xEjUKJmVtaXRf" + "ZW1wdHlfcGFja2V0c19iZWZvcmVfZmlyc3RfcGFja2V0GAIgASgIOgVmYWxz" + "ZTJXCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYh7qpMyAB" + "KAsyKS5tZWRpYXBpcGUuU2VxdWVuY2VTaGlmdENhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(SequenceShiftCalculatorOptions), (MessageParser)(object)SequenceShiftCalculatorOptions.Parser, new string[2] { "PacketOffset", "EmitEmptyPacketsBeforeFirstPacket" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)SequenceShiftCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
