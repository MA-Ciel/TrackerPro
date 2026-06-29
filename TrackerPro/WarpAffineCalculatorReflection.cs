using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class WarpAffineCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static WarpAffineCalculatorReflection()
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjhtZWRpYXBpcGUvY2FsY3VsYXRvcnMvaW1hZ2Uvd2FycF9hZmZpbmVfY2Fs" + "Y3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRpYXBpcGUvZnJhbWV3b3Jr" + "L2NhbGN1bGF0b3IucHJvdG8aHm1lZGlhcGlwZS9ncHUvZ3B1X29yaWdpbi5w" + "cm90byLQAwobV2FycEFmZmluZUNhbGN1bGF0b3JPcHRpb25zEkYKC2JvcmRl" + "cl9tb2RlGAEgASgOMjEubWVkaWFwaXBlLldhcnBBZmZpbmVDYWxjdWxhdG9y" + "T3B0aW9ucy5Cb3JkZXJNb2RlEi0KCmdwdV9vcmlnaW4YAiABKA4yGS5tZWRp" + "YXBpcGUuR3B1T3JpZ2luLk1vZGUSSwoNaW50ZXJwb2xhdGlvbhgDIAEoDjI0" + "Lm1lZGlhcGlwZS5XYXJwQWZmaW5lQ2FsY3VsYXRvck9wdGlvbnMuSW50ZXJw" + "b2xhdGlvbiJLCgpCb3JkZXJNb2RlEhYKEkJPUkRFUl9VTlNQRUNJRklFRBAA" + "Eg8KC0JPUkRFUl9aRVJPEAESFAoQQk9SREVSX1JFUExJQ0FURRACIkkKDUlu" + "dGVycG9sYXRpb24SFQoRSU5URVJfVU5TUEVDSUZJRUQQABIQCgxJTlRFUl9M" + "SU5FQVIQARIPCgtJTlRFUl9DVUJJQxACMlUKA2V4dBIcLm1lZGlhcGlwZS5D" + "YWxjdWxhdG9yT3B0aW9ucxjHu5iyASABKAsyJi5tZWRpYXBpcGUuV2FycEFm" + "ZmluZUNhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			GpuOriginReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(WarpAffineCalculatorOptions), (MessageParser)(object)WarpAffineCalculatorOptions.Parser, new string[3] { "BorderMode", "GpuOrigin", "Interpolation" }, (string[])null, new Type[2]
			{
				typeof(WarpAffineCalculatorOptions.Types.BorderMode),
				typeof(WarpAffineCalculatorOptions.Types.Interpolation)
			}, (Extension[])(object)new Extension[1] { (Extension)WarpAffineCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
