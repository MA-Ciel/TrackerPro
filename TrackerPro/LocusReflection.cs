using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LocusReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LocusReflection()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjJtZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMvYW5ub3RhdGlvbi9sb2N1" + "cy5wcm90bxIJbWVkaWFwaXBlGjptZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1h" + "dHMvYW5ub3RhdGlvbi9yYXN0ZXJpemF0aW9uLnByb3RvIt8CCgVMb2N1cxIu" + "Cgpsb2N1c190eXBlGAEgASgOMhoubWVkaWFwaXBlLkxvY3VzLkxvY3VzVHlw" + "ZRIQCghsb2N1c19pZBgCIAEoBhIVCg1sb2N1c19pZF9zZWVkGAYgASgGEhwK" + "DmNvbmNhdGVuYXRhYmxlGAUgASgIOgR0cnVlEiwKDGJvdW5kaW5nX2JveBgD" + "IAEoCzIWLm1lZGlhcGlwZS5Cb3VuZGluZ0JveBIVCgl0aW1lc3RhbXAYByAB" + "KAU6Ai0xEigKBnJlZ2lvbhgEIAEoCzIYLm1lZGlhcGlwZS5SYXN0ZXJpemF0" + "aW9uEikKD2NvbXBvbmVudF9sb2N1cxgIIAMoCzIQLm1lZGlhcGlwZS5Mb2N1" + "cyJFCglMb2N1c1R5cGUSCgoGR0xPQkFMEAESEAoMQk9VTkRJTkdfQk9YEAIS" + "CgoGUkVHSU9OEAMSDgoKVklERU9fVFVCRRAEIlAKC0JvdW5kaW5nQm94Eg4K" + "BmxlZnRfeBgBIAEoBRIPCgd1cHBlcl95GAIgASgFEg8KB3JpZ2h0X3gYAyAB" + "KAUSDwoHbG93ZXJfeRgEIAEoBUID+AEB"), (FileDescriptor[])(object)new FileDescriptor[1] { RasterizationReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(Locus), (MessageParser)(object)Locus.Parser, new string[8] { "LocusType", "LocusId", "LocusIdSeed", "Concatenatable", "BoundingBox", "Timestamp", "Region", "ComponentLocus" }, (string[])null, new Type[1] { typeof(Locus.Types.LocusType) }, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(BoundingBox), (MessageParser)(object)BoundingBox.Parser, new string[4] { "LeftX", "UpperY", "RightX", "LowerY" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
