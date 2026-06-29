using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LocationDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LocationDataReflection()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ci9tZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMvbG9jYXRpb25fZGF0YS5w" + "cm90bxIJbWVkaWFwaXBlGjptZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMv" + "YW5ub3RhdGlvbi9yYXN0ZXJpemF0aW9uLnByb3RvItUFCgxMb2NhdGlvbkRh" + "dGESLgoGZm9ybWF0GAEgASgOMh4ubWVkaWFwaXBlLkxvY2F0aW9uRGF0YS5G" + "b3JtYXQSOQoMYm91bmRpbmdfYm94GAIgASgLMiMubWVkaWFwaXBlLkxvY2F0" + "aW9uRGF0YS5Cb3VuZGluZ0JveBJKChVyZWxhdGl2ZV9ib3VuZGluZ19ib3gY" + "AyABKAsyKy5tZWRpYXBpcGUuTG9jYXRpb25EYXRhLlJlbGF0aXZlQm91bmRp" + "bmdCb3gSMAoEbWFzaxgEIAEoCzIiLm1lZGlhcGlwZS5Mb2NhdGlvbkRhdGEu" + "QmluYXJ5TWFzaxJEChJyZWxhdGl2ZV9rZXlwb2ludHMYBSADKAsyKC5tZWRp" + "YXBpcGUuTG9jYXRpb25EYXRhLlJlbGF0aXZlS2V5cG9pbnQaSAoLQm91bmRp" + "bmdCb3gSDAoEeG1pbhgBIAEoBRIMCgR5bWluGAIgASgFEg0KBXdpZHRoGAMg" + "ASgFEg4KBmhlaWdodBgEIAEoBRpQChNSZWxhdGl2ZUJvdW5kaW5nQm94EgwK" + "BHhtaW4YASABKAISDAoEeW1pbhgCIAEoAhINCgV3aWR0aBgDIAEoAhIOCgZo" + "ZWlnaHQYBCABKAIaXAoKQmluYXJ5TWFzaxINCgV3aWR0aBgBIAEoBRIOCgZo" + "ZWlnaHQYAiABKAUSLwoNcmFzdGVyaXphdGlvbhgDIAEoCzIYLm1lZGlhcGlw" + "ZS5SYXN0ZXJpemF0aW9uGk8KEFJlbGF0aXZlS2V5cG9pbnQSCQoBeBgBIAEo" + "AhIJCgF5GAIgASgCEhYKDmtleXBvaW50X2xhYmVsGAMgASgJEg0KBXNjb3Jl" + "GAQgASgCIksKBkZvcm1hdBIKCgZHTE9CQUwQABIQCgxCT1VORElOR19CT1gQ" + "ARIZChVSRUxBVElWRV9CT1VORElOR19CT1gQAhIICgRNQVNLEANCNwoiY29t" + "Lmdvb2dsZS5tZWRpYXBpcGUuZm9ybWF0cy5wcm90b0IRTG9jYXRpb25EYXRh" + "UHJvdG8="), (FileDescriptor[])(object)new FileDescriptor[1] { RasterizationReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LocationData), (MessageParser)(object)LocationData.Parser, new string[5] { "Format", "BoundingBox", "RelativeBoundingBox", "Mask", "RelativeKeypoints" }, (string[])null, new Type[1] { typeof(LocationData.Types.Format) }, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[4]
			{
				new GeneratedClrTypeInfo(typeof(LocationData.Types.BoundingBox), (MessageParser)(object)LocationData.Types.BoundingBox.Parser, new string[4] { "Xmin", "Ymin", "Width", "Height" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(LocationData.Types.RelativeBoundingBox), (MessageParser)(object)LocationData.Types.RelativeBoundingBox.Parser, new string[4] { "Xmin", "Ymin", "Width", "Height" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(LocationData.Types.BinaryMask), (MessageParser)(object)LocationData.Types.BinaryMask.Parser, new string[3] { "Width", "Height", "Rasterization" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(LocationData.Types.RelativeKeypoint), (MessageParser)(object)LocationData.Types.RelativeKeypoint.Parser, new string[4] { "X", "Y", "KeypointLabel", "Score" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
