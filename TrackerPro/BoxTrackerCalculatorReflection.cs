using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class BoxTrackerCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BoxTrackerCalculatorReflection()
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjhtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vYm94X3RyYWNrZXJfY2Fs" + "Y3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJhbWV3b3Jr" + "L2NhbGN1bGF0b3IucHJvdG8aKW1lZGlhcGlwZS91dGlsL3RyYWNraW5nL2Jv" + "eF90cmFja2VyLnByb3RvIqgDChtCb3hUcmFja2VyQ2FsY3VsYXRvck9wdGlv" + "bnMSNQoPdHJhY2tlcl9vcHRpb25zGAEgASgLMhwubWVkaWFwaXBlLkJveFRy" + "YWNrZXJPcHRpb25zEjYKEGluaXRpYWxfcG9zaXRpb24YAiABKAsyHC5tZWRp" + "YXBpcGUuVGltZWRCb3hQcm90b0xpc3QSJgoXdmlzdWFsaXplX3RyYWNraW5n" + "X2RhdGEYAyABKAg6BWZhbHNlEh4KD3Zpc3VhbGl6ZV9zdGF0ZRgEIAEoCDoF" + "ZmFsc2USJwoYdmlzdWFsaXplX2ludGVybmFsX3N0YXRlGAUgASgIOgVmYWxz" + "ZRIqCh9zdHJlYW1pbmdfdHJhY2tfZGF0YV9jYWNoZV9zaXplGAYgASgFOgEw" + "EiYKG3N0YXJ0X3Bvc190cmFuc2l0aW9uX2ZyYW1lcxgHIAEoBToBMDJVCgNl" + "eHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMY9KSUgAEgASgLMiYu" + "bWVkaWFwaXBlLkJveFRyYWNrZXJDYWxjdWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			BoxTrackerReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(BoxTrackerCalculatorOptions), (MessageParser)(object)BoxTrackerCalculatorOptions.Parser, new string[7] { "TrackerOptions", "InitialPosition", "VisualizeTrackingData", "VisualizeState", "VisualizeInternalState", "StreamingTrackDataCacheSize", "StartPosTransitionFrames" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)BoxTrackerCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
