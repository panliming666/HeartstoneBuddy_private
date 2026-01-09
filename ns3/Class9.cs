using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using GreyMagic;
using Hearthbuddy.Windows;
using log4net;
using Triton.Common;
using Triton.Common.LogUtilities;

namespace ns3
{
	internal class Class9
	{
		private static readonly ILog ilog_0 = Logger.GetLoggerInstanceForType();

		private static string smethod_0(ExternalProcessMemory externalProcessMemory_0)
		{
			return "(Hearthstone)";
		}

		private static Mutex smethod_1(int int_0, out bool bool_0)
		{
			return new Mutex(initiallyOwned: true, "Local\\" + (Environment.MachineName.GetHashCode() ^ int_0.GetHashCode() ^ TimeZone.CurrentTimeZone.StandardName.GetHashCode() ^ ("Blizz_HS_BuddyTeam".GetHashCode() + 25)), out bool_0);
		}

		internal static void smethod_2(ref Mutex mutex_0, ref Process process_0)
		{
			try
			{
				mutex_0.Dispose();
				mutex_0 = null;
			}
			catch
			{
			}
			try
			{
				process_0.Dispose();
				process_0 = null;
			}
			catch
			{
			}
		}

		internal static bool smethod_3(string string_0, string string_1, string string_2, ref Mutex mutex_0, ref Process process_0)
		{
			string path = Path.Combine(string_0, string_1);
			if (!File.Exists(path))
			{
				ilog_0.ErrorFormat("The file '{0}' was not found in the expected location.", string_1);
				smethod_2(ref mutex_0, ref process_0);
				return false;
			}
			string text;
			try
			{
				using FileStream inputStream = File.OpenRead(path);
				text = BitConverter.ToString(new SHA256Managed().ComputeHash(inputStream)).Replace("-", string.Empty);
			}
			catch (Exception exception)
			{
				ilog_0.Error($"The file '{string_1}' was not able to be hashed.", exception);
				smethod_2(ref mutex_0, ref process_0);
				return false;
			}
			if (!text.Equals(string_2, StringComparison.OrdinalIgnoreCase))
			{
				ilog_0.ErrorFormat("The file '{0}' has an unexpected hash. Please report this ASAP.", string_1);
				smethod_2(ref mutex_0, ref process_0);
				return false;
			}
			return true;
		}

		internal static bool smethod_4(out Mutex mutex_0, out Process process_0)
		{
			if (!smethod_5(out mutex_0, out process_0))
			{
				return false;
			}
			Path.Combine(Path.GetDirectoryName(process_0.MainModule.FileName), "Hearthstone_Data", "Mono");
			return true;
		}

		internal static bool smethod_5(out Mutex mutex_0, out Process process_0)
		{
			mutex_0 = null;
			process_0 = null;
			Arguments arguments = CommandLine.Arguments;
			if (arguments.Exists("pid"))
			{
				try
				{
					int num = int.Parse(arguments.Single("pid"));
					process_0 = Process.GetProcessById(num);
					if (!IsHSProcess(process_0))
					{
						ilog_0.Error("Invalid PID specifier passed to the command line: " + arguments.Single("pid") + ". This process is not a Hearthstone client.");
						return false;
					}
					mutex_0 = smethod_1(num, out var bool_);
					if (!bool_)
					{
						mutex_0 = null;
						process_0 = null;
						ilog_0.Error("Invalid PID specifier passed to the command line: " + arguments.Single("pid") + ". This process has already been attached to.");
						return false;
					}
					return true;
				}
				catch
				{
					ilog_0.Error("Invalid PID specifier passed to the command line: " + arguments.Single("pid"));
					return false;
				}
			}
			if (arguments.Exists("pname"))
			{
				try
				{
					string processName = arguments.Single("pname");
					process_0 = Process.GetProcessesByName(processName).FirstOrDefault();
					if (process_0 != null && IsHSProcess(process_0))
					{
						mutex_0 = smethod_1(process_0.Id, out var bool_2);
						if (!bool_2)
						{
							mutex_0 = null;
							process_0 = null;
							ilog_0.Error("Invalid PNAME specifier passed to the command line: " + arguments.Single("pname") + ". This process has already been attached to.");
							return false;
						}
						return true;
					}
					ilog_0.Error("Invalid PNAME specifier passed to the command line: " + arguments.Single("pname") + ". This process is not a Hearthstone client.");
					return false;
				}
				catch
				{
					ilog_0.Error("Invalid PNAME specifier passed to the command line: " + arguments.Single("pname"));
					return false;
				}
			}
			List<Process> list = smethod_7().ToList();
			if (list.Count == 0)
			{
				return false;
			}
			if (!arguments.Exists("noautoattach") && list.Count == 1)
			{
				mutex_0 = smethod_1(list[0].Id, out var bool_3);
				if (bool_3)
				{
					process_0 = list[0];
					return true;
				}
				mutex_0.Dispose();
			}
			Dictionary<Process, string> dictionary = new Dictionary<Process, string>();
			foreach (Process item in list)
			{
				mutex_0 = smethod_1(item.Id, out var bool_4);
				if (bool_4 && mutex_0 != null)
				{
					using ExternalProcessMemory externalProcessMemory_ = new ExternalProcessMemory(item, startupExecutor: false, dx9: false, startupRasm: false);
					dictionary.Add(item, smethod_0(externalProcessMemory_));
					mutex_0.ReleaseMutex();
					mutex_0.Dispose();
				}
			}
			ProcessSelectorWindow processSelectorWindow = new ProcessSelectorWindow(dictionary)
			{
				Topmost = true
			};
			if (processSelectorWindow.ShowDialog() == true)
			{
				process_0 = processSelectorWindow.Selected;
				mutex_0 = smethod_1(process_0.Id, out var _);
				return true;
			}
			return false;
		}
		/// <summary>
		/// 根据签名和目录判断是否是炉石进程
		/// </summary>
		/// <param name="process_0"></param>
		/// <returns></returns>
		private static bool IsHSProcess(Process process_0)
		{
			try
			{
				if (X509Certificate.CreateFromSignedFile(process_0.MainModule.FileName).Subject.Contains("Blizzard Entertainment, Inc.") && Directory.Exists(Path.Combine(Path.GetDirectoryName(process_0.MainModule.FileName), "Hearthstone_Data")))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		private static IEnumerable<Process> smethod_7()
		{
			Process[] processes = Process.GetProcesses();
			foreach (Process process in processes)
			{
				if (IsHSProcess(process))
				{
					yield return process;
				}
			}
		}
	}
}
