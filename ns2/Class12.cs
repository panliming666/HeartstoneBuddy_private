using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using Buddy.Auth;
using Buddy.Auth.SR;
using Hearthbuddy.Windows;
using log4net;
using ns10;
using ns8;
using Triton.Common;
using Triton.Common.LogUtilities;
using Triton.Game;

namespace ns2
{
	internal class Class12
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class Class13
		{
			public static readonly Class13 Instance9 = new Class13();

			public static Func<Class40, r0> Instance9__3_0;

			public static EventHandler Instance9__6_0;

			public static EventHandler Instance9__6_1;

			public static Func<IPAddress, bool> Instance9__7_0;

			public static Func<Class40, bool> Instance9__10_1;

			public static ThreadStart Instance9__10_0;

			internal r0 method_0(Class40 class40_0)
			{
				return class40_0.method_6();
			}

			internal void method_1(object sender, EventArgs e)
			{
				ilog_0.InfoFormat("TRIPWIRE");
				ilog_0.InfoFormat("Please wait for an \"[OFFICIAL] Tripwire event\" announcement on the forums.");
				ilog_0.InfoFormat("https://www.thebuddyforum.com/hearthbuddy-forum/");
				Logger.OpenLogFile();
				smethod_0();
				ProcessHookManager.smethod_4();
				Environment.Exit(1);
			}

			internal void method_2(object sender, EventArgs e)
			{
				smethod_0();
				ProcessHookManager.smethod_4();
				Environment.Exit(1);
			}

			internal bool method_3(IPAddress ipaddress_0)
			{
				return ipaddress_0.AddressFamily == AddressFamily.InterNetwork;
			}

			internal void method_4()
			{
				Random random = new Random();
				try
				{
					while (true)
					{
						IL_0088:
						if (string.IsNullOrEmpty(Class40.string_0))
						{
							ilog_0.InfoFormat("Waiting for SID...");
							Thread.Sleep(1000);
							continue;
						}
						while (true)
						{
							try
							{
								Thread.Sleep(random.Next(20, 30) * 1000);
								if (!Class45.smethod_2(delegate(Class40 class40_0)
								{
									string arg = smethod_2(class40_0);
									r0 r = class40_0.method_10();
									if (!(r.Body == "Server Exception") && !r.Body.ToLower().Contains("underlying provider") && !r.Body.ToLower().Contains("fehler beim zugrunde"))
									{
										if (!r.Success)
										{
											ilog_0.ErrorFormat("Authentication Server Response: {0}", r.Body);
											ilog_0.ErrorFormat("Connection: {0}", arg);
											ilog_0.ErrorFormat("SID: {0}", class40_0.String_2);
											class40_0.String_2 = null;
											return false;
										}
										if (!string.IsNullOrEmpty(r.Body) && r.Body[0] == 'T')
										{
											ilog_0.ErrorFormat("Thank you for your HSB trial. You may purchase the full version at: https://www.hearthbuddy.com/");
											class40_0.String_2 = null;
											return false;
										}
										return true;
									}
									return true;
								}))
								{
									Class40.smethod_3();
									goto IL_0088;
								}
							}
							catch (Exception ex)
							{
								ilog_0.ErrorFormat("Authentication thread exception: {0}", ex.ToString());
							}
						}
					}
				}
				catch (ThreadAbortException ex2)
				{
					ilog_0.ErrorFormat("Authentication thread abort exception: {0}", ex2.ToString());
				}
				lock (object_0)
				{
					thread_0 = null;
				}
			}

			internal bool method_5(Class40 class40_0)
			{
				string arg = smethod_2(class40_0);
				r0 r = class40_0.method_10();
				if (!(r.Body == "Server Exception") && !r.Body.ToLower().Contains("underlying provider") && !r.Body.ToLower().Contains("fehler beim zugrunde"))
				{
					if (!r.Success)
					{
						ilog_0.ErrorFormat("Authentication Server Response: {0}", r.Body);
						ilog_0.ErrorFormat("Connection: {0}", arg);
						ilog_0.ErrorFormat("SID: {0}", class40_0.String_2);
						class40_0.String_2 = null;
						return false;
					}
					if (!string.IsNullOrEmpty(r.Body) && r.Body[0] == 'T')
					{
						ilog_0.ErrorFormat("Thank you for your HSB trial. You may purchase the full version at: https://www.hearthbuddy.com/");
						class40_0.String_2 = null;
						return false;
					}
					return true;
				}
				return true;
			}
		}

