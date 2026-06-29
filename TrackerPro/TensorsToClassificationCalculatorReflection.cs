using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class TensorsToClassificationCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static TensorsToClassificationCalculatorReflection()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkdtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdGVuc29yL3RlbnNvcnNfdG9fY2xh" + "c3NpZmljYXRpb25fY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBlGiRtZWRp" + "YXBpcGUvZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8aHm1lZGlhcGlwZS91" + "dGlsL2xhYmVsX21hcC5wcm90byLHBQooVGVuc29yc1RvQ2xhc3NpZmljYXRp" + "b25DYWxjdWxhdG9yT3B0aW9ucxIbChNtaW5fc2NvcmVfdGhyZXNob2xkGAEg" + "ASgCEg0KBXRvcF9rGAIgASgFEiAKGHNvcnRfYnlfZGVzY2VuZGluZ19zY29y" + "ZRgJIAEoCBIWCg5sYWJlbF9tYXBfcGF0aBgDIAEoCRJPCglsYWJlbF9tYXAY" + "BSABKAsyPC5tZWRpYXBpcGUuVGVuc29yc1RvQ2xhc3NpZmljYXRpb25DYWxj" + "dWxhdG9yT3B0aW9ucy5MYWJlbE1hcBJYCgtsYWJlbF9pdGVtcxgGIAMoCzJD" + "Lm1lZGlhcGlwZS5UZW5zb3JzVG9DbGFzc2lmaWNhdGlvbkNhbGN1bGF0b3JP" + "cHRpb25zLkxhYmVsSXRlbXNFbnRyeRIdChViaW5hcnlfY2xhc3NpZmljYXRp" + "b24YBCABKAgSGgoOaWdub3JlX2NsYXNzZXMYByADKAVCAhABEhkKDWFsbG93" + "X2NsYXNzZXMYCCADKAVCAhABGoMBCghMYWJlbE1hcBJTCgdlbnRyaWVzGAEg" + "AygLMkIubWVkaWFwaXBlLlRlbnNvcnNUb0NsYXNzaWZpY2F0aW9uQ2FsY3Vs" + "YXRvck9wdGlvbnMuTGFiZWxNYXAuRW50cnkaIgoFRW50cnkSCgoCaWQYASAB" + "KAUSDQoFbGFiZWwYAiABKAkaSgoPTGFiZWxJdGVtc0VudHJ5EgsKA2tleRgB" + "IAEoAxImCgV2YWx1ZRgCIAEoCzIXLm1lZGlhcGlwZS5MYWJlbE1hcEl0ZW06" + "AjgBMmIKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxiujYyg" + "ASABKAsyMy5tZWRpYXBpcGUuVGVuc29yc1RvQ2xhc3NpZmljYXRpb25DYWxj" + "dWxhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			LabelMapReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(TensorsToClassificationCalculatorOptions), (MessageParser)(object)TensorsToClassificationCalculatorOptions.Parser, new string[9] { "MinScoreThreshold", "TopK", "SortByDescendingScore", "LabelMapPath", "LabelMap", "LabelItems", "BinaryClassification", "IgnoreClasses", "AllowClasses" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)TensorsToClassificationCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
			{
				new GeneratedClrTypeInfo(typeof(TensorsToClassificationCalculatorOptions.Types.LabelMap), (MessageParser)(object)TensorsToClassificationCalculatorOptions.Types.LabelMap.Parser, new string[1] { "Entries" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
				{
					new GeneratedClrTypeInfo(typeof(TensorsToClassificationCalculatorOptions.Types.LabelMap.Types.Entry), (MessageParser)(object)TensorsToClassificationCalculatorOptions.Types.LabelMap.Types.Entry.Parser, new string[2] { "Id", "Label" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
				}),
				default(GeneratedClrTypeInfo)
			})
		}));
	}
}
