using Google.Protobuf;

namespace TrackerPro;

public static class CalculatorGraphConfigExtension
{
	public static CalculatorGraphConfig ParseFromTextFormat(this MessageParser<CalculatorGraphConfig> _, string configText)
	{
		if (UnsafeNativeMethods.mp_api__ConvertFromCalculatorGraphConfigTextFormat(configText, out var serializedProto))
		{
			CalculatorGraphConfig result = serializedProto.Deserialize<CalculatorGraphConfig>(CalculatorGraphConfig.Parser);
			serializedProto.Dispose();
			return result;
		}
		throw new MediaPipeException("Failed to parse config text. See error logs for more details");
	}
}
