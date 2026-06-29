using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TfliteTensorsToDetectionsCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TfliteTensorsToDetectionsCalculatorReflection()
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkptZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGZsaXRlL3RmbGl0ZV90ZW5zb3Jz" + "X3RvX2RldGVjdGlvbnNfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRt" + "ZWRpYXBpcGUvZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8i+QQKKlRmTGl0" + "ZVRlbnNvcnNUb0RldGVjdGlvbnNDYWxjdWxhdG9yT3B0aW9ucxITCgtudW1f" + "Y2xhc3NlcxgBIAEoBRIRCgludW1fYm94ZXMYAiABKAUSEgoKbnVtX2Nvb3Jk" + "cxgDIAEoBRIdChVrZXlwb2ludF9jb29yZF9vZmZzZXQYCSABKAUSGAoNbnVt" + "X2tleXBvaW50cxgKIAEoBToBMBIiChdudW1fdmFsdWVzX3Blcl9rZXlwb2lu" + "dBgLIAEoBToBMhIbChBib3hfY29vcmRfb2Zmc2V0GAwgASgFOgEwEhIKB3hf" + "c2NhbGUYBCABKAI6ATASEgoHeV9zY2FsZRgFIAEoAjoBMBISCgd3X3NjYWxl" + "GAYgASgCOgEwEhIKB2hfc2NhbGUYByABKAI6ATASLAodYXBwbHlfZXhwb25l" + "bnRpYWxfb25fYm94X3NpemUYDSABKAg6BWZhbHNlEiMKFHJldmVyc2Vfb3V0" + "cHV0X29yZGVyGA4gASgIOgVmYWxzZRIWCg5pZ25vcmVfY2xhc3NlcxgIIAMo" + "BRIcCg1zaWdtb2lkX3Njb3JlGA8gASgIOgVmYWxzZRIdChVzY29yZV9jbGlw" + "cGluZ190aHJlc2gYECABKAISHgoPZmxpcF92ZXJ0aWNhbGx5GBIgASgIOgVm" + "YWxzZRIYChBtaW5fc2NvcmVfdGhyZXNoGBMgASgCMmMKA2V4dBIcLm1lZGlh" + "cGlwZS5DYWxjdWxhdG9yT3B0aW9ucxiYisZ1IAEoCzI1Lm1lZGlhcGlwZS5U" + "ZkxpdGVUZW5zb3JzVG9EZXRlY3Rpb25zQ2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TfLiteTensorsToDetectionsCalculatorOptions), (MessageParser)(object)TfLiteTensorsToDetectionsCalculatorOptions.Parser, new string[18]
			{
				"NumClasses", "NumBoxes", "NumCoords", "KeypointCoordOffset", "NumKeypoints", "NumValuesPerKeypoint", "BoxCoordOffset", "XScale", "YScale", "WScale",
				"HScale", "ApplyExponentialOnBoxSize", "ReverseOutputOrder", "IgnoreClasses", "SigmoidScore", "ScoreClippingThresh", "FlipVertically", "MinScoreThresh"
			}, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)TfLiteTensorsToDetectionsCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
