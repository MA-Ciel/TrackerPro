using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class FlowPackagerCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FlowPackagerCalculatorReflection()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjptZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vZmxvd19wYWNrYWdlcl9j" + "YWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFtZXdv" + "cmsvY2FsY3VsYXRvci5wcm90bxorbWVkaWFwaXBlL3V0aWwvdHJhY2tpbmcv" + "Zmxvd19wYWNrYWdlci5wcm90byKFAgodRmxvd1BhY2thZ2VyQ2FsY3VsYXRv" + "ck9wdGlvbnMSPQoVZmxvd19wYWNrYWdlcl9vcHRpb25zGAEgASgLMh4ubWVk" + "aWFwaXBlLkZsb3dQYWNrYWdlck9wdGlvbnMSJQoXY2FjaGluZ19jaHVua19z" + "aXplX21zZWMYAiABKAU6BDI1MDASJQoRY2FjaGVfZmlsZV9mb3JtYXQYAyAB" + "KAk6CmNodW5rXyUwNGQyVwoDZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JP" + "cHRpb25zGLP4qoEBIAEoCzIoLm1lZGlhcGlwZS5GbG93UGFja2FnZXJDYWxj" + "dWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			FlowPackagerReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(FlowPackagerCalculatorOptions), (MessageParser)(object)FlowPackagerCalculatorOptions.Parser, new string[3] { "FlowPackagerOptions", "CachingChunkSizeMsec", "CacheFileFormat" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)FlowPackagerCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
