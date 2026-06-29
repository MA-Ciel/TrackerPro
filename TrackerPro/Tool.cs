using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TrackerPro;

public static class Tool
{
	private const string _NameRegex = "[a-z_][a-z0-9_]*";

	private const string _NumberRegex = "(0|[1-9][0-9]*)";

	private const string _TagRegex = "[A-Z_][A-Z0-9_]*";

	private static readonly string _TagAndNameRegex = "([A-Z_][A-Z0-9_]*:)?[a-z_][a-z0-9_]*";

	private static readonly string _TagIndexNameRegex = "([A-Z_][A-Z0-9_]*:((0|[1-9][0-9]*):)?)?[a-z_][a-z0-9_]*";

	private static readonly string _TagIndexRegex = "([A-Z_][A-Z0-9_]*)?(:(0|[1-9][0-9]*))?";

	public static string GetUnusedNodeName(CalculatorGraphConfig config, string nodeNameBase)
	{
		HashSet<string> hashSet = new HashSet<string>(from node in (IEnumerable<CalculatorGraphConfig.Types.Node>)config.Node
			select node.Name into name
			where name.Length > 0
			select name);
		string text = nodeNameBase;
		int num = 1;
		while (hashSet.Contains(text))
		{
			text = $"{nodeNameBase}_{++num:D2}";
		}
		return text;
	}

	public static string GetUnusedSidePacketName(CalculatorGraphConfig config, string inputSidePacketNameBase)
	{
		HashSet<string> hashSet = new HashSet<string>(((IEnumerable<CalculatorGraphConfig.Types.Node>)config.Node).SelectMany((CalculatorGraphConfig.Types.Node node) => (IEnumerable<string>)node.InputSidePacket).Select(delegate(string sidePacket)
		{
			ParseTagIndexName(sidePacket, out string _, out int _, out string name);
			return name;
		}));
		string text = inputSidePacketNameBase;
		int num = 1;
		while (hashSet.Contains(text))
		{
			text = $"{inputSidePacketNameBase}_{++num:D2}";
		}
		return text;
	}

	public static string GetUnusedStreamName(CalculatorGraphConfig config, string streamNameBase)
	{
		IEnumerable<string> source = ((IEnumerable<CalculatorGraphConfig.Types.Node>)config.Node).SelectMany((CalculatorGraphConfig.Types.Node node) => (IEnumerable<string>)node.OutputStream).Select(delegate(string outputStream)
		{
			ParseTagIndexName(outputStream, out string _, out int _, out string name);
			return name;
		});
		string text = streamNameBase;
		int num = 1;
		while (config.InputStream.Contains(text))
		{
			text = $"{streamNameBase}_{++num:D2}";
		}
		while (source.Contains(text))
		{
			text = $"{streamNameBase}_{++num:D2}";
		}
		return text;
	}

	public static string CanonicalNodeName(CalculatorGraphConfig graphConfig, int nodeId)
	{
		CalculatorGraphConfig.Types.Node node2 = graphConfig.Node[nodeId];
		string nodeName = ((node2.Name.Length == 0) ? node2.Calculator : node2.Name);
		IEnumerable<(string, int)> source = from pair in ((IEnumerable<CalculatorGraphConfig.Types.Node>)graphConfig.Node).Select((CalculatorGraphConfig.Types.Node node, int i) => ((node.Name.Length == 0) ? node.Calculator : node.Name, i: i))
			where pair.Item1 == nodeName
			select pair;
		if (source.Count() <= 1)
		{
			return nodeName;
		}
		int num = source.Count<(string, int)>(((string, int i) pair) => pair.i <= nodeId);
		return $"{nodeName}_{num}";
	}

	public static string ParseNameFromStream(string stream)
	{
		ParseTagIndexName(stream, out string _, out int _, out string name);
		return name;
	}

	public static (string, int) ParseTagIndex(string tagIndex)
	{
		ParseTagIndex(tagIndex, out string tag, out int index);
		return (tag, index);
	}

	public static (string, int) ParseTagIndexFromStream(string stream)
	{
		ParseTagIndexName(stream, out string tag, out int index, out string _);
		return (tag, index);
	}

	public static string CatTag(string tag, int index)
	{
		string text = ((index <= 0 || tag.Length == 0) ? "" : $":{index}");
		return tag + text;
	}

