namespace TrackerPro;

public static class MpReturnCodeExtension
{
	public static void Assert(this MpReturnCode code)
	{
		switch (code)
		{
		case MpReturnCode.Success:
			break;
		case MpReturnCode.Aborted:
			throw new MediaPipeException("MediaPipe Aborted, refer glog files for more details");
		case MpReturnCode.StandardError:
			throw new MediaPipePluginException("Exception is thrown in Unmanaged Code");
		case MpReturnCode.UnknownError:
			throw new MediaPipePluginException("Unknown exception is thrown in Unmanaged Code");
		case MpReturnCode.Unset:
			throw new MediaPipePluginException("Failed to call a native function, but the reason is unknown");
		default:
			throw new MediaPipePluginException("Failed to call a native function, but the reason is undefined");
		}
	}
}
