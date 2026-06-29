using System;
using Google.Protobuf;

namespace TrackerPro.Tasks.Core;

public class TaskRunner : MpResourceHandle
{
	public delegate void NativePacketsCallback(IntPtr status, IntPtr packetMap);

	public static TaskRunner Create(CalculatorGraphConfig config, NativePacketsCallback packetsCallback = null)
	{
		byte[] array = MessageExtensions.ToByteArray((IMessage)(object)config);
		UnsafeNativeMethods.mp_tasks_core_TaskRunner_Create__PKc_i_PF(array, array.Length, packetsCallback, out var status, out var taskRunner).Assert();
		new Status(status).AssertOk();
		return new TaskRunner(taskRunner);
	}

	private TaskRunner(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_tasks_core_TaskRunner__delete(base.ptr);
	}

	public PacketMap Process(PacketMap inputs)
	{
		UnsafeNativeMethods.mp_tasks_core_TaskRunner__Process__Ppm(base.mpPtr, inputs.mpPtr, out var status, out var packetMap).Assert();
		GC.KeepAlive(this);
		new Status(status).AssertOk();
		return new PacketMap(packetMap, isOwner: true);
	}

	public void Send(PacketMap inputs)
	{
		UnsafeNativeMethods.mp_tasks_core_TaskRunner__Send__Ppm(base.mpPtr, inputs.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		new Status(status).AssertOk();
	}

	public void Close()
	{
		UnsafeNativeMethods.mp_tasks_core_TaskRunner__Close(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		new Status(status).AssertOk();
	}

	public void Restart()
	{
		UnsafeNativeMethods.mp_tasks_core_TaskRunner__Restart(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		new Status(status).AssertOk();
	}

	public CalculatorGraphConfig GetGraphConfig(ExtensionRegistry extensionRegistry = null)
	{
		UnsafeNativeMethods.mp_tasks_core_TaskRunner__GetGraphConfig(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		MessageParser<CalculatorGraphConfig> parser = ((extensionRegistry == null) ? CalculatorGraphConfig.Parser : CalculatorGraphConfig.Parser.WithExtensionRegistry(extensionRegistry));
		CalculatorGraphConfig result = serializedProto.Deserialize<CalculatorGraphConfig>(parser);
		serializedProto.Dispose();
		return result;
	}
}
