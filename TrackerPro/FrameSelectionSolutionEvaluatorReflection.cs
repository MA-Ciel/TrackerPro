using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class FrameSelectionSolutionEvaluatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static FrameSelectionSolutionEvaluatorReflection()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CkBtZWRpYXBpcGUvdXRpbC90cmFja2luZy9mcmFtZV9zZWxlY3Rpb25fc29s" + "dXRpb25fZXZhbHVhdG9yLnByb3RvEgltZWRpYXBpcGUiNAomRnJhbWVTZWxl" + "Y3Rpb25Tb2x1dGlvbkV2YWx1YXRvck9wdGlvbnMqCgignAEQgICAgAIingEK" + "I0ZyYW1lU2VsZWN0aW9uU29sdXRpb25FdmFsdWF0b3JUeXBlEjMKCmNsYXNz" + "X25hbWUYASABKAk6H0ZyYW1lU2VsZWN0aW9uU29sdXRpb25FdmFsdWF0b3IS" + "QgoHb3B0aW9ucxgCIAEoCzIxLm1lZGlhcGlwZS5GcmFtZVNlbGVjdGlvblNv" + "bHV0aW9uRXZhbHVhdG9yT3B0aW9ucw=="), (FileDescriptor[])(object)new FileDescriptor[0], new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(FrameSelectionSolutionEvaluatorOptions), (MessageParser)(object)FrameSelectionSolutionEvaluatorOptions.Parser, (string[])null, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(FrameSelectionSolutionEvaluatorType), (MessageParser)(object)FrameSelectionSolutionEvaluatorType.Parser, new string[2] { "ClassName", "Options" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
