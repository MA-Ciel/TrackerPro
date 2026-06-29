using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class SsdAnchorsCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SsdAnchorsCalculatorReflection()
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjltZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGZsaXRlL3NzZF9hbmNob3JzX2Nh" + "bGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1ld29y" + "ay9jYWxjdWxhdG9yLnByb3RvGjltZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1h" + "dHMvb2JqZWN0X2RldGVjdGlvbi9hbmNob3IucHJvdG8i1wUKG1NzZEFuY2hv" + "cnNDYWxjdWxhdG9yT3B0aW9ucxIYChBpbnB1dF9zaXplX3dpZHRoGAEgASgF" + "EhkKEWlucHV0X3NpemVfaGVpZ2h0GAIgASgFEhEKCW1pbl9zY2FsZRgDIAEo" + "AhIRCgltYXhfc2NhbGUYBCABKAISHAoPYW5jaG9yX29mZnNldF94GAUgASgC" + "OgMwLjUSHAoPYW5jaG9yX29mZnNldF95GAYgASgCOgMwLjUSEgoKbnVtX2xh" + "eWVycxgHIAEoBRIZChFmZWF0dXJlX21hcF93aWR0aBgIIAMoBRIaChJmZWF0" + "dXJlX21hcF9oZWlnaHQYCSADKAUSDwoHc3RyaWRlcxgKIAMoBRIVCg1hc3Bl" + "Y3RfcmF0aW9zGAsgAygCEisKHHJlZHVjZV9ib3hlc19pbl9sb3dlc3RfbGF5" + "ZXIYDCABKAg6BWZhbHNlEioKH2ludGVycG9sYXRlZF9zY2FsZV9hc3BlY3Rf" + "cmF0aW8YDSABKAI6ATESIAoRZml4ZWRfYW5jaG9yX3NpemUYDiABKAg6BWZh" + "bHNlEisKHG11bHRpc2NhbGVfYW5jaG9yX2dlbmVyYXRpb24YDyABKAg6BWZh" + "bHNlEhQKCW1pbl9sZXZlbBgQIAEoBToBMxIUCgltYXhfbGV2ZWwYESABKAU6" + "ATcSFwoMYW5jaG9yX3NjYWxlGBIgASgCOgE0EhwKEXNjYWxlc19wZXJfb2N0" + "YXZlGBMgASgFOgEyEiMKFW5vcm1hbGl6ZV9jb29yZGluYXRlcxgUIAEoCDoE" + "dHJ1ZRIoCg1maXhlZF9hbmNob3JzGBUgAygLMhEubWVkaWFwaXBlLkFuY2hv" + "cjJUCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMY/7jzdSAB" + "KAsyJi5tZWRpYXBpcGUuU3NkQW5jaG9yc0NhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			AnchorReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(SsdAnchorsCalculatorOptions), (MessageParser)(object)SsdAnchorsCalculatorOptions.Parser, new string[21]
			{
				"InputSizeWidth", "InputSizeHeight", "MinScale", "MaxScale", "AnchorOffsetX", "AnchorOffsetY", "NumLayers", "FeatureMapWidth", "FeatureMapHeight", "Strides",
				"AspectRatios", "ReduceBoxesInLowestLayer", "InterpolatedScaleAspectRatio", "FixedAnchorSize", "MultiscaleAnchorGeneration", "MinLevel", "MaxLevel", "AnchorScale", "ScalesPerOctave", "NormalizeCoordinates",
				"FixedAnchors"
			}, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)SsdAnchorsCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
