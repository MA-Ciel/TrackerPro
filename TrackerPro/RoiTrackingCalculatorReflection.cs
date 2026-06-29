using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class RoiTrackingCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RoiTrackingCalculatorReflection()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Ck1tZWRpYXBpcGUvbW9kdWxlcy9ob2xpc3RpY19sYW5kbWFyay9jYWxjdWxh" + "dG9ycy9yb2lfdHJhY2tpbmdfY2FsY3VsYXRvci5wcm90bxIJbWVkaWFwaXBl" + "GiRtZWRpYXBpcGUvZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8ivgQKHFJv" + "aVRyYWNraW5nQ2FsY3VsYXRvck9wdGlvbnMSUQoQaW91X3JlcXVpcmVtZW50" + "cxgBIAEoCzI3Lm1lZGlhcGlwZS5Sb2lUcmFja2luZ0NhbGN1bGF0b3JPcHRp" + "b25zLklvdVJlcXVpcmVtZW50cxJTChFyZWN0X3JlcXVpcmVtZW50cxgCIAEo" + "CzI4Lm1lZGlhcGlwZS5Sb2lUcmFja2luZ0NhbGN1bGF0b3JPcHRpb25zLlJl" + "Y3RSZXF1aXJlbWVudHMSXQoWbGFuZG1hcmtzX3JlcXVpcmVtZW50cxgDIAEo" + "CzI9Lm1lZGlhcGlwZS5Sb2lUcmFja2luZ0NhbGN1bGF0b3JPcHRpb25zLkxh" + "bmRtYXJrc1JlcXVpcmVtZW50cxonCg9Jb3VSZXF1aXJlbWVudHMSFAoHbWlu" + "X2lvdRgBIAEoAjoDMC41Gl4KEFJlY3RSZXF1aXJlbWVudHMSHAoQcm90YXRp" + "b25fZGVncmVlcxgBIAEoAjoCMTASGAoLdHJhbnNsYXRpb24YAiABKAI6AzAu" + "MRISCgVzY2FsZRgDIAEoAjoDMC4xGjYKFUxhbmRtYXJrc1JlcXVpcmVtZW50" + "cxIdChJyZWNyb3BfcmVjdF9tYXJnaW4YASABKAI6ATAyVgoDZXh0EhwubWVk" + "aWFwaXBlLkNhbGN1bGF0b3JPcHRpb25zGIajrZ0BIAEoCzInLm1lZGlhcGlw" + "ZS5Sb2lUcmFja2luZ0NhbGN1bGF0b3JPcHRpb25z"), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
		{
			new GeneratedClrTypeInfo(typeof(RoiTrackingCalculatorOptions), (MessageParser)(object)RoiTrackingCalculatorOptions.Parser, new string[3] { "IouRequirements", "RectRequirements", "LandmarksRequirements" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)RoiTrackingCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[3]
			{
				new GeneratedClrTypeInfo(typeof(RoiTrackingCalculatorOptions.Types.IouRequirements), (MessageParser)(object)RoiTrackingCalculatorOptions.Types.IouRequirements.Parser, new string[1] { "MinIou" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RoiTrackingCalculatorOptions.Types.RectRequirements), (MessageParser)(object)RoiTrackingCalculatorOptions.Types.RectRequirements.Parser, new string[3] { "RotationDegrees", "Translation", "Scale" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RoiTrackingCalculatorOptions.Types.LandmarksRequirements), (MessageParser)(object)RoiTrackingCalculatorOptions.Types.LandmarksRequirements.Parser, new string[1] { "RecropRectMargin" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
