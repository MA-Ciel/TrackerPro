using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class LandmarksToTensorCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static LandmarksToTensorCalculatorReflection()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkFtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGVuc29yL2xhbmRtYXJrc190b190" + "ZW5zb3JfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUv" + "ZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8ipwIKIkxhbmRtYXJrc1RvVGVu" + "c29yQ2FsY3VsYXRvck9wdGlvbnMSSwoKYXR0cmlidXRlcxgBIAMoDjI3Lm1l" + "ZGlhcGlwZS5MYW5kbWFya3NUb1RlbnNvckNhbGN1bGF0b3JPcHRpb25zLkF0" + "dHJpYnV0ZRIWCgdmbGF0dGVuGAIgASgIOgVmYWxzZSI+CglBdHRyaWJ1dGUS" + "BQoBWBAAEgUKAVkQARIFCgFaEAISDgoKVklTSUJJTElUWRADEgwKCFBSRVNF" + "TkNFEAQyXAoDZXh0EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGPum" + "obwBIAEoCzItLm1lZGlhcGlwZS5MYW5kbWFya3NUb1RlbnNvckNhbGN1bGF0" + "b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(LandmarksToTensorCalculatorOptions), (MessageParser)(object)LandmarksToTensorCalculatorOptions.Parser, new string[2] { "Attributes", "Flatten" }, (string[])null, new Type[1] { typeof(LandmarksToTensorCalculatorOptions.Types.Attribute) }, (Extension[])(object)new Extension[1] { (Extension)LandmarksToTensorCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
