using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace TrackerPro.Unity;

public static class GlobalConfigManager
{
	private const string _TAG = "GlobalConfigManager";

	private const string _GlogLogtostderrKey = "GLOG_logtostderr";

	private const string _GlogStderrthresholdKey = "GLOG_stderrthreshold";

	private const string _GlogMinloglevelKey = "GLOG_minloglevel";

	private const string _GlogVKey = "GLOG_v";

	private const string _GlogLogDirKey = "GLOG_log_dir";

	private static Dictionary<string, string> _Config;

	private static string CacheDirPath => Path.Combine(Application.persistentDataPath, "Cache");

	private static string ConfigFilePath => Path.Combine(CacheDirPath, "globalConfig.env");

	public static bool GlogLogtostderr
	{
		get
		{
			return Config["GLOG_logtostderr"] == "1";
		}
		set
		{
			Config["GLOG_logtostderr"] = (value ? "1" : "0");
		}
	}

	public static int GlogStderrthreshold
	{
		get
		{
			return int.Parse(Config["GLOG_stderrthreshold"]);
		}
		set
		{
			Config["GLOG_stderrthreshold"] = value.ToString();
		}
	}

	public static int GlogMinloglevel
	{
		get
		{
			return int.Parse(Config["GLOG_minloglevel"]);
		}
		set
		{
			Config["GLOG_minloglevel"] = value.ToString();
		}
	}

	public static int GlogV
	{
		get
		{
			return int.Parse(Config["GLOG_v"]);
		}
		set
		{
			Config["GLOG_v"] = value.ToString();
		}
	}

	public static string GlogLogDir
	{
		get
		{
			return Config["GLOG_log_dir"];
		}
		set
		{
			Config["GLOG_log_dir"] = value;
		}
	}

	private static Dictionary<string, string> Config
	{
		get
		{
			if (_Config == null)
			{
				_Config = new Dictionary<string, string>
				{
					{ "GLOG_logtostderr", "1" },
					{ "GLOG_stderrthreshold", "2" },
					{ "GLOG_minloglevel", "0" },
					{ "GLOG_log_dir", "" },
					{ "GLOG_v", "0" }
				};
				if (File.Exists(ConfigFilePath))
				{
					foreach (string item in File.ReadLines(ConfigFilePath))
					{
						try
						{
							(string, string) tuple = ParseLine(item);
							_Config[tuple.Item1] = tuple.Item2;
						}
						catch (Exception)
						{
						}
					}
				}
			}
			return _Config;
		}
	}

	public static void Commit()
	{
		string[] contents = new string[5]
		{
			"GLOG_logtostderr=" + (GlogLogtostderr ? "1" : "0"),
			string.Format("{0}={1}", "GLOG_stderrthreshold", GlogStderrthreshold),
			string.Format("{0}={1}", "GLOG_minloglevel", GlogMinloglevel),
			"GLOG_log_dir=" + GlogLogDir,
			string.Format("{0}={1}", "GLOG_v", GlogV)
		};
		if (!Directory.Exists(CacheDirPath))
		{
			Directory.CreateDirectory(CacheDirPath);
		}
		File.WriteAllLines(ConfigFilePath, contents, Encoding.UTF8);
	}

	public static void SetFlags()
	{
		Glog.Logtostderr = GlogLogtostderr;
		Glog.Stderrthreshold = GlogStderrthreshold;
		Glog.Minloglevel = GlogMinloglevel;
		Glog.V = GlogV;
		Glog.LogDir = ((GlogLogDir == "") ? null : Path.Combine(Application.persistentDataPath, GlogLogDir));
	}

	private static (string, string) ParseLine(string line)
	{
		int num = line.IndexOf('=');
		if (num < 0)
		{
			throw new FormatException("Each line in global config file must include '=', but not found");
		}
		string item = line.Substring(0, num);
		string item2 = line.Substring(num + 1);
		return (item, item2);
	}
}