		[CompilerGenerated]
		private sealed class Class14
		{
			public string string_0;

			internal bool method_0(Class40 class40_0)
			{
				try
				{
					class40_0.method_6();
					long num = DateTime.UtcNow.ToBinary();
					d0 d = class40_0.AuthLogin(string_0, 15, num);
					Class12.string_0 = d.Body;
					if (d.Success)
					{
						ilog_0.InfoFormat("Region: {0}", d.Info);
						ilog_0.InfoFormat("T: {0} {1}", num, Class12.string_0);
						return true;
					}
					ilog_0.Debug(Class12.string_0);
					return false;
				}
				catch (Exception ex)
				{
					ilog_0.Debug(ex.ToString());
					Class12.string_0 = ex.ToString();
					class40_0.method_6();
					return false;
				}
			}
		}

		[CompilerGenerated]
		private sealed class Class15
		{
			public string string_0;

			public string string_1;

			internal byte[] method_0(Class40 class40_0)
			{
				d0 d = class40_0.method_7(string_0, Assembly.GetEntryAssembly().GetName().Version.ToString());
				if (d.Success)
				{
					return Class60.smethod_2(d.Data);
				}
				string_1 = d.Body;
				return null;
			}
		}

		private static readonly ILog ilog_0 = Logger.GetLoggerInstanceForType();

		private const byte byte_0 = 15;

		public static string string_0;

		private static bool bool_0 = false;

		private static bool bool_1 = false;

		private static Thread thread_0;

		private static readonly object object_0 = new object();

		internal static void smethod_0()
		{
			try
			{
				Class45.smethod_2((Class40 class40_0) => class40_0.method_6());
			}
			catch
			{
			}
		}
		/// <summary>
		/// 授权登录，并返回是否成功
		/// </summary>
		/// <param name="authRegion"></param>
		/// <param name="loginKey"></param>
		/// <returns></returns>
		internal static bool CanAuthLogin(Region authRegion, string loginKey)
		{
			string_0 = "";
			Class40.SetAuthAddress(authRegion);
			if (!bool_0)
			{
				Class40.Event_1 += delegate
				{
					ilog_0.InfoFormat("TRIPWIRE");
					ilog_0.InfoFormat("Please wait for an \"[OFFICIAL] Tripwire event\" announcement on the forums.");
					ilog_0.InfoFormat("https://www.thebuddyforum.com/hearthbuddy-forum/");
					Logger.OpenLogFile();
					smethod_0();
					ProcessHookManager.smethod_4();
					Environment.Exit(1);
				};
				bool_0 = true;
			}
			if (!bool_1)
			{
				Class40.Event_2 += delegate
				{
					smethod_0();
					ProcessHookManager.smethod_4();
					Environment.Exit(1);
				};
				bool_1 = true;
			}
			//直接模拟授权失败的情况，不发送授权请求
			return false;
			//请求授权，是否成功
			bool? flag = Class45.smethod_2(delegate(Class40 class40_0)
			{
				try
				{
					class40_0.method_6();
					long num = DateTime.UtcNow.ToBinary();
					d0 d = class40_0.AuthLogin(loginKey, 15, num);
					string_0 = d.Body;
					if (d.Success)
					{
						ilog_0.InfoFormat("Region: {0}", d.Info);
						ilog_0.InfoFormat("T: {0} {1}", num, string_0);
						return true;
					}
					ilog_0.Debug(string_0);
					return false;
				}
				catch (Exception ex)
				{
					ilog_0.Debug(ex.ToString());
					string_0 = ex.ToString();
					class40_0.method_6();
					return false;
				}
			});
			if (!flag.HasValue)
			{
				return false;
			}
			return flag.Value;
		}

		private static string smethod_2(Class40 class40_0)
		{
			Uri uri = class40_0.aclient_0.Endpoint.Address.Uri;
			try
			{
				if (uri.HostNameType == UriHostNameType.Dns)
				{
					return $"Connecting to {Class40.Region_0} ({Dns.GetHostAddresses(uri.Host).FirstOrDefault((IPAddress ipaddress_0) => ipaddress_0.AddressFamily == AddressFamily.InterNetwork)})";
				}
				return $"Connecting to {Class40.Region_0} [{uri.Host}]";
			}
			catch (Exception arg)
			{
				return $"Could not retrieve host name for {uri.Host}. Please check the DNS configuration. Error: {arg}";
			}
		}