	public static string CatStream((string, int) tagIndex, string name)
	{
		string text = CatTag(tagIndex.Item1, tagIndex.Item2);
		if (text.Length != 0)
		{
			return text + ":" + name;
		}
		return name;
	}

	public static void ValidateName(string name)
	{
		if (name.Length > 0 && new Regex("^[a-z_][a-z0-9_]*$").IsMatch(name))
		{
			return;
		}
		throw new ArgumentException("Name \"" + name + "\" does not match \"[a-z_][a-z0-9_]*\".");
	}

	public static void ValidateNumber(string number)
	{
		if (number.Length > 0 && new Regex("^(0|[1-9][0-9]*)$").IsMatch(number))
		{
			return;
		}
		throw new ArgumentException("Number \"" + number + "\" does not match \"(0|[1-9][0-9]*)\".");
	}

	public static void ValidateTag(string tag)
	{
		if (tag.Length > 0 && new Regex("^[A-Z_][A-Z0-9_]*$").IsMatch(tag))
		{
			return;
		}
		throw new ArgumentException("Tag \"" + tag + "\" does not match \"[A-Z_][A-Z0-9_]*\".");
	}

	public static void ParseTagAndName(string tagAndName, out string tag, out string name)
	{
		int num = -1;
		string[] array = tagAndName.Split(':');
		try
		{
			if (array.Length == 1)
			{
				ValidateName(array[0]);
				num = 0;
			}
			else if (array.Length == 2)
			{
				ValidateTag(array[0]);
				ValidateName(array[1]);
				num = 1;
			}
			if (num == -1)
			{
				throw new ArgumentException();
			}
		}
		catch (ArgumentException)
		{
			throw new ArgumentException("\"tag and name\" is invalid, \"" + tagAndName + "\" does not match \"" + _TagAndNameRegex + "\" (examples: \"TAG:name\", \"longer_name\").");
		}
		tag = ((num == 1) ? array[0] : "");
		name = array[num];
	}

	public static void ParseTagIndexName(string tagIndexName, out string tag, out int index, out string name)
	{
		int num = -1;
		int num2 = 0;
		string[] array = tagIndexName.Split(':');
		try
		{
			if (array.Length == 1)
			{
				ValidateName(array[0]);
				num2 = -1;
				num = 0;
			}
			else if (array.Length == 2)
			{
				ValidateTag(array[0]);
				ValidateName(array[1]);
				num = 1;
			}
			else if (array.Length == 3)
			{
				ValidateTag(array[0]);
				ValidateNumber(array[1]);
				if (!int.TryParse(array[1], out var result) || result > 10000)
				{
					throw new ArgumentException();
				}
				num2 = result;
				ValidateName(array[2]);
				num = 2;
			}
			if (num == -1)
			{
				throw new ArgumentException();
			}
		}
		catch (ArgumentException)
		{
			throw new ArgumentException("TAG:index:name is invalid, \"" + tagIndexName + "\" does not match \"" + _TagIndexNameRegex + "\" (examples: \"TAG:name\", \"VIDEO:2:name_b\", \"longer_name\").");
		}
		tag = ((num != 0) ? array[0] : "");
		index = num2;
		name = array[num];
	}

	public static void ParseTagIndex(string tagIndex, out string tag, out int index)
	{
		int num = -1;
		string[] array = tagIndex.Split(':');
		try
		{
			if (array.Length == 1)
			{
				if (array[0].Length != 0)
				{
					ValidateTag(array[0]);
				}
				num = 0;
			}
			else if (array.Length == 2)
			{
				if (array[0].Length != 0)
				{
					ValidateTag(array[0]);
				}
				ValidateNumber(array[1]);
				if (!int.TryParse(array[1], out var result) || result > 10000)
				{
					throw new ArgumentException();
				}
				num = result;
			}
			if (num == -1)
			{
				throw new ArgumentException();
			}
		}
		catch (ArgumentException)
		{
			throw new ArgumentException("TAG:index is invalid, \"" + tagIndex + "\" does not match \"" + _TagIndexRegex + "\" (examples: \"TAG\", \"VIDEO:2\").");
		}
		tag = array[0];
		index = num;
	}
}
