using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class MotionAnalysisCalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MotionAnalysisCalculatorReflection()
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CjxtZWRpYXBpcGUvY2FsY3VsYXRvcnMvdmlkZW8vbW90aW9uX2FuYWx5c2lz" + "X2NhbGN1bGF0b3IucHJvdG8SCW1lZGlhcGlwZRokbWVkaWFwaXBlL2ZyYW1l" + "d29yay9jYWxjdWxhdG9yLnByb3RvGi1tZWRpYXBpcGUvdXRpbC90cmFja2lu" + "Zy9tb3Rpb25fYW5hbHlzaXMucHJvdG8i5QUKH01vdGlvbkFuYWx5c2lzQ2Fs" + "Y3VsYXRvck9wdGlvbnMSOgoQYW5hbHlzaXNfb3B0aW9ucxgBIAEoCzIgLm1l" + "ZGlhcGlwZS5Nb3Rpb25BbmFseXNpc09wdGlvbnMSbAoSc2VsZWN0aW9uX2Fu" + "YWx5c2lzGAQgASgOMjwubWVkaWFwaXBlLk1vdGlvbkFuYWx5c2lzQ2FsY3Vs" + "YXRvck9wdGlvbnMuU2VsZWN0aW9uQW5hbHlzaXM6EkFOQUxZU0lTX1dJVEhf" + "U0VFRBImChdoeWJyaWRfc2VsZWN0aW9uX2NhbWVyYRgFIAEoCDoFZmFsc2US" + "ZgoNbWV0YV9hbmFseXNpcxgIIAEoDjI3Lm1lZGlhcGlwZS5Nb3Rpb25BbmFs" + "eXNpc0NhbGN1bGF0b3JPcHRpb25zLk1ldGFBbmFseXNpczoWTUVUQV9BTkFM" + "WVNJU19VU0VfTUVUQRIgChVtZXRhX21vZGVsc19wZXJfZnJhbWUYBiABKAU6" + "ATESKQoZbWV0YV9vdXRsaWVyX2RvbWFpbl9yYXRpbxgJIAEoAjoGMC4wMDE1" + "EhoKC2J5cGFzc19tb2RlGAcgASgIOgVmYWxzZSJ+ChFTZWxlY3Rpb25BbmFs" + "eXNpcxIWChJBTkFMWVNJU19SRUNPTVBVVEUQARIdChlOT19BTkFMWVNJU19V" + "U0VfU0VMRUNUSU9OEAISGgoWQU5BTFlTSVNfRlJPTV9GRUFUVVJFUxADEhYK" + "EkFOQUxZU0lTX1dJVEhfU0VFRBAEIkQKDE1ldGFBbmFseXNpcxIaChZNRVRB" + "X0FOQUxZU0lTX1VTRV9NRVRBEAESGAoUTUVUQV9BTkFMWVNJU19IWUJSSUQQ" + "AjJZCgNleHQSHC5tZWRpYXBpcGUuQ2FsY3VsYXRvck9wdGlvbnMYj46KgQEg" + "ASgLMioubWVkaWFwaXBlLk1vdGlvbkFuYWx5c2lzQ2FsY3VsYXRvck9wdGlv" + "bnMigQEKDkhvbW9ncmFwaHlEYXRhEiIKFm1vdGlvbl9ob21vZ3JhcGh5X2Rh" + "dGEYASADKAJCAhABEiAKFGhpc3RvZ3JhbV9jb3VudF9kYXRhGAIgAygNQgIQ" + "ARITCgtmcmFtZV93aWR0aBgDIAEoBRIUCgxmcmFtZV9oZWlnaHQYBCABKAU="), (FileDescriptor[])(object)new FileDescriptor[2]
		{
			CalculatorReflection.Descriptor,
			MotionAnalysisReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(MotionAnalysisCalculatorOptions), (MessageParser)(object)MotionAnalysisCalculatorOptions.Parser, new string[7] { "AnalysisOptions", "SelectionAnalysis", "HybridSelectionCamera", "MetaAnalysis", "MetaModelsPerFrame", "MetaOutlierDomainRatio", "BypassMode" }, (string[])null, new Type[2]
			{
				typeof(MotionAnalysisCalculatorOptions.Types.SelectionAnalysis),
				typeof(MotionAnalysisCalculatorOptions.Types.MetaAnalysis)
			}, (Extension[])(object)new Extension[1] { (Extension)MotionAnalysisCalculatorOptions.Extensions.Ext }, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(HomographyData), (MessageParser)(object)HomographyData.Parser, new string[4] { "MotionHomographyData", "HistogramCountData", "FrameWidth", "FrameHeight" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
