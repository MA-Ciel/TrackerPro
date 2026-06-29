using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class VideoPreStreamCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static VideoPreStreamCalculatorReflection()
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj1tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vdmlkZW9fcHJlX3N0cmVh" + "bV9jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFt" + "ZXdvcmsvY2FsY3VsYXRvci5wcm90byLPAgofVmlkZW9QcmVTdHJlYW1DYWxj" + "dWxhdG9yT3B0aW9ucxI7CgNmcHMYASABKAsyLi5tZWRpYXBpcGUuVmlkZW9Q" + "cmVTdHJlYW1DYWxjdWxhdG9yT3B0aW9ucy5GcHMalAEKA0ZwcxINCgV2YWx1" + "ZRgBIAEoARJICgVyYXRpbxgCIAEoCzI5Lm1lZGlhcGlwZS5WaWRlb1ByZVN0" + "cmVhbUNhbGN1bGF0b3JPcHRpb25zLkZwcy5SYXRpb25hbDMyGjQKClJhdGlv" + "bmFsMzISEQoJbnVtZXJhdG9yGAEgASgFEhMKC2Rlbm9taW5hdG9yGAIgASgF" + "MlgKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxiL8JdIIAEo" + "CzIqLm1lZGlhcGlwZS5WaWRlb1ByZVN0cmVhbUNhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(VideoPreStreamCalculatorOptions), (MessageParser)(object)VideoPreStreamCalculatorOptions.Parser, new string[1] { "Fps" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)VideoPreStreamCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(VideoPreStreamCalculatorOptions.Types.Fps), (MessageParser)(object)VideoPreStreamCalculatorOptions.Types.Fps.Parser, new string[2] { "Value", "Ratio" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
				{
					new GeneratedClrTypeInfo(typeof(VideoPreStreamCalculatorOptions.Types.Fps.Types.Rational32), (MessageParser)(object)VideoPreStreamCalculatorOptions.Types.Fps.Types.Rational32.Parser, new string[2] { "Numerator", "Denominator" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
				})
			})
		}));
	}
}
