using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class RationalFactorResampleCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RationalFactorResampleCalculatorReflection()
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkVtZWRpYXBpcGUvY2FsY3VsYXRvcnMvYXVkaW8vcmF0aW9uYWxfZmFjdG9y" + "X3Jlc2FtcGxlX2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFw" + "aXBlL2ZyYW1ld29yay9jYWxjdWxhdG9yLnByb3RvIqwDCidSYXRpb25hbEZh" + "Y3RvclJlc2FtcGxlQ2FsY3VsYXRvck9wdGlvbnMSGgoSdGFyZ2V0X3NhbXBs" + "ZV9yYXRlGAEgASgBEnwKIXJlc2FtcGxlcl9yYXRpb25hbF9mYWN0b3Jfb3B0" + "aW9ucxgCIAEoCzJRLm1lZGlhcGlwZS5SYXRpb25hbEZhY3RvclJlc2FtcGxl" + "Q2FsY3VsYXRvck9wdGlvbnMuUmVzYW1wbGVyUmF0aW9uYWxGYWN0b3JPcHRp" + "b25zEisKHWNoZWNrX2luY29uc2lzdGVudF90aW1lc3RhbXBzGAMgASgIOgR0" + "cnVlGlgKHlJlc2FtcGxlclJhdGlvbmFsRmFjdG9yT3B0aW9ucxIOCgZyYWRp" + "dXMYASABKAESDgoGY3V0b2ZmGAIgASgBEhYKC2thaXNlcl9iZXRhGAMgASgB" + "OgE2MmAKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxjKv+57" + "IAEoCzIyLm1lZGlhcGlwZS5SYXRpb25hbEZhY3RvclJlc2FtcGxlQ2FsY3Vs" + "YXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(RationalFactorResampleCalculatorOptions), (MessageParser)(object)RationalFactorResampleCalculatorOptions.Parser, new string[3] { "TargetSampleRate", "ResamplerRationalFactorOptions", "CheckInconsistentTimestamps" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)RationalFactorResampleCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(RationalFactorResampleCalculatorOptions.Types.ResamplerRationalFactorOptions), (MessageParser)(object)RationalFactorResampleCalculatorOptions.Types.ResamplerRationalFactorOptions.Parser, new string[3] { "Radius", "Cutoff", "KaiserBeta" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
