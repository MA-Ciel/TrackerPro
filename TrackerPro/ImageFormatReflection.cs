using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ImageFormatReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ImageFormatReflection()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ci5tZWRpYXBpcGUvZnJhbWV3b3JrL2Zvcm1hdHMvaW1hZ2VfZm9ybWF0LnBy" + "b3RvEgltZWRpYXBpcGUixgEKC0ltYWdlRm9ybWF0IrYBCgZGb3JtYXQSCwoH" + "VU5LTk9XThAAEggKBFNSR0IQARIJCgVTUkdCQRACEgkKBUdSQVk4EAMSCgoG" + "R1JBWTE2EAQSDQoJWUNCQ1I0MjBQEAUSDwoLWUNCQ1I0MjBQMTAQBhIKCgZT" + "UkdCNDgQBxILCgdTUkdCQTY0EAgSCwoHVkVDMzJGMRAJEgsKB1ZFQzMyRjIQ" + "DBILCgdWRUMzMkY0EA0SCAoETEFCOBAKEgkKBVNCR1JBEAtCNgoiY29tLmdv" + "b2dsZS5tZWRpYXBpcGUuZm9ybWF0cy5wcm90b0IQSW1hZ2VGb3JtYXRQcm90" + "bw=="), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ImageFormat), (MessageParser)(object)ImageFormat.Parser, (string[])null, (string[])null, new Type[1] { typeof(ImageFormat.Types.Format) }, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
