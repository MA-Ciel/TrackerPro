using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class FilterDetectionsCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FilterDetectionsCalculatorReflection()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj1tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdXRpbC9maWx0ZXJfZGV0ZWN0aW9u" + "c19jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFt" + "ZXdvcmsvY2FsY3VsYXRvci5wcm90byLDAQohRmlsdGVyRGV0ZWN0aW9uc0Nh" + "bGN1bGF0b3JPcHRpb25zEhEKCW1pbl9zY29yZRgBIAEoAhIWCg5taW5fcGl4" + "ZWxfc2l6ZRgCIAEoAhIWCg5tYXhfcGl4ZWxfc2l6ZRgDIAEoAjJbCgNleHQS" + "HC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMY9IjKvAEgASgLMiwubWVk" + "aWFwaXBlLkZpbHRlckRldGVjdGlvbnNDYWxjdWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(FilterDetectionsCalculatorOptions), (MessageParser)(object)FilterDetectionsCalculatorOptions.Parser, new string[3] { "MinScore", "MinPixelSize", "MaxPixelSize" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)FilterDetectionsCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
