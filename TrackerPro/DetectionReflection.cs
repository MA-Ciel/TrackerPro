using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class DetectionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static DetectionReflection()
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CittZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMvZGV0ZWN0aW9uLnByb3Rv" + "EgltZWRpYXBpcGUaL21lZGlhcGlwZS9mcmFtZXdvcmsvZm9ybWF0cy9sb2Nh" + "dGlvbl9kYXRhLnByb3RvIt4CCglEZXRlY3Rpb24SDQoFbGFiZWwYASADKAkS" + "FAoIbGFiZWxfaWQYAiADKAVCAhABEhEKBXNjb3JlGAMgAygCQgIQARIuCg1s" + "b2NhdGlvbl9kYXRhGAQgASgLMhcubWVkaWFwaXBlLkxvY2F0aW9uRGF0YRIT" + "CgtmZWF0dXJlX3RhZxgFIAEoCRIQCgh0cmFja19pZBgGIAEoCRIUCgxkZXRl" + "Y3Rpb25faWQYByABKAMSRwoVYXNzb2NpYXRlZF9kZXRlY3Rpb25zGAggAygL" + "MigubWVkaWFwaXBlLkRldGVjdGlvbi5Bc3NvY2lhdGVkRGV0ZWN0aW9uEhQK" + "DGRpc3BsYXlfbmFtZRgJIAMoCRIWCg50aW1lc3RhbXBfdXNlYxgKIAEoAxo1" + "ChNBc3NvY2lhdGVkRGV0ZWN0aW9uEgoKAmlkGAEgASgFEhIKCmNvbmZpZGVu" + "Y2UYAiABKAIiOAoNRGV0ZWN0aW9uTGlzdBInCglkZXRlY3Rpb24YASADKAsy" + "FC5tZWRpYXBpcGUuRGV0ZWN0aW9uQjQKImNvbS5nb29nbGUubWVkaWFwaXBl" + "LmZvcm1hdHMucHJvdG9CDkRldGVjdGlvblByb3Rv"), (FileDescriptor[])(object)new FileDescriptor[1] { LocationDataReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Detection), (MessageParser)(object)Detection.Parser, new string[10] { "Label", "LabelId", "Score", "LocationData", "FeatureTag", "TrackId", "DetectionId", "AssociatedDetections", "DisplayName", "TimestampUsec" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(Detection.Types.AssociatedDetection), (MessageParser)(object)Detection.Types.AssociatedDetection.Parser, new string[2] { "Id", "Confidence" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			}),
			new GeneratedClrTypeInfo(typeof(DetectionList), (MessageParser)(object)DetectionList.Parser, new string[1] { "Detection" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
