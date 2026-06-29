using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class OpencvVideoEncoderCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static OpencvVideoEncoderCalculatorReflection()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkFtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vb3BlbmN2X3ZpZGVvX2Vu" + "Y29kZXJfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUv" + "ZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8i1AEKI09wZW5DdlZpZGVvRW5j" + "b2RlckNhbGN1bGF0b3JPcHRpb25zEg0KBWNvZGVjGAEgASgJEhQKDHZpZGVv" + "X2Zvcm1hdBgCIAEoCRILCgNmcHMYAyABKAESDQoFd2lkdGgYBCABKAUSDgoG" + "aGVpZ2h0GAUgASgFMlwKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0" + "aW9ucxj7uZNjIAEoCzIuLm1lZGlhcGlwZS5PcGVuQ3ZWaWRlb0VuY29kZXJD" + "YWxjdWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(OpenCvVideoEncoderCalculatorOptions), (MessageParser)(object)OpenCvVideoEncoderCalculatorOptions.Parser, new string[5] { "Codec", "VideoFormat", "Fps", "Width", "Height" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)OpenCvVideoEncoderCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
