using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public static class RenderDataReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static RenderDataReflection()
	{
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected O, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected O, but got Unknown
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Expected O, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Expected O, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected O, but got Unknown
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected O, but got Unknown
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Expected O, but got Unknown
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Expected O, but got Unknown
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected O, but got Unknown
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Expected O, but got Unknown
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Expected O, but got Unknown
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Expected O, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiBtZWRpYXBpcGUvdXRpbC9yZW5kZXJfZGF0YS5wcm90bxIJbWVkaWFwaXBl" + "GhptZWRpYXBpcGUvdXRpbC9jb2xvci5wcm90byKNAQoKUmVuZGVyRGF0YRI3" + "ChJyZW5kZXJfYW5ub3RhdGlvbnMYASADKAsyGy5tZWRpYXBpcGUuUmVuZGVy" + "QW5ub3RhdGlvbhITCgtzY2VuZV9jbGFzcxgCIAEoCRIxCg5zY2VuZV92aWV3" + "cG9ydBgDIAEoCzIZLm1lZGlhcGlwZS5SZW5kZXJWaWV3cG9ydCLyEgoQUmVu" + "ZGVyQW5ub3RhdGlvbhI6CglyZWN0YW5nbGUYASABKAsyJS5tZWRpYXBpcGUu" + "UmVuZGVyQW5ub3RhdGlvbi5SZWN0YW5nbGVIABJHChBmaWxsZWRfcmVjdGFu" + "Z2xlGAIgASgLMisubWVkaWFwaXBlLlJlbmRlckFubm90YXRpb24uRmlsbGVk" + "UmVjdGFuZ2xlSAASMAoEb3ZhbBgDIAEoCzIgLm1lZGlhcGlwZS5SZW5kZXJB" + "bm5vdGF0aW9uLk92YWxIABI9CgtmaWxsZWRfb3ZhbBgEIAEoCzImLm1lZGlh" + "cGlwZS5SZW5kZXJBbm5vdGF0aW9uLkZpbGxlZE92YWxIABIyCgVwb2ludBgF" + "IAEoCzIhLm1lZGlhcGlwZS5SZW5kZXJBbm5vdGF0aW9uLlBvaW50SAASMAoE" + "bGluZRgGIAEoCzIgLm1lZGlhcGlwZS5SZW5kZXJBbm5vdGF0aW9uLkxpbmVI" + "ABIyCgVhcnJvdxgHIAEoCzIhLm1lZGlhcGlwZS5SZW5kZXJBbm5vdGF0aW9u" + "LkFycm93SAASMAoEdGV4dBgIIAEoCzIgLm1lZGlhcGlwZS5SZW5kZXJBbm5v" + "dGF0aW9uLlRleHRIABJJChFyb3VuZGVkX3JlY3RhbmdsZRgJIAEoCzIsLm1l" + "ZGlhcGlwZS5SZW5kZXJBbm5vdGF0aW9uLlJvdW5kZWRSZWN0YW5nbGVIABJW" + "ChhmaWxsZWRfcm91bmRlZF9yZWN0YW5nbGUYCiABKAsyMi5tZWRpYXBpcGUu" + "UmVuZGVyQW5ub3RhdGlvbi5GaWxsZWRSb3VuZGVkUmVjdGFuZ2xlSAASQQoN" + "Z3JhZGllbnRfbGluZRgOIAEoCzIoLm1lZGlhcGlwZS5SZW5kZXJBbm5vdGF0" + "aW9uLkdyYWRpZW50TGluZUgAEjgKCHNjcmliYmxlGA8gASgLMiQubWVkaWFw" + "aXBlLlJlbmRlckFubm90YXRpb24uU2NyaWJibGVIABIUCgl0aGlja25lc3MY" + "CyABKAE6ATESHwoFY29sb3IYDCABKAsyEC5tZWRpYXBpcGUuQ29sb3ISEQoJ" + "c2NlbmVfdGFnGA0gASgJGo4BCglSZWN0YW5nbGUSDAoEbGVmdBgBIAEoARIL" + "CgN0b3AYAiABKAESDQoFcmlnaHQYAyABKAESDgoGYm90dG9tGAQgASgBEhkK" + "Cm5vcm1hbGl6ZWQYBSABKAg6BWZhbHNlEhAKCHJvdGF0aW9uGAYgASgBEhoK" + "EnRvcF9sZWZ0X3RoaWNrbmVzcxgHIAEoARpxCg9GaWxsZWRSZWN0YW5nbGUS" + "OAoJcmVjdGFuZ2xlGAEgASgLMiUubWVkaWFwaXBlLlJlbmRlckFubm90YXRp" + "b24uUmVjdGFuZ2xlEiQKCmZpbGxfY29sb3IYAiABKAsyEC5tZWRpYXBpcGUu" + "Q29sb3IafAoQUm91bmRlZFJlY3RhbmdsZRI4CglyZWN0YW5nbGUYASABKAsy" + "JS5tZWRpYXBpcGUuUmVuZGVyQW5ub3RhdGlvbi5SZWN0YW5nbGUSGAoNY29y" + "bmVyX3JhZGl1cxgCIAEoBToBMBIUCglsaW5lX3R5cGUYAyABKAU6ATQahwEK" + "FkZpbGxlZFJvdW5kZWRSZWN0YW5nbGUSRwoRcm91bmRlZF9yZWN0YW5nbGUY" + "ASABKAsyLC5tZWRpYXBpcGUuUmVuZGVyQW5ub3RhdGlvbi5Sb3VuZGVkUmVj" + "dGFuZ2xlEiQKCmZpbGxfY29sb3IYAiABKAsyEC5tZWRpYXBpcGUuQ29sb3Ia" + "QAoET3ZhbBI4CglyZWN0YW5nbGUYASABKAsyJS5tZWRpYXBpcGUuUmVuZGVy" + "QW5ub3RhdGlvbi5SZWN0YW5nbGUaYgoKRmlsbGVkT3ZhbBIuCgRvdmFsGAEg" + "ASgLMiAubWVkaWFwaXBlLlJlbmRlckFubm90YXRpb24uT3ZhbBIkCgpmaWxs" + "X2NvbG9yGAIgASgLMhAubWVkaWFwaXBlLkNvbG9yGjgKBVBvaW50EgkKAXgY" + "ASABKAESCQoBeRgCIAEoARIZCgpub3JtYWxpemVkGAMgASgIOgVmYWxzZRrW" + "AQoETGluZRIPCgd4X3N0YXJ0GAEgASgBEg8KB3lfc3RhcnQYAiABKAESDQoF" + "eF9lbmQYAyABKAESDQoFeV9lbmQYBCABKAESGQoKbm9ybWFsaXplZBgFIAEo" + "CDoFZmFsc2USQwoJbGluZV90eXBlGAYgASgOMikubWVkaWFwaXBlLlJlbmRl" + "ckFubm90YXRpb24uTGluZS5MaW5lVHlwZToFU09MSUQiLgoITGluZVR5cGUS" + "CwoHVU5LTk9XThAAEgkKBVNPTElEEAESCgoGREFTSEVEEAIarQEKDEdyYWRp" + "ZW50TGluZRIPCgd4X3N0YXJ0GAEgASgBEg8KB3lfc3RhcnQYAiABKAESDQoF" + "eF9lbmQYAyABKAESDQoFeV9lbmQYBCABKAESGQoKbm9ybWFsaXplZBgFIAEo" + "CDoFZmFsc2USIAoGY29sb3IxGAYgASgLMhAubWVkaWFwaXBlLkNvbG9yEiAK" + "BmNvbG9yMhgHIAEoCzIQLm1lZGlhcGlwZS5Db2xvcho8CghTY3JpYmJsZRIw" + "CgVwb2ludBgBIAMoCzIhLm1lZGlhcGlwZS5SZW5kZXJBbm5vdGF0aW9uLlBv" + "aW50GmIKBUFycm93Eg8KB3hfc3RhcnQYASABKAESDwoHeV9zdGFydBgCIAEo" + "ARINCgV4X2VuZBgDIAEoARINCgV5X2VuZBgEIAEoARIZCgpub3JtYWxpemVk" + "GAUgASgIOgVmYWxzZRqSAgoEVGV4dBIUCgxkaXNwbGF5X3RleHQYASABKAkS" + "DAoEbGVmdBgCIAEoARIQCghiYXNlbGluZRgDIAEoARIWCgtmb250X2hlaWdo" + "dBgEIAEoAToBOBIZCgpub3JtYWxpemVkGAUgASgIOgVmYWxzZRIUCglmb250" + "X2ZhY2UYBiABKAU6ATASIgoTY2VudGVyX2hvcml6b250YWxseRgHIAEoCDoF" + "ZmFsc2USIAoRY2VudGVyX3ZlcnRpY2FsbHkYCCABKAg6BWZhbHNlEhwKEW91" + "dGxpbmVfdGhpY2tuZXNzGAsgASgBOgEwEicKDW91dGxpbmVfY29sb3IYDCAB" + "KAsyEC5tZWRpYXBpcGUuQ29sb3JCBgoEZGF0YSJbCg5SZW5kZXJWaWV3cG9y" + "dBIKCgJpZBgBIAEoCRIQCgh3aWR0aF9weBgCIAEoBRIRCgloZWlnaHRfcHgY" + "AyABKAUSGAoQY29tcG9zZV9vbl92aWRlbxgEIAEoCEIyCh9jb20uZ29vZ2xl" + "Lm1lZGlhcGlwZS51dGlsLnByb3RvQg9SZW5kZXJEYXRhUHJvdG8="), (FileDescriptor[])(object)new FileDescriptor[1] { ColorReflection.Descriptor }, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(RenderData), (MessageParser)(object)RenderData.Parser, new string[3] { "RenderAnnotations", "SceneClass", "SceneViewport" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(RenderAnnotation), (MessageParser)(object)RenderAnnotation.Parser, new string[15]
			{
				"Rectangle", "FilledRectangle", "Oval", "FilledOval", "Point", "Line", "Arrow", "Text", "RoundedRectangle", "FilledRoundedRectangle",
				"GradientLine", "Scribble", "Thickness", "Color", "SceneTag"
			}, new string[1] { "Data" }, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[12]
			{
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Rectangle), (MessageParser)(object)RenderAnnotation.Types.Rectangle.Parser, new string[7] { "Left", "Top", "Right", "Bottom", "Normalized", "Rotation", "TopLeftThickness" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.FilledRectangle), (MessageParser)(object)RenderAnnotation.Types.FilledRectangle.Parser, new string[2] { "Rectangle", "FillColor" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.RoundedRectangle), (MessageParser)(object)RenderAnnotation.Types.RoundedRectangle.Parser, new string[3] { "Rectangle", "CornerRadius", "LineType" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.FilledRoundedRectangle), (MessageParser)(object)RenderAnnotation.Types.FilledRoundedRectangle.Parser, new string[2] { "RoundedRectangle", "FillColor" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Oval), (MessageParser)(object)RenderAnnotation.Types.Oval.Parser, new string[1] { "Rectangle" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.FilledOval), (MessageParser)(object)RenderAnnotation.Types.FilledOval.Parser, new string[2] { "Oval", "FillColor" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Point), (MessageParser)(object)RenderAnnotation.Types.Point.Parser, new string[3] { "X", "Y", "Normalized" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Line), (MessageParser)(object)RenderAnnotation.Types.Line.Parser, new string[6] { "XStart", "YStart", "XEnd", "YEnd", "Normalized", "LineType" }, (string[])null, new Type[1] { typeof(RenderAnnotation.Types.Line.Types.LineType) }, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.GradientLine), (MessageParser)(object)RenderAnnotation.Types.GradientLine.Parser, new string[7] { "XStart", "YStart", "XEnd", "YEnd", "Normalized", "Color1", "Color2" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Scribble), (MessageParser)(object)RenderAnnotation.Types.Scribble.Parser, new string[1] { "Point" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Arrow), (MessageParser)(object)RenderAnnotation.Types.Arrow.Parser, new string[5] { "XStart", "YStart", "XEnd", "YEnd", "Normalized" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
				new GeneratedClrTypeInfo(typeof(RenderAnnotation.Types.Text), (MessageParser)(object)RenderAnnotation.Types.Text.Parser, new string[10] { "DisplayText", "Left", "Baseline", "FontHeight", "Normalized", "FontFace", "CenterHorizontally", "CenterVertically", "OutlineThickness", "OutlineColor" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			}),
			new GeneratedClrTypeInfo(typeof(RenderViewport), (MessageParser)(object)RenderViewport.Parser, new string[4] { "Id", "WidthPx", "HeightPx", "ComposeOnVideo" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
		}));
	}
}
