using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ns2;

namespace ns3
{
	internal class Class7
	{
		private enum DwFlags
		{
			File,
			Directory
		}
		/*
		[CompilerGenerated]
		private sealed class Class8
		{
			public byte[] byte_0;

			internal async Task method_0()
			{
				while (true)
				{
					if (!File.Exists(string_1))
					{
						try
						{
							File.AppendAllText("fatal-removal.txt", string.Concat(DateTime.Now, Environment.NewLine));
						}
						catch
						{
						}
						try
						{
							using EventLog eventLog = new EventLog("Application");
							eventLog.Source = string_0;
							eventLog.WriteEntry($"{string_0} detected a dangerous file removal and terminated itself for safety.", EventLogEntryType.Error);
						}
						catch
						{
						}
						Process.GetCurrentProcess().Kill();
					}
					else
					{
						try
						{
							if (!byte_0.SequenceEqual(File.ReadAllBytes(string_1)))
							{
								try
								{
									File.AppendAllText("fatal-rename.txt", string.Concat(DateTime.Now, Environment.NewLine));
								}
								catch
								{
								}
								try
								{
									using EventLog eventLog2 = new EventLog("Application");
									eventLog2.Source = string_0;
									eventLog2.WriteEntry($"{string_0} detected a dangerous file rename and terminated itself for safety.", EventLogEntryType.Error);
								}
								catch
								{
								}
								Process.GetCurrentProcess().Kill();
							}
						}
						catch (Exception)
						{
						}
					}
					await Task.Delay(1000);
				}
			}
		}
		*/
		private static string appNameC7 = "";

