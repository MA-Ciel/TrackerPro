using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class MfccMelCalculatorsReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MfccMelCalculatorsReflection()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjZtZWRpYXBpcGUvY2FsY3VsYXRvcnMvYXVkaW8vbWZjY19tZWxfY2FsY3Vs" + "YXRvcnMucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1ld29yay9j" + "YWxjdWxhdG9yLnByb3RvItUBChxNZWxTcGVjdHJ1bUNhbGN1bGF0b3JPcHRp" + "b25zEhkKDWNoYW5uZWxfY291bnQYASABKAU6AjIwEiAKE21pbl9mcmVxdWVu" + "Y3lfaGVydHoYAiABKAI6AzEyNRIhChNtYXhfZnJlcXVlbmN5X2hlcnR6GAMg" + "ASgCOgQzODAwMlUKA2V4dBIcLm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9u" + "cxi0oLwlIAEoCzInLm1lZGlhcGlwZS5NZWxTcGVjdHJ1bUNhbGN1bGF0b3JP" + "cHRpb25zIsUBChVNZmNjQ2FsY3VsYXRvck9wdGlvbnMSRAoTbWVsX3NwZWN0" + "cnVtX3BhcmFtcxgBIAEoCzInLm1lZGlhcGlwZS5NZWxTcGVjdHJ1bUNhbGN1" + "bGF0b3JPcHRpb25zEhYKCm1mY2NfY291bnQYAiABKA06AjEzMk4KA2V4dBIc" + "Lm1lZGlhcGlwZS5DYWxjdWxhdG9yT3B0aW9ucxiJnrQlIAEoCzIgLm1lZGlh" + "cGlwZS5NZmNjQ2FsY3VsYXRvck9wdGlvbnM="), (FileDescriptor[])(object)new FileDescriptor[1] { CalculatorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(MelSpectrumCalculatorOptions), (MessageParser)(object)MelSpectrumCalculatorOptions.Parser, new string[3] { "ChannelCount", "MinFrequencyHertz", "MaxFrequencyHertz" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)MelSpectrumCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(MfccCalculatorOptions), (MessageParser)(object)MfccCalculatorOptions.Parser, new string[2] { "MelSpectrumParams", "MfccCount" }, (string[])null, (Type[])null, (Extension[])(object)new Extension[1] { (Extension)MfccCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null)
		}));
	}
}
