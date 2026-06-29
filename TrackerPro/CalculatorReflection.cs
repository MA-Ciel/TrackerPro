using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace TrackerPro;

public static class CalculatorReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CalculatorReflection()
	{
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Expected O, but got Unknown
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected O, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected O, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Expected O, but got Unknown
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Expected O, but got Unknown
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected O, but got Unknown
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Expected O, but got Unknown
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CiRtZWRpYXBpcGUvZnJhbWV3b3JrL2NhbGN1bGF0b3IucHJvdG8SCW1lZGlh" + "cGlwZRosbWVkaWFwaXBlL2ZyYW1ld29yay9jYWxjdWxhdG9yX29wdGlvbnMu" + "cHJvdG8aGWdvb2dsZS9wcm90b2J1Zi9hbnkucHJvdG8aK21lZGlhcGlwZS9m" + "cmFtZXdvcmsvbWVkaWFwaXBlX29wdGlvbnMucHJvdG8aKG1lZGlhcGlwZS9m" + "cmFtZXdvcmsvcGFja2V0X2ZhY3RvcnkucHJvdG8aKm1lZGlhcGlwZS9mcmFt" + "ZXdvcmsvcGFja2V0X2dlbmVyYXRvci5wcm90bxoobWVkaWFwaXBlL2ZyYW1l" + "d29yay9zdGF0dXNfaGFuZGxlci5wcm90bxoobWVkaWFwaXBlL2ZyYW1ld29y" + "ay9zdHJlYW1faGFuZGxlci5wcm90byJaCg5FeGVjdXRvckNvbmZpZxIMCgRu" + "YW1lGAEgASgJEgwKBHR5cGUYAiABKAkSLAoHb3B0aW9ucxgDIAEoCzIbLm1l" + "ZGlhcGlwZS5NZWRpYVBpcGVPcHRpb25zIpECCg9JbnB1dENvbGxlY3Rpb24S" + "DAoEbmFtZRgBIAEoCRIYChBzaWRlX3BhY2tldF9uYW1lGAIgAygJEhwKE2V4" + "dGVybmFsX2lucHV0X25hbWUY6gcgAygJEjgKCmlucHV0X3R5cGUYAyABKA4y" + "JC5tZWRpYXBpcGUuSW5wdXRDb2xsZWN0aW9uLklucHV0VHlwZRIRCglmaWxl" + "X25hbWUYBCABKAkiawoJSW5wdXRUeXBlEgsKB1VOS05PV04QABIMCghSRUNP" + "UkRJTxABEhQKEEZPUkVJR05fUkVDT1JESU8QAhIUChBGT1JFSUdOX0NTVl9U" + "RVhUEAMSFwoTSU5WQUxJRF9VUFBFUl9CT1VORBAEIkoKEklucHV0Q29sbGVj" + "dGlvblNldBI0ChBpbnB1dF9jb2xsZWN0aW9uGAEgAygLMhoubWVkaWFwaXBl" + "LklucHV0Q29sbGVjdGlvbiI3Cg9JbnB1dFN0cmVhbUluZm8SEQoJdGFnX2lu" + "ZGV4GAEgASgJEhEKCWJhY2tfZWRnZRgCIAEoCCLRBAoOUHJvZmlsZXJDb25m" + "aWcSJAocaGlzdG9ncmFtX2ludGVydmFsX3NpemVfdXNlYxgBIAEoAxIfChdu" + "dW1faGlzdG9ncmFtX2ludGVydmFscxgCIAEoAxInChtlbmFibGVfaW5wdXRf" + "b3V0cHV0X2xhdGVuY3kYAyABKAhCAhgBEhcKD2VuYWJsZV9wcm9maWxlchgE" + "IAEoCBIdChVlbmFibGVfc3RyZWFtX2xhdGVuY3kYBSABKAgSLQoldXNlX3Bh" + "Y2tldF90aW1lc3RhbXBfZm9yX2FkZGVkX3BhY2tldBgGIAEoCBIaChJ0cmFj" + "ZV9sb2dfY2FwYWNpdHkYByABKAMSIgoadHJhY2VfZXZlbnRfdHlwZXNfZGlz" + "YWJsZWQYCCADKAUSFgoOdHJhY2VfbG9nX3BhdGgYCSABKAkSFwoPdHJhY2Vf" + "bG9nX2NvdW50GAogASgFEh8KF3RyYWNlX2xvZ19pbnRlcnZhbF91c2VjGAsg" + "ASgDEh0KFXRyYWNlX2xvZ19tYXJnaW5fdXNlYxgMIAEoAxIlChl0cmFjZV9s" + "b2dfZHVyYXRpb25fZXZlbnRzGA0gASgIQgIYARIgChh0cmFjZV9sb2dfaW50" + "ZXJ2YWxfY291bnQYDiABKAUSGgoSdHJhY2VfbG9nX2Rpc2FibGVkGA8gASgI" + "EhUKDXRyYWNlX2VuYWJsZWQYECABKAgSIAoYdHJhY2VfbG9nX2luc3RhbnRf" + "ZXZlbnRzGBEgASgIEhkKEWNhbGN1bGF0b3JfZmlsdGVyGBIgASgJIvQKChVD" + "YWxjdWxhdG9yR3JhcGhDb25maWcSMwoEbm9kZRgBIAMoCzIlLm1lZGlhcGlw" + "ZS5DYWxjdWxhdG9yR3JhcGhDb25maWcuTm9kZRI2Cg5wYWNrZXRfZmFjdG9y" + "eRgGIAMoCzIeLm1lZGlhcGlwZS5QYWNrZXRGYWN0b3J5Q29uZmlnEj4KEHBh" + "Y2tldF9nZW5lcmF0b3IYByADKAsyIC5tZWRpYXBpcGUuUGFja2V0R2VuZXJh" + "dG9yQ29uZmlnQgIYARITCgtudW1fdGhyZWFkcxgIIAEoBRI2Cg5zdGF0dXNf" + "aGFuZGxlchgJIAMoCzIeLm1lZGlhcGlwZS5TdGF0dXNIYW5kbGVyQ29uZmln" + "EhQKDGlucHV0X3N0cmVhbRgKIAMoCRIVCg1vdXRwdXRfc3RyZWFtGA8gAygJ" + "EhkKEWlucHV0X3NpZGVfcGFja2V0GBAgAygJEhoKEm91dHB1dF9zaWRlX3Bh" + "Y2tldBgRIAMoCRIWCg5tYXhfcXVldWVfc2l6ZRgLIAEoBRIXCg9yZXBvcnRf" + "ZGVhZGxvY2sYFSABKAgSQQoUaW5wdXRfc3RyZWFtX2hhbmRsZXIYDCABKAsy" + "Iy5tZWRpYXBpcGUuSW5wdXRTdHJlYW1IYW5kbGVyQ29uZmlnEkMKFW91dHB1" + "dF9zdHJlYW1faGFuZGxlchgNIAEoCzIkLm1lZGlhcGlwZS5PdXRwdXRTdHJl" + "YW1IYW5kbGVyQ29uZmlnEisKCGV4ZWN1dG9yGA4gAygLMhkubWVkaWFwaXBl" + "LkV4ZWN1dG9yQ29uZmlnEjIKD3Byb2ZpbGVyX2NvbmZpZxgSIAEoCzIZLm1l" + "ZGlhcGlwZS5Qcm9maWxlckNvbmZpZxIPCgdwYWNrYWdlGBMgASgJEgwKBHR5" + "cGUYFCABKAkSLQoHb3B0aW9ucxjpByABKAsyGy5tZWRpYXBpcGUuTWVkaWFQ" + "aXBlT3B0aW9ucxIsCg1ncmFwaF9vcHRpb25zGOoHIAMoCzIULmdvb2dsZS5w" + "cm90b2J1Zi5Bbnka5gQKBE5vZGUSDAoEbmFtZRgBIAEoCRISCgpjYWxjdWxh" + "dG9yGAIgASgJEhQKDGlucHV0X3N0cmVhbRgDIAMoCRIVCg1vdXRwdXRfc3Ry" + "ZWFtGAQgAygJEhkKEWlucHV0X3NpZGVfcGFja2V0GAUgAygJEhoKEm91dHB1" + "dF9zaWRlX3BhY2tldBgGIAMoCRItCgdvcHRpb25zGAcgASgLMhwubWVkaWFw" + "aXBlLkNhbGN1bGF0b3JPcHRpb25zEioKDG5vZGVfb3B0aW9ucxgIIAMoCzIU" + "Lmdvb2dsZS5wcm90b2J1Zi5BbnkSFAoMc291cmNlX2xheWVyGAkgASgFEhgK" + "EGJ1ZmZlcl9zaXplX2hpbnQYCiABKAUSQQoUaW5wdXRfc3RyZWFtX2hhbmRs" + "ZXIYCyABKAsyIy5tZWRpYXBpcGUuSW5wdXRTdHJlYW1IYW5kbGVyQ29uZmln" + "EkMKFW91dHB1dF9zdHJlYW1faGFuZGxlchgMIAEoCzIkLm1lZGlhcGlwZS5P" + "dXRwdXRTdHJlYW1IYW5kbGVyQ29uZmlnEjUKEWlucHV0X3N0cmVhbV9pbmZv" + "GA0gAygLMhoubWVkaWFwaXBlLklucHV0U3RyZWFtSW5mbxIQCghleGVjdXRv" + "chgOIAEoCRI2Cg9wcm9maWxlcl9jb25maWcYDyABKAsyGS5tZWRpYXBpcGUu" + "UHJvZmlsZXJDb25maWdCAhgBEhUKDW1heF9pbl9mbGlnaHQYECABKAUSFAoM" + "b3B0aW9uX3ZhbHVlGBEgAygJEhcKDmV4dGVybmFsX2lucHV0GO0HIAMoCUIt" + "Chpjb20uZ29vZ2xlLm1lZGlhcGlwZS5wcm90b0IPQ2FsY3VsYXRvclByb3Rv" + "UABiBnByb3RvMw=="), (FileDescriptor[])(object)new FileDescriptor[7]
		{
			CalculatorOptionsReflection.Descriptor,
			AnyReflection.Descriptor,
			MediapipeOptionsReflection.Descriptor,
			PacketFactoryReflection.Descriptor,
			PacketGeneratorReflection.Descriptor,
			StatusHandlerReflection.Descriptor,
			StreamHandlerReflection.Descriptor
		}, new GeneratedClrTypeInfo((Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(ExecutorConfig), (MessageParser)(object)ExecutorConfig.Parser, new string[3] { "Name", "Type", "Options" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(InputCollection), (MessageParser)(object)InputCollection.Parser, new string[5] { "Name", "SidePacketName", "ExternalInputName", "InputType", "FileName" }, (string[])null, new Type[1] { typeof(InputCollection.Types.InputType) }, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(InputCollectionSet), (MessageParser)(object)InputCollectionSet.Parser, new string[1] { "InputCollection" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(InputStreamInfo), (MessageParser)(object)InputStreamInfo.Parser, new string[2] { "TagIndex", "BackEdge" }, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(ProfilerConfig), (MessageParser)(object)ProfilerConfig.Parser, new string[18]
			{
				"HistogramIntervalSizeUsec", "NumHistogramIntervals", "EnableInputOutputLatency", "EnableProfiler", "EnableStreamLatency", "UsePacketTimestampForAddedPacket", "TraceLogCapacity", "TraceEventTypesDisabled", "TraceLogPath", "TraceLogCount",
				"TraceLogIntervalUsec", "TraceLogMarginUsec", "TraceLogDurationEvents", "TraceLogIntervalCount", "TraceLogDisabled", "TraceEnabled", "TraceLogInstantEvents", "CalculatorFilter"
			}, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null),
			new GeneratedClrTypeInfo(typeof(CalculatorGraphConfig), (MessageParser)(object)CalculatorGraphConfig.Parser, new string[19]
			{
				"Node", "PacketFactory", "PacketGenerator", "NumThreads", "StatusHandler", "InputStream", "OutputStream", "InputSidePacket", "OutputSidePacket", "MaxQueueSize",
				"ReportDeadlock", "InputStreamHandler", "OutputStreamHandler", "Executor", "ProfilerConfig", "Package", "Type", "Options", "GraphOptions"
			}, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])(object)new GeneratedClrTypeInfo[1]
			{
				new GeneratedClrTypeInfo(typeof(CalculatorGraphConfig.Types.Node), (MessageParser)(object)CalculatorGraphConfig.Types.Node.Parser, new string[18]
				{
					"Name", "Calculator", "InputStream", "OutputStream", "InputSidePacket", "OutputSidePacket", "Options", "NodeOptions", "SourceLayer", "BufferSizeHint",
					"InputStreamHandler", "OutputStreamHandler", "InputStreamInfo", "Executor", "ProfilerConfig", "MaxInFlight", "OptionValue", "ExternalInput"
				}, (string[])null, (Type[])null, (Extension[])null, (GeneratedClrTypeInfo[])null)
			})
		}));
	}
}
