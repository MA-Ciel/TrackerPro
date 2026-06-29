using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ConstantSidePacketCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ConstantSidePacketCalculatorReflection()
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkBtZWRpYXBpcGUvY2FsY3VsYXRvcnMvY29yZS9jb25zdGFudF9zaWRlX3Bh" + "Y2tldF9jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9m" + "cmFtZXdvcmsvY2FsY3VsYXRvci5wcm90bxowbWVkaWFwaXBlL2ZyYW1ld29y" + "ay9mb3JtYXRzL2NsYXNzaWZpY2F0aW9uLnByb3RvGiptZWRpYXBpcGUvZnJh" + "bWV3b3JrL2Zvcm1hdHMvbGFuZG1hcmsucHJvdG8aNG1lZGlhcGlwZS9mcmFt" + "ZXdvcmsvZm9ybWF0cy90aW1lX3Nlcmllc19oZWFkZXIucHJvdG8ivgQKI0Nv" + "bnN0YW50U2lkZVBhY2tldENhbGN1bGF0b3JPcHRpb25zElEKBnBhY2tldBgB" + "IAMoCzJBLm1lZGlhcGlwZS5Db25zdGFudFNpZGVQYWNrZXRDYWxjdWxhdG9y" + "T3B0aW9ucy5Db25zdGFudFNpZGVQYWNrZXQa5AIKEkNvbnN0YW50U2lkZVBh" + "Y2tldBITCglpbnRfdmFsdWUYASABKAVIABIVCgtmbG9hdF92YWx1ZRgCIAEo" + "AkgAEhQKCmJvb2xfdmFsdWUYAyABKAhIABIWCgxzdHJpbmdfdmFsdWUYBCAB" + "KAlIABIWCgx1aW50NjRfdmFsdWUYBSABKARIABJCChljbGFzc2lmaWNhdGlv" + "bl9saXN0X3ZhbHVlGAYgASgLMh0ubWVkaWFwaXBlLkNsYXNzaWZpY2F0aW9u" + "TGlzdEgAEjYKE2xhbmRtYXJrX2xpc3RfdmFsdWUYByABKAsyFy5tZWRpYXBp" + "cGUuTGFuZG1hcmtMaXN0SAASFgoMZG91YmxlX3ZhbHVlGAkgASgBSAASPwoY" + "dGltZV9zZXJpZXNfaGVhZGVyX3ZhbHVlGAogASgLMhsubWVkaWFwaXBlLlRp" + "bWVTZXJpZXNIZWFkZXJIAEIHCgV2YWx1ZTJdCgNleHQSHC5tZWRpYXBpcGUu" + "Q2FsY3VsYXRvck9wdGlvbnMYharuigEgASgLMi4ubWVkaWFwaXBlLkNvbnN0" + "YW50U2lkZVBhY2tldENhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[4]
		{
			CalculatorReflection.Descriptor,
			ClassificationReflection.Descriptor,
			LandmarkReflection.Descriptor,
			TimeSeriesHeaderReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ConstantSidePacketCalculatorOptions), (MessageParser)(object)ConstantSidePacketCalculatorOptions.Parser, new string[1] { "Packet" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)ConstantSidePacketCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(ConstantSidePacketCalculatorOptions.Types.ConstantSidePacket), (MessageParser)(object)ConstantSidePacketCalculatorOptions.Types.ConstantSidePacket.Parser, new string[9] { "IntValue", "FloatValue", "BoolValue", "StringValue", "Uint64Value", "ClassificationListValue", "LandmarkListValue", "DoubleValue", "TimeSeriesHeaderValue" }, new string[1] { "Value" }, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
