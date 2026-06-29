using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TfliteTensorsToLandmarksCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TfliteTensorsToLandmarksCalculatorReflection()
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkltZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGZsaXRlL3RmbGl0ZV90ZW5zb3Jz" + "X3RvX2xhbmRtYXJrc19jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1l" + "ZGlhcGlwZS9mcmFtZXdvcmsvY2FsY3VsYXRvci5wcm90byKmBAopVGZMaXRl" + "VGVuc29yc1RvTGFuZG1hcmtzQ2FsY3VsYXRvck9wdGlvbnMSFQoNbnVtX2xh" + "bmRtYXJrcxgBIAEoBRIZChFpbnB1dF9pbWFnZV93aWR0aBgCIAEoBRIaChJp" + "bnB1dF9pbWFnZV9oZWlnaHQYAyABKAUSHgoPZmxpcF92ZXJ0aWNhbGx5GAQg" + "ASgIOgVmYWxzZRIgChFmbGlwX2hvcml6b250YWxseRgGIAEoCDoFZmFsc2US" + "FgoLbm9ybWFsaXplX3oYBSABKAI6ATESZAoVdmlzaWJpbGl0eV9hY3RpdmF0" + "aW9uGAcgASgOMj8ubWVkaWFwaXBlLlRmTGl0ZVRlbnNvcnNUb0xhbmRtYXJr" + "c0NhbGN1bGF0b3JPcHRpb25zLkFjdGl2YXRpb246BE5PTkUSYgoTcHJlc2Vu" + "Y2VfYWN0aXZhdGlvbhgIIAEoDjI/Lm1lZGlhcGlwZS5UZkxpdGVUZW5zb3Jz" + "VG9MYW5kbWFya3NDYWxjdWxhdG9yT3B0aW9ucy5BY3RpdmF0aW9uOgROT05F" + "IiMKCkFjdGl2YXRpb24SCAoETk9ORRAAEgsKB1NJR01PSUQQATJiCgNleHQS" + "HC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYyuDeeiABKAsyNC5tZWRp" + "YXBpcGUuVGZMaXRlVGVuc29yc1RvTGFuZG1hcmtzQ2FsY3VsYXRvck9wdGlv" + "bnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TfLiteTensorsToLandmarksCalculatorOptions), (MessageParser)(object)TfLiteTensorsToLandmarksCalculatorOptions.Parser, new string[8] { "NumLandmarks", "InputImageWidth", "InputImageHeight", "FlipVertically", "FlipHorizontally", "NormalizeZ", "VisibilityActivation", "PresenceActivation" }, (string[])null, new Type[1] { typeof(TfLiteTensorsToLandmarksCalculatorOptions.Types.Activation) }, (Extension[])(object)new Extension[1] { (Extension)TfLiteTensorsToLandmarksCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
