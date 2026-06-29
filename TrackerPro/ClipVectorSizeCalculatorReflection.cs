using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ClipVectorSizeCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ClipVectorSizeCalculatorReflection()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjxtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9jbGlwX3ZlY3Rvcl9zaXpl" + "X2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1l" + "d29yay9jYWxjdWxhdG9yLnByb3RvIpUBCh9DbGlwVmVjdG9yU2l6ZUNhbGN1" + "bGF0b3JPcHRpb25zEhcKDG1heF92ZWNfc2l6ZRgBIAEoBToBMTJZCgNleHQS" + "HC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYtur8ggEgASgLMioubWVk" + "aWFwaXBlLkNsaXBWZWN0b3JTaXplQ2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ClipVectorSizeCalculatorOptions), (MessageParser)(object)ClipVectorSizeCalculatorOptions.Parser, new string[1] { "MaxVecSize" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)ClipVectorSizeCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
