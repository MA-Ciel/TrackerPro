using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class GateCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GateCalculatorReflection()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjBtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9nYXRlX2NhbGN1bGF0b3Iu" + "cHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1ld29yay9jYWxjdWxh" + "dG9yLnByb3RvItICChVHYXRlQ2FsY3VsYXRvck9wdGlvbnMSHgoWZW1wdHlf" + "cGFja2V0c19hc19hbGxvdxgBIAEoCBIUCgVhbGxvdxgCIAEoCDoFZmFsc2US" + "WgoSaW5pdGlhbF9nYXRlX3N0YXRlGAMgASgOMioubWVkaWFwaXBlLkdhdGVD" + "YWxjdWxhdG9yT3B0aW9ucy5HYXRlU3RhdGU6EkdBVEVfVU5JTklUSUFMSVpF" + "RCJXCglHYXRlU3RhdGUSDwoLVU5TUEVDSUZJRUQQABIWChJHQVRFX1VOSU5J" + "VElBTElaRUQQARIOCgpHQVRFX0FMTE9XEAISEQoNR0FURV9ESVNBTExPVxAD" + "Mk4KA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxjfn+h8IAEo" + "CzIgLm1lZGlhcGlwZS5HYXRlQ2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(GateCalculatorOptions), (MessageParser)(object)GateCalculatorOptions.Parser, new string[3] { "EmptyPacketsAsAllow", "Allow", "InitialGateState" }, (string[])null, new Type[1] { typeof(GateCalculatorOptions.Types.GateState) }, (Extension[])(object)new Extension[1] { (Extension)GateCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
