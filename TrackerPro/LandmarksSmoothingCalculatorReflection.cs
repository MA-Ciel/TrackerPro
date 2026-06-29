using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LandmarksSmoothingCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LandmarksSmoothingCalculatorReflection()
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj9tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdXRpbC9sYW5kbWFya3Nfc21vb3Ro" + "aW5nX2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRosbWVkaWFwaXBlL2Zy" + "YW1ld29yay9jYWxjdWxhdG9yX29wdGlvbnMucHJvdG8i9QUKI0xhbmRtYXJr" + "c1Ntb290aGluZ0NhbGN1bGF0b3JPcHRpb25zEkwKCW5vX2ZpbHRlchgBIAEo" + "CzI3Lm1lZGlhcGlwZS5MYW5kbWFya3NTbW9vdGhpbmdDYWxjdWxhdG9yT3B0" + "aW9ucy5Ob0ZpbHRlckgAElgKD3ZlbG9jaXR5X2ZpbHRlchgCIAEoCzI9Lm1l" + "ZGlhcGlwZS5MYW5kbWFya3NTbW9vdGhpbmdDYWxjdWxhdG9yT3B0aW9ucy5W" + "ZWxvY2l0eUZpbHRlckgAElcKD29uZV9ldXJvX2ZpbHRlchgDIAEoCzI8Lm1l" + "ZGlhcGlwZS5MYW5kbWFya3NTbW9vdGhpbmdDYWxjdWxhdG9yT3B0aW9ucy5P" + "bmVFdXJvRmlsdGVySAAaCgoITm9GaWx0ZXIakwEKDlZlbG9jaXR5RmlsdGVy" + "EhYKC3dpbmRvd19zaXplGAEgASgFOgE1EhoKDnZlbG9jaXR5X3NjYWxlGAIg" + "ASgCOgIxMBInChhtaW5fYWxsb3dlZF9vYmplY3Rfc2NhbGUYAyABKAI6BTFl" + "LTA2EiQKFWRpc2FibGVfdmFsdWVfc2NhbGluZxgEIAEoCDoFZmFsc2UauQEK" + "DU9uZUV1cm9GaWx0ZXISFQoJZnJlcXVlbmN5GAEgASgCOgIzMBIVCgptaW5f" + "Y3V0b2ZmGAIgASgCOgExEg8KBGJldGEYAyABKAI6ATASGgoPZGVyaXZhdGVf" + "Y3V0b2ZmGAQgASgCOgExEicKGG1pbl9hbGxvd2VkX29iamVjdF9zY2FsZRgF" + "IAEoAjoFMWUtMDYSJAoVZGlzYWJsZV92YWx1ZV9zY2FsaW5nGAYgASgIOgVm" + "YWxzZTJdCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYhbSl" + "mwEgASgLMi4ubWVkaWFwaXBlLkxhbmRtYXJrc1Ntb290aGluZ0NhbGN1bGF0" + "b3JPcHRpb25zQhAKDmZpbHRlcl9vcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorOptionsReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LandmarksSmoothingCalculatorOptions), (MessageParser)(object)LandmarksSmoothingCalculatorOptions.Parser, new string[3] { "NoFilter", "VelocityFilter", "OneEuroFilter" }, new string[1] { "FilterOptions" }, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)LandmarksSmoothingCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[3]
			{
				new GeneratedClrTypeInfo(typeof(LandmarksSmoothingCalculatorOptions.Types.NoFilter), (MessageParser)(object)LandmarksSmoothingCalculatorOptions.Types.NoFilter.Parser, (string[])null, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(LandmarksSmoothingCalculatorOptions.Types.VelocityFilter), (MessageParser)(object)LandmarksSmoothingCalculatorOptions.Types.VelocityFilter.Parser, new string[4] { "WindowSize", "VelocityScale", "MinAllowedObjectScale", "DisableValueScaling" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(LandmarksSmoothingCalculatorOptions.Types.OneEuroFilter), (MessageParser)(object)LandmarksSmoothingCalculatorOptions.Types.OneEuroFilter.Parser, new string[6] { "Frequency", "MinCutoff", "Beta", "DerivateCutoff", "MinAllowedObjectScale", "DisableValueScaling" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