		private static string imageFilePathC7 = "";
		/// <summary>
		/// <para>适配多个程序同时运行</para>
		/// 更改文件名和创建链接文件并同步到进程
		/// </summary>
		/// <param name="appName"></param>
		/// <returns>返回操作后得到的状态（表示需要做什么）</returns>
		public StateInfo FitSeveralProcess(string appName)
		{
			for (int i = 0; i < 100; i++)
			{
				if (i != 0)
				{
					Thread.Sleep(100);
				}
				bool createdNew;
				//Mutex同步锁，createdNew代表命名系统互斥体是否已存在
				using (new Mutex(initiallyOwned: true, appName + "-Startup", out createdNew))
				{
					//如果已有系统同步锁则，跳出循环，再尝试
					if (!createdNew)
					{
						continue;
					}
					if (!GetImageFilePath(out string imageFilePath))
					{
						return StateInfo.Error("Could not get image file name");
					}
					//如果进程对应的文件不在了
					if (!File.Exists(imageFilePath))
					{
						//默认应用程序域对应进程可执行文件路径
						string assemblylocation = Assembly.GetEntryAssembly().Location;
						if (!File.Exists(assemblylocation))
						{
							string appNamePath = Path.Combine(Path.GetDirectoryName(imageFilePath), appName + ".exe");
							if (!GetFinalPath(appNamePath, out string string_5))
							{
								return StateInfo.Error("Someone else won the rename race but the sym link could not be resolved");
							}
							SetAppInfo(appName, imageFilePath);
							return StateInfo.Success(string_5);
						}
						//用 默认应用程序域对应进程可执行文件路径 替换镜像文件路径
						imageFilePath = assemblylocation;
					}
					if (!GetFinalPath(imageFilePath, out string pathNameByHandle))
					{
						return StateInfo.Error("Could not get final path for image file name");
					}
					if (!string.Equals(imageFilePath, pathNameByHandle, StringComparison.OrdinalIgnoreCase))
					{
						return StateInfo.Relaunch(imageFilePath);
					}
					StateInfo reState = DelFile(imageFilePath, appName);
					if (reState.Type == StateEnum.Success)
					{
						SetAppInfo(appName, imageFilePath);
					}
					return reState;
				}
			}
			return StateInfo.Error("Failed to rename after several tries");
		}
		/// <summary>
		/// 文件名和配置文件改为随机<br/>
		/// 生成链接文件
		/// </summary>
		/// <param name="imageFilePath"></param>
		/// <param name="appName"></param>
		/// <returns></returns>
		private static StateInfo DelFile(string imageFilePath, string appName)
		{
			string newImageFilePath = ChangeNameRandom(imageFilePath);
			string appNamePath = Path.Combine(Path.GetDirectoryName(imageFilePath), appName + ".exe");
			File.Delete(appNamePath);
			string fileName = Path.GetFileName(newImageFilePath);
			if (!CreateSymbolicLink(appNamePath, fileName, DwFlags.File))
			{
				if (Marshal.GetLastWin32Error() == 1)
				{
					throw new Exception("Could not setup new sym link - the device does not support symbolic links.\r\n" + $"Please make sure the drive you are attempting to use {appName} on is " + $"formatted with the NTFS file system, or copy {appName} to the system drive.");
				}
				Win32Exception ex = new Win32Exception();
				throw new Exception($"Could not setup new sym link - {ex.Message} ({ex.NativeErrorCode:x8}");
			}
			if (string.Equals(imageFilePath, appNamePath, StringComparison.OrdinalIgnoreCase))
			{
				return StateInfo.Relaunch(appNamePath);
			}
			return StateInfo.Success(appNamePath);
		}
		/// <summary>
		/// 更改文件名和config配置文件名（如果有）为随机名
		/// </summary>
		/// <param name="imageFilePath"></param>
		/// <returns>更改后exe文件位置</returns>
		private static string ChangeNameRandom(string imageFilePath)
		{
			string randomNamePath = CreateRandomNamePath(Path.GetDirectoryName(imageFilePath));
			//更改exe文件名
			File.Move(imageFilePath, randomNamePath);
			string imageFileConfigPath = Path.ChangeExtension(imageFilePath, ".exe.config");
			if (File.Exists(imageFileConfigPath))
			{
				try
				{
					string randomNameConfigPath = Path.Combine(Path.GetDirectoryName(randomNamePath), Path.GetFileNameWithoutExtension(randomNamePath) + ".exe.config");
					if (File.Exists(randomNameConfigPath))
					{
						File.Delete(randomNameConfigPath);
					}
					//更改config文件名
					File.Move(imageFileConfigPath, randomNameConfigPath);
					return randomNamePath;
				}
				catch
				{
					return randomNamePath;
				}
			}
			return randomNamePath;
		}
		/// <summary>
		/// 在所给路径生成随机名exe文件路径
		/// </summary>
		/// <param name="imageFileDirectoryName"></param>
		/// <returns>返回随机名exe文件的路径</returns>
		private static string CreateRandomNamePath(string imageFileDirectoryName)
		{
			//用系统用户名加unique生成随机种子
			Random random = new Random(NameEncryptInt(Environment.UserName + "unique"));
			StringBuilder randomName = new StringBuilder(10);
			string randomFilepath;
			while (true)
			{
				randomName.Clear();
				for (int i = 0; i < randomName.Capacity; i++)
				{
					randomName.Append("abcdefghijklmnopqrstuvxyz"[random.Next("abcdefghijklmnopqrstuvxyz".Length)]);
				}
				//如果不存在随机生成的名字对应进程
				if (!Process.GetProcessesByName(randomName.ToString()).Any())
				{
					randomFilepath = Path.Combine(imageFileDirectoryName, string.Concat(randomName, ".exe"));
					//如果随机生成的名字文件不存在，则输出随机名字路径
					if (!File.Exists(randomFilepath))
					{
						break;
					}
					//如果随机生成的名字文件已存在，则再随机生成一个字符串
				}
				//如果随机生成的名字对应进程存在，则再生成一个
			}
			return randomFilepath;
		}
		/// <summary>
		/// 将所给字符串根据一定规则加密后得到数字
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		private static int NameEncryptInt(string name)
		{
			uint num = 2166136261u;
			foreach (char c in name)
			{
				num *= 16777619;
				num ^= (byte)c;
				num *= 16777619;
				num ^= (byte)((int)c >> 8);
			}
			return (int)num;
		}
		/// <summary>
		/// 通过操作系统接口获取当前进程对应的可执行文件的路径(盘符路径)
		/// </summary>
		/// <param name="outProcessDosPath">可执行文件的路径</param>
		/// <returns>是否成功获得</returns>
		internal static bool GetImageFilePath(out string outProcessDosPath)
		{
			outProcessDosPath = null;
			IntPtr currentProcess = GetCurrentProcess();
			StringBuilder imageFileDevicePath = new StringBuilder(260);//设备名称路径
			if (GetProcessImageFileName(currentProcess, imageFileDevicePath, 260) == 0)
			{
				return false;
			}
			char[] logicalDriveArray = new char[4096];
			if (GetLogicalDriveStrings(4095u, logicalDriveArray) == 0)// 用系统中有效驱动器的盘符填充缓冲
			{
				return false;
			}
			int i = 0;
			string dosPath;
			StringBuilder devicePath;
			while (true)
			{
				if (i < logicalDriveArray.Length)
				{
					dosPath = logicalDriveArray[i] + ":";
					devicePath = new StringBuilder(260);
					if (QueryDosDevice(dosPath, devicePath, 260u) != 0 && imageFileDevicePath.ToString().StartsWith(devicePath.ToString()))
					{
						break;
					}
					for (; logicalDriveArray[i] != 0; i++)//获得0后面的下一个盘符
					{
					}
					i++;
					continue;
				}
				return false;
			}
			outProcessDosPath = dosPath + imageFileDevicePath.ToString(devicePath.Length, imageFileDevicePath.Length - devicePath.Length);
			return true;
		}
		/// <summary>
		/// <para>测试所给的文件路径和文件句柄的可用性:</para>
		/// 通过文件路径获取句柄路径<br/>
		/// 通过句柄获取文件路径<br/>
		/// </summary>
		/// <param name="imageFilePath"></param>
		/// <param name="pathNameByHandle"></param>
		/// <returns></returns>
		private bool GetFinalPath(string imageFilePath, out string pathNameByHandle)
		{
			pathNameByHandle = null;
			IntPtr intPtr = CreateFileW(imageFilePath, 2147483648u, 1u, IntPtr.Zero, 3u, 128u, IntPtr.Zero);
			if (intPtr == new IntPtr(-1))
			{
				return false;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder(260);
				while (true)
				{
					uint finalPathNameByHandle = GetFinalPathNameByHandle(intPtr, stringBuilder, (uint)stringBuilder.Capacity, 0u);
					if (finalPathNameByHandle != 0)
					{
						if (finalPathNameByHandle < stringBuilder.Capacity)
						{
							break;
						}
						//如果功能失败，因为lpszFilePath太小，无法保持字符串加上终止的空字符，则返回值是TCHAR中所需的缓冲大小。
						//更改缓冲大小继续获取路径
						stringBuilder.Capacity = (int)finalPathNameByHandle;
						continue;
					}
					return false;
				}
				pathNameByHandle = stringBuilder.ToString();
				if (pathNameByHandle.StartsWith("\\\\?\\"))
				{
					pathNameByHandle = pathNameByHandle.Substring(4);
				}
			}
			finally
			{
				CloseHandle(intPtr);
			}
			return true;
		}
		/// <summary>
		/// 未完成
		/// </summary>
		/// <param name="appName"></param>
		/// <param name="imageFilePath"></param>
		private static void SetAppInfo(string appName, string imageFilePath)
		{
            appNameC7 = appName;
            imageFilePathC7 = imageFilePath;
		}
		/// <summary>
		/// 新建一个线程监控svchost是否存在和内容是否正确
		/// 如果不符合则关闭进程
		/// </summary>
		/// <param name="svchostBytes"></param>
		internal static void SvchostMonitor(byte[] svchostBytes)
		{
			Task.Run(async delegate
			{
				while (true)
				{
					if (!File.Exists(imageFilePathC7))
					{
						try
						{
							File.AppendAllText("fatal-removal.txt", string.Concat(DateTime.Now, Environment.NewLine));
						}
						catch
						{
						}
						try
						{
							using EventLog eventLog = new EventLog("Application");
							eventLog.Source = appNameC7;
							eventLog.WriteEntry($"{appNameC7} detected a dangerous file removal and terminated itself for safety.", EventLogEntryType.Error);
						}
						catch
						{
						}
						Process.GetCurrentProcess().Kill();
					}
					else
					{
						try
						{
							if (!svchostBytes.SequenceEqual(File.ReadAllBytes(imageFilePathC7)))
							{
								try
								{
									File.AppendAllText("fatal-rename.txt", string.Concat(DateTime.Now, Environment.NewLine));
								}
								catch
								{
								}
								try
								{
									//将信息添加到系统日志
									using EventLog eventLog2 = new EventLog("Application");
									eventLog2.Source = appNameC7;
									eventLog2.WriteEntry($"{appNameC7} detected a dangerous file rename and terminated itself for safety.", EventLogEntryType.Error);
								}
								catch
								{
								}
								Process.GetCurrentProcess().Kill();
							}
						}
						catch (Exception)
						{
						}
					}
					await Task.Delay(1000);
				}
			});
		}
		/// <summary>
		/// winapi
		/// 只能在当前进程使用，一般为-1
		/// </summary>
		/// <returns></returns>
		[DllImport("kernel32.dll")]
		private static extern IntPtr GetCurrentProcess();
		/// <summary>
		/// winapi
		/// 检索指定进程的可执行文件完整路径（设备名称路径）
		/// <br/>类似：\Device\HarddiskVolume3
		/// </summary>
		/// <returns></returns>
		[DllImport("psapi.dll")]
		private static extern uint GetProcessImageFileName(IntPtr intptr_0, [Out] StringBuilder stringBuilder_0, [In][MarshalAs(UnmanagedType.U4)] int int_0);
		/// <summary>
		/// winapi
		/// 用系统中有效驱动器的盘符填充缓冲
		/// </summary>
		/// <returns></returns>
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern uint GetLogicalDriveStrings(uint uint_0, [Out] char[] char_0);
		/// <summary>
		/// winapi 
		/// 查询磁盘操作系统设备<br/>
		/// MS-DOS 驱动器号路径转化为全局 MS-DOS 设备命名空间的设备路径
		/// </summary>
		/// <returns></returns>
		[DllImport("kernel32.dll")]
		private static extern uint QueryDosDevice(string string_2, StringBuilder stringBuilder_0, uint uint_0);
		/// <summary>
		/// 创建或打开文件或 I/O 设备。
		/// 最常用的 I/O 设备如下：文件、文件流、目录、物理磁盘、音量、控制台缓冲器、磁带驱动器、通信资源、邮件流和管道。
		/// 该功能返回一个手柄，该手柄可用于访问各种类型的 I/O 的文件或设备
		/// </summary>
		/// <returns></returns>
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr CreateFileW([MarshalAs(UnmanagedType.LPWStr)] string string_2, [MarshalAs(UnmanagedType.U4)] uint uint_0, [MarshalAs(UnmanagedType.U4)] uint uint_1, IntPtr intptr_0, [MarshalAs(UnmanagedType.U4)] uint uint_2, [MarshalAs(UnmanagedType.U4)] uint uint_3, IntPtr intptr_1);
		/// <summary>
		/// winapi
		/// </summary>
		/// <returns></returns>
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool CloseHandle(IntPtr intptr_0);
		/// <summary>
		/// winapi
		/// 从文件句柄获取文件路径
		/// </summary>
		/// <returns></returns>
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern uint GetFinalPathNameByHandle(IntPtr intptr_0, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder stringBuilder_0, uint uint_0, uint uint_1);
		/// <summary>
		/// winapi<br/>
		/// 创建链接
		/// </summary>
		/// <returns></returns>
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool CreateSymbolicLink(string lpSymlinkFileName, string lpTargetFileName, DwFlags dwFlags);
	}
}
