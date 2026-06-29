using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class ImageToTensorCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static ImageToTensorCalculatorReflection()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Cj1tZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGVuc29yL2ltYWdlX3RvX3RlbnNv" + "cl9jYWxjdWxhdG9yLnByb3RvEgltZWRpYXBpcGUaJG1lZGlhcGlwZS9mcmFt" + "ZXdvcmsvY2FsY3VsYXRvci5wcm90bxoebWVkaWFwaXBlL2dwdS9ncHVfb3Jp" + "Z2luLnByb3RvIqAGCh5JbWFnZVRvVGVuc29yQ2FsY3VsYXRvck9wdGlvbnMS" + "GwoTb3V0cHV0X3RlbnNvcl93aWR0aBgBIAEoBRIcChRvdXRwdXRfdGVuc29y" + "X2hlaWdodBgCIAEoBRIZChFrZWVwX2FzcGVjdF9yYXRpbxgDIAEoCBJZChlv" + "dXRwdXRfdGVuc29yX2Zsb2F0X3JhbmdlGAQgASgLMjQubWVkaWFwaXBlLklt" + "YWdlVG9UZW5zb3JDYWxjdWxhdG9yT3B0aW9ucy5GbG9hdFJhbmdlSAASVQoX" + "b3V0cHV0X3RlbnNvcl9pbnRfcmFuZ2UYByABKAsyMi5tZWRpYXBpcGUuSW1h" + "Z2VUb1RlbnNvckNhbGN1bGF0b3JPcHRpb25zLkludFJhbmdlSAASVwoYb3V0" + "cHV0X3RlbnNvcl91aW50X3JhbmdlGAggASgLMjMubWVkaWFwaXBlLkltYWdl" + "VG9UZW5zb3JDYWxjdWxhdG9yT3B0aW9ucy5VSW50UmFuZ2VIABItCgpncHVf" + "b3JpZ2luGAUgASgOMhkubWVkaWFwaXBlLkdwdU9yaWdpbi5Nb2RlEkkKC2Jv" + "cmRlcl9tb2RlGAYgASgOMjQubWVkaWFwaXBlLkltYWdlVG9UZW5zb3JDYWxj" + "dWxhdG9yT3B0aW9ucy5Cb3JkZXJNb2RlGiYKCkZsb2F0UmFuZ2USCwoDbWlu" + "GAEgASgCEgsKA21heBgCIAEoAhokCghJbnRSYW5nZRILCgNtaW4YASABKAMS" + "CwoDbWF4GAIgASgDGiUKCVVJbnRSYW5nZRILCgNtaW4YASABKAQSCwoDbWF4" + "GAIgASgEIksKCkJvcmRlck1vZGUSFgoSQk9SREVSX1VOU1BFQ0lGSUVEEAAS" + "DwoLQk9SREVSX1pFUk8QARIUChBCT1JERVJfUkVQTElDQVRFEAIyWAoDZXh0" + "EhwubWVkaWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGNPqt58BIAEoCzIpLm1l" + "ZGlhcGlwZS5JbWFnZVRvVGVuc29yQ2FsY3VsYXRvck9wdGlvbnNCBwoFcmFu" + "Z2U="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			GpuOriginReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(ImageToTensorCalculatorOptions), (MessageParser)(object)ImageToTensorCalculatorOptions.Parser, new string[8] { "OutputTensorWidth", "OutputTensorHeight", "KeepAspectRatio", "OutputTensorFloatRange", "OutputTensorIntRange", "OutputTensorUintRange", "GpuOrigin", "BorderMode" }, new string[1] { "Range" }, new Type[1] { typeof(ImageToTensorCalculatorOptions.Types.BorderMode) }, (Extension[])(object)new Extension[1] { (Extension)ImageToTensorCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[3]
			{
				new GeneratedClrTypeInfo(typeof(ImageToTensorCalculatorOptions.Types.FloatRange), (MessageParser)(object)ImageToTensorCalculatorOptions.Types.FloatRange.Parser, new string[2] { "Min", "Max" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(ImageToTensorCalculatorOptions.Types.IntRange), (MessageParser)(object)ImageToTensorCalculatorOptions.Types.IntRange.Parser, new string[2] { "Min", "Max" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(ImageToTensorCalculatorOptions.Types.UIntRange), (MessageParser)(object)ImageToTensorCalculatorOptions.Types.UIntRange.Parser, new string[2] { "Min", "Max" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
