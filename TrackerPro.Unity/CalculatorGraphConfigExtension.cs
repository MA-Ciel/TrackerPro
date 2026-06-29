namespace TrackerPro.Unity;

public static class CalculatorGraphConfigExtension
{
	public static string AddPacketPresenceCalculator(this CalculatorGraphConfig config, string outputStreamName)
	{
		string unusedStreamName = Tool.GetUnusedStreamName(config, outputStreamName + "_presence");
		CalculatorGraphConfig.Types.Node node = new CalculatorGraphConfig.Types.Node
		{
			Calculator = "PacketPresenceCalculator"
		};
		node.InputStream.Add("PACKET:" + outputStreamName);
		node.OutputStream.Add("PRESENCE:" + unusedStreamName);
		config.Node.Add(node);
		return unusedStreamName;
	}
}
