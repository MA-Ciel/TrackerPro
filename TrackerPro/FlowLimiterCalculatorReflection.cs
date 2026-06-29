using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class FlowLimiterCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FlowLimiterCalculatorReflection()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjhtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9mbG93X2xpbWl0ZXJfY2Fs" + "Y3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJhbWV3b3Jr" + "L2NhbGN1bGF0b3IucHJvdG8ixwEKHEZsb3dMaW1pdGVyQ2FsY3VsYXRvck9w" + "dGlvbnMSGAoNbWF4X2luX2ZsaWdodBgBIAEoBToBMRIXCgxtYXhfaW5fcXVl" + "dWUYAiABKAU6ATASHAoRaW5fZmxpZ2h0X3RpbWVvdXQYAyABKAM6ATAyVgoD" + "ZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGPig9JsBIAEoCzIn" + "Lm1lZGlhcGlwZS5GbG93TGltaXRlckNhbGN1bGF0b3JPcHRpb25zQkMKJWNv" + "bS5nb29nbGUubWVkaWFwaXBlLmNhbGN1bGF0b3IucHJvdG9CGkZsb3dMaW1p" + "dGVyQ2FsY3VsYXRvclByb3Rv"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(FlowLimiterCalculatorOptions), (MessageParser)(object)FlowLimiterCalculatorOptions.Parser, new string[3] { "MaxInFlight", "MaxInQueue", "InFlightTimeout" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)FlowLimiterCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
