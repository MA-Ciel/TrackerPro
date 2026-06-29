using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class FlowToImageCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FlowToImageCalculatorReflection()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjptZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vZmxvd190b19pbWFnZV9j" + "YWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFtZXdv" + "cmsvY2FsY3VsYXRvci5wcm90byKkAQocRmxvd1RvSW1hZ2VDYWxjdWxhdG9y" + "T3B0aW9ucxIWCgltaW5fdmFsdWUYASABKAI6Ay00MBIVCgltYXhfdmFsdWUY" + "AiABKAI6AjQwMlUKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9u" + "cxjwu5IhIAEoCzInLm1lZGlhcGlwZS5GbG93VG9JbWFnZUNhbGN1bGF0b3JP" + "cHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(FlowToImageCalculatorOptions), (MessageParser)(object)FlowToImageCalculatorOptions.Parser, new string[2] { "MinValue", "MaxValue" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)FlowToImageCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