		public static bool smethod_3()
		{
			lock (object_0)
			{
				if (thread_0 != null)
				{
					return false;
				}
				thread_0 = new Thread((ThreadStart)delegate
				{
					Random random = new Random();
					try
					{
						while (true)
						{
							IL_0088:
							if (!string.IsNullOrEmpty(Class40.string_0))
							{
								while (true)
								{
									try
									{
										Thread.Sleep(random.Next(20, 30) * 1000);
										if (!Class45.smethod_2(delegate(Class40 class40_0)
										{
											string arg = smethod_2(class40_0);
											r0 r = class40_0.method_10();
											if (!(r.Body == "Server Exception") && !r.Body.ToLower().Contains("underlying provider") && !r.Body.ToLower().Contains("fehler beim zugrunde"))
											{
												if (!r.Success)
												{
													ilog_0.ErrorFormat("Authentication Server Response: {0}", r.Body);
													ilog_0.ErrorFormat("Connection: {0}", arg);
													ilog_0.ErrorFormat("SID: {0}", class40_0.String_2);
													class40_0.String_2 = null;
													return false;
												}
												if (!string.IsNullOrEmpty(r.Body) && r.Body[0] == 'T')
												{
													ilog_0.ErrorFormat("Thank you for your HSB trial. You may purchase the full version at: https://www.hearthbuddy.com/");
													class40_0.String_2 = null;
													return false;
												}
												return true;
											}
											return true;
										}))
										{
											Class40.smethod_3();
											goto IL_0088;
										}
									}
									catch (Exception ex)
									{
										ilog_0.ErrorFormat("Authentication thread exception: {0}", ex.ToString());
									}
								}
							}
							ilog_0.InfoFormat("Waiting for SID...");
							Thread.Sleep(1000);
						}
					}
					catch (ThreadAbortException ex2)
					{
						ilog_0.ErrorFormat("Authentication thread abort exception: {0}", ex2.ToString());
					}
					lock (object_0)
					{
						thread_0 = null;
					}
				})
				{
					IsBackground = true
				};
			}
			thread_0.Start();
			return true;
		}

		public static byte[] smethod_4(string string_1, out string string_2)
		{
			string string_3 = null;
			byte[] array = Class45.smethod_2(delegate(Class40 class40_0)
			{
				d0 d = class40_0.method_7(string_1, Assembly.GetEntryAssembly().GetName().Version.ToString());
				if (d.Success)
				{
					return Class60.smethod_2(d.Data);
				}
				string_3 = d.Body;
				return null;
			});
			string_2 = string_3;
			byte[] array2 = array;
			if (array2 != null && array2.Length != 0)
			{
				return array2;
			}
			return null;
		}
		/// <summary>
		/// 炉石兄弟版本号验证
		/// </summary>
		internal static void VersionCheck()
		{
			//string text = new WebClient().DownloadString("http://updates.buddyauth.com/GetVersion?filter=Hearthbuddy");
			string text = Assembly.GetEntryAssembly().GetName().Version.ToString();//版本号取消验证
			if (text == "Unknown Version")
			{
				throw new Exception("There is no version information available from the server.");
			}
			Version version = new Version(text);
			bool? flag = null;
			Version version2 = Assembly.GetEntryAssembly().GetName().Version;
			if (version == version2)
			{
				ilog_0.InfoFormat("{0} [{1}] is up to date!", "Hearthbuddy", version2);
			}
			else if (version2.Minor >= version.Minor && version2.Major >= version.Major)
			{
				if (version < version2)
				{
					flag = true;
				}
				else if (version > version2)
				{
					flag = false;
				}
				if (flag.HasValue)
				{
					bool? flag2 = (CommandLine.Arguments.Exists("autoupdate") ? new bool?(true) : (flag.Value ? new bool?(false) : new UpdateWindow("Hearthbuddy").ShowDialog()));
					if (flag2.HasValue && flag2.Value)
					{
						string exePath = Path.Combine(Path.GetTempPath(), $"buddyupdater{Environment.TickCount}.exe");
						new DownloadingWindow("Hearthbuddy", exePath).ShowDialog();
						MessageBox.Show("Hearthbuddy will now close. Please restart it.", "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
						Environment.Exit(0);
					}
				}
			}
			else
			{
				string text2 = string.Format("{0} [{1}] is now out-of-date. A new installation is required. Please check the forums for more information: https://www.thebuddyforum.com/hearthbuddy-forum/", "Hearthbuddy", version2);
				ilog_0.ErrorFormat(text2);
				MessageBox.Show(text2, "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
				Environment.Exit(0);
			}
		}
	}
}
