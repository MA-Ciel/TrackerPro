using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TfliteCustomOpResolverCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TfliteCustomOpResolverCalculatorReflection()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkdtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGZsaXRlL3RmbGl0ZV9jdXN0b21f" + "b3BfcmVzb2x2ZXJfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRp" + "YXBpcGUvZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8iowEKJ1RmTGl0ZUN1" + "c3RvbU9wUmVzb2x2ZXJDYWxjdWxhdG9yT3B0aW9ucxIWCgd1c2VfZ3B1GAEg" + "ASgIOgVmYWxzZTJgCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlv" + "bnMYgZqaeCABKAsyMi5tZWRpYXBpcGUuVGZMaXRlQ3VzdG9tT3BSZXNvbHZl" + "ckNhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TfLiteCustomOpResolverCalculatorOptions), (MessageParser)(object)TfLiteCustomOpResolverCalculatorOptions.Parser, new string[1] { "UseGpu" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)TfLiteCustomOpResolverCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
