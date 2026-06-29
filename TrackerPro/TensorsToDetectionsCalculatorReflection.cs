using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TensorsToDetectionsCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TensorsToDetectionsCalculatorReflection()
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkNtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGVuc29yL3RlbnNvcnNfdG9fZGV0" + "ZWN0aW9uc19jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlw" + "ZS9mcmFtZXdvcmsvY2FsY3VsYXRvci5wcm90byKVCgokVGVuc29yc1RvRGV0" + "ZWN0aW9uc0NhbGN1bGF0b3JPcHRpb25zEhMKC251bV9jbGFzc2VzGAEgASgF" + "EhEKCW51bV9ib3hlcxgCIAEoBRISCgpudW1fY29vcmRzGAMgASgFEh0KFWtl" + "eXBvaW50X2Nvb3JkX29mZnNldBgJIAEoBRIYCg1udW1fa2V5cG9pbnRzGAog" + "ASgFOgEwEiIKF251bV92YWx1ZXNfcGVyX2tleXBvaW50GAsgASgFOgEyEhsK" + "EGJveF9jb29yZF9vZmZzZXQYDCABKAU6ATASEgoHeF9zY2FsZRgEIAEoAjoB" + "MBISCgd5X3NjYWxlGAUgASgCOgEwEhIKB3dfc2NhbGUYBiABKAI6ATASEgoH" + "aF9zY2FsZRgHIAEoAjoBMBIsCh1hcHBseV9leHBvbmVudGlhbF9vbl9ib3hf" + "c2l6ZRgNIAEoCDoFZmFsc2USIwoUcmV2ZXJzZV9vdXRwdXRfb3JkZXIYDiAB" + "KAg6BWZhbHNlEhYKDmlnbm9yZV9jbGFzc2VzGAggAygFEhkKDWFsbG93X2Ns" + "YXNzZXMYFSADKAVCAhABEhwKDXNpZ21vaWRfc2NvcmUYDyABKAg6BWZhbHNl" + "Eh0KFXNjb3JlX2NsaXBwaW5nX3RocmVzaBgQIAEoAhIeCg9mbGlwX3ZlcnRp" + "Y2FsbHkYEiABKAg6BWZhbHNlEhgKEG1pbl9zY29yZV90aHJlc2gYEyABKAIS" + "FwoLbWF4X3Jlc3VsdHMYFCABKAU6Ai0xElUKDnRlbnNvcl9tYXBwaW5nGBYg" + "ASgLMj0ubWVkaWFwaXBlLlRlbnNvcnNUb0RldGVjdGlvbnNDYWxjdWxhdG9y" + "T3B0aW9ucy5UZW5zb3JNYXBwaW5nEmYKFmJveF9ib3VuZGFyaWVzX2luZGlj" + "ZXMYFyABKAsyRC5tZWRpYXBpcGUuVGVuc29yc1RvRGV0ZWN0aW9uc0NhbGN1" + "bGF0b3JPcHRpb25zLkJveEJvdW5kYXJpZXNJbmRpY2VzSAASWgoKYm94X2Zv" + "cm1hdBgYIAEoDjI5Lm1lZGlhcGlwZS5UZW5zb3JzVG9EZXRlY3Rpb25zQ2Fs" + "Y3VsYXRvck9wdGlvbnMuQm94Rm9ybWF0OgtVTlNQRUNJRklFRBquAQoNVGVu" + "c29yTWFwcGluZxIfChdkZXRlY3Rpb25zX3RlbnNvcl9pbmRleBgBIAEoBRIc" + "ChRjbGFzc2VzX3RlbnNvcl9pbmRleBgCIAEoBRIbChNzY29yZXNfdGVuc29y" + "X2luZGV4GAMgASgFEiMKG251bV9kZXRlY3Rpb25zX3RlbnNvcl9pbmRleBgE" + "IAEoBRIcChRhbmNob3JzX3RlbnNvcl9pbmRleBgFIAEoBRpaChRCb3hCb3Vu" + "ZGFyaWVzSW5kaWNlcxIPCgR5bWluGAEgASgFOgEwEg8KBHhtaW4YAiABKAU6" + "ATESDwoEeW1heBgDIAEoBToBMhIPCgR4bWF4GAQgASgFOgEzIjoKCUJveEZv" + "cm1hdBIPCgtVTlNQRUNJRklFRBAAEggKBFlYSFcQARIICgRYWVdIEAISCAoE" + "WFlYWRADMl4KA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxiv" + "jYygASABKAsyLy5tZWRpYXBpcGUuVGVuc29yc1RvRGV0ZWN0aW9uc0NhbGN1" + "bGF0b3JPcHRpb25zQg0KC2JveF9pbmRpY2Vz"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TensorsToDetectionsCalculatorOptions), (MessageParser)(object)TensorsToDetectionsCalculatorOptions.Parser, new string[23]
			{
				"NumClasses", "NumBoxes", "NumCoords", "KeypointCoordOffset", "NumKeypoints", "NumValuesPerKeypoint", "BoxCoordOffset", "XScale", "YScale", "WScale",
				"HScale", "ApplyExponentialOnBoxSize", "ReverseOutputOrder", "IgnoreClasses", "AllowClasses", "SigmoidScore", "ScoreClippingThresh", "FlipVertically", "MinScoreThresh", "MaxResults",
				"TensorMapping", "BoxBoundariesIndices", "BoxFormat"
			}, new string[1] { "BoxIndices" }, new Type[1] { typeof(TensorsToDetectionsCalculatorOptions.Types.BoxFormat) }, (Extension[])(object)new Extension[1] { (Extension)TensorsToDetectionsCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
			{
				new GeneratedClrTypeInfo(typeof(TensorsToDetectionsCalculatorOptions.Types.TensorMapping), (MessageParser)(object)TensorsToDetectionsCalculatorOptions.Types.TensorMapping.Parser, new string[5] { "DetectionsTensorIndex", "ClassesTensorIndex", "ScoresTensorIndex", "NumDetectionsTensorIndex", "AnchorsTensorIndex" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(TensorsToDetectionsCalculatorOptions.Types.BoxBoundariesIndices), (MessageParser)(object)TensorsToDetectionsCalculatorOptions.Types.BoxBoundariesIndices.Parser, new string[4] { "Ymin", "Xmin", "Ymax", "Xmax" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
