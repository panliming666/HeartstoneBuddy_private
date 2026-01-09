using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using log4net;
using ns2;
using ns3;
using Triton.Common;
using Triton.Common.LogUtilities;
using Triton.Game;

namespace Hearthbuddy
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    /// <summary>
    /// App
    /// </summary>
    public partial class App : System.Windows.Application
    {
        /*
		[Serializable]
		[CompilerGenerated]
		private sealed class Class11
		{
			public static readonly Class11 Instance9;

			public static Func<AssemblyName, bool> Instance9__5_0;

			public static Func<string, string> Instance9__8_0;

			static Class11()
			{
				Instance9 = new Class11();
			}

			internal bool method_0(AssemblyName assemblyName_0)
			{
				return string.Equals(assemblyName_0.Name, "GreyMagic", StringComparison.OrdinalIgnoreCase);
			}

			internal string method_1(string ExePath)
			{
				return "\"" + ExePath + "\"";
			}
		}*/

        private static readonly ILog ilog_0;

        //private bool bool_0;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool Wow64DisableWow64FsRedirection(ref IntPtr intptr_0);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool Wow64RevertWow64FsRedirection(IntPtr intptr_0);
        /// <summary>
        /// 除了进程使用的，删除之前程序生成的exe文件
        /// </summary>
        /// <param name="processFilePath"></param>
        private static void DelOldExe(string processFilePath)
        {
            //获取目录中所有exe文件目录
            string[] exeFilesPath = Directory.GetFiles(Path.GetDirectoryName(processFilePath), "*.exe");
            foreach (string exeFilePath in exeFilesPath)
            {
                //在所有exe中排除进程使用的exe
                if (processFilePath.Equals(exeFilePath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                //尝试删除6次
                for (int j = 0; j < 6; j++)
                {
                    string originalFilename = FileVersionInfo.GetVersionInfo(exeFilePath).OriginalFilename;
                    if (originalFilename != null)
                    {
                        try
                        {
                            //程序只会生成2种文件，一种源于svchost.exe，一种源于hearthbuddy.exe
                            //除开进程正在使用的，其他的（上次生成的）exe全部删除
                            //删除的源文件名svchost.exe的文件
                            if (originalFilename.IndexOf("svchost.exe", 0, StringComparison.InvariantCultureIgnoreCase) == 0)
                            {
                                File.Delete(exeFilePath);
                            }
                            //删除的源文件名hearthbuddy.exe的文件和配置文件
                            else if (originalFilename.IndexOf("hearthbuddy.exe", 0, StringComparison.InvariantCultureIgnoreCase) == 0)
                            {
                                File.Delete(exeFilePath);
                                File.Delete(exeFilePath + ".config");
                            }
                        }
                        catch (FileNotFoundException exception)
                        {
                            ilog_0.Error("Could not delete old file.", exception);
                        }
                        catch (Exception exception2)
                        {
                            ilog_0.Error("Could not delete old file. Now waiting 5s, then trying again. ", exception2);
                            Thread.Sleep(5000);
                            continue;
                        }
                    }
                    else
                    {
                        ilog_0.Warn("The current file does not have an OriginalFilename!");
                    }
                    break;
                }
            }
        }
        /// <summary>
        /// 生成Svchost.exe并命名为之前所给名
        /// 并监控文件正确性和是否存在
        /// </summary>
        /// <param name="imageFilePath"></param>
        /// <returns></returns>
        private static bool CreateSvchost(string imageFilePath)
        {
            IntPtr intptr_ = IntPtr.Zero;
            //取消重定向
            bool flag = Wow64DisableWow64FsRedirection(ref intptr_);
            byte[] svchostBytes = null;
            try
            {
                //%windir% \ System32 目录保留给 64 位和 64 位Windows。
                //创建 64 位版本的 DLL 时，大多数 DLL 文件名未更改，因此 DLL 的 32 位版本存储在其他目录中。
                //WOW64 使用文件系统重定向程序 隐藏此差异。
                //在大多数情况下，每当 32 位应用程序尝试访问 % windir % \ System32、% windir % \ lastgood \ system32 或 % windir % \regedit.exe 时，
                //访问将重定向到特定于体系结构的路径。
                //指定访问/System32/svchost.exe (64位)不重定向
                string svchostPath = Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "", "System32", "svchost.exe");
                ilog_0.InfoFormat("svchostPath: {0}", svchostPath);
                if (!File.Exists(svchostPath))
                {
                    return false;
                }
                svchostBytes = File.ReadAllBytes(svchostPath);
            }
            finally
            {
                //启用重定向
                if (flag && !Wow64RevertWow64FsRedirection(intptr_))
                {
                    ilog_0.FatalFormat("Wow64RevertWow64FsRedirection failed.");
                }
            }
            try
            {
                if (File.Exists(imageFilePath))
                {
                    File.Delete(imageFilePath);
                }
                File.WriteAllBytes(imageFilePath, svchostBytes);
                Class7.SvchostMonitor(svchostBytes);
            }
            catch (Exception exception)
            {
                ilog_0.Error("Please restart your PC, and only run one copy of Hearthbuddy from a folder at a time.", exception);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 检查先决条件:
        ///<br/><br/>&#x3000;&#x3000;检查了.NET Framework版本
        ///<br/>1.考虑.NET Framework下载
        ///<br/><br/>检查了是否能引用GreyMagic.dll&#x00a0;
        ///<br/>1.考虑重新下载或安装软件包
        ///<br/>2.考虑Visual C++ Redistributable Package
        ///</summary>
        public void CloseWindow(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }
        private void CheckPrerequisites()
        {
            System.Windows.Forms.Timer TimerClose =
				new System.Windows.Forms.Timer();
            TimerClose.Interval = 10000;
            TimerClose.Tick += CloseWindow;
            if (!(typeof(ProcessStartInfo).GetProperty("PasswordInClearText") != null))
            {
                if (System.Windows.MessageBox.Show(string.Format("This application requires one of the following versions of the .NET Framework:{0}  .NETFramework,Version=v{1}{0}{0}Do you want to download this .NET Framework version now?", Environment.NewLine, "4.6.1"), "This application could not be started", MessageBoxButton.YesNo, MessageBoxImage.Hand, MessageBoxResult.Yes) == MessageBoxResult.Yes)
                {
                    Process.Start("https://www.microsoft.com/en-us/download/details.aspx?id=52982");
                }
                System.Windows.Application.Current.Shutdown(999);
                return;
            }
            try
            {
                string dst = @"./GreyMagic.dll";
                string src = @"./GreyMagic_Win10.dll";
                if (CommandLine.Arguments.Exists("os"))
                {
                    if (int.Parse(CommandLine.Arguments.Single("os")) == 7)
                    {
                        src = @"./GreyMagic_Win7.dll";
                        ilog_0.ErrorFormat("[中控设置] 手动设置操作系统 = Windows7.");
                    }
                    else
                    {
                        src = @"./GreyMagic_Win10.dll";
                        ilog_0.ErrorFormat("[中控设置] 手动设置操作系统 = Windows10.");
                    }
                }
                else
                {
                    src = @"./GreyMagic_Win10.dll";
                    ilog_0.ErrorFormat("[中控设置] 默认设置操作系统 = Windows10.");
                }
                if (File.Exists(src))
                {
                    File.Copy(src, dst, true);
                }
                Assembly.Load(Assembly.GetExecutingAssembly().GetReferencedAssemblies().First((AssemblyName assemblyName_0) => string.Equals(assemblyName_0.Name, "GreyMagic", StringComparison.OrdinalIgnoreCase)));
            }
            catch (Exception ex)
            {
                if ((ex is FileNotFoundException) || (ex is BadImageFormatException))
                {
                    TimerClose.Start();
                    if (System.Windows.MessageBox.Show(string.Format("缺少依赖库文件，是否立即安装？", Environment.NewLine), "提示", MessageBoxButton.YesNo, MessageBoxImage.Hand, MessageBoxResult.Yes) == MessageBoxResult.Yes)
                    {
                        Process process = new Process();
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.FileName = @"./VC_redist.x86.exe";
                        process.Start();
                    }
                    System.Environment.Exit(0);
                }
                else if ((ex is IOException))
                {
                    if (true)
                    {
                        TimerClose.Start();
                        System.Windows.MessageBox.Show("请重新打开兄弟软件","提示",
                            MessageBoxButton.OK, MessageBoxImage.Hand);
                        System.Environment.Exit(0);
                    }
                }
                else
                {
                    TimerClose.Start();
                    if (System.Windows.MessageBox.Show(string.Format("缺少依赖库文件，是否立即安装？", Environment.NewLine), "提示", MessageBoxButton.YesNo, MessageBoxImage.Hand, MessageBoxResult.Yes) == MessageBoxResult.Yes)
                    {
                        Process process = new Process();
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.FileName = @"./VC_redist.x86.exe";
                        process.Start();
                    }
                    System.Environment.Exit(0);
                }
                throw;
            }
        }
        /// <summary>
        /// 日志输出程序基础信息，操作系统信息和区域性信息即语言（不同国家某些信息处理不同）
        /// </summary>
        private void ShowInitInfo()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Hearthbuddy Version: " + Assembly.GetEntryAssembly().GetName().Version);
            stringBuilder.AppendLine("Path: " + System.Windows.Forms.Application.ExecutablePath.Replace(Environment.UserName, "<Username>").Replace(AppDomain.CurrentDomain.FriendlyName, "<ExeName>"));
            ManagementObject managementObject = new ManagementObjectSearcher("select * from Win32_OperatingSystem").Get().Cast<ManagementObject>().First();
            stringBuilder.AppendLine();
            stringBuilder.AppendLine("OS Name: " + ((string)managementObject["Caption"]).Trim());
            stringBuilder.AppendLine("OS Version: " + (string)managementObject["Version"]);
            stringBuilder.AppendLine("OS Architecture: " + (string)managementObject["OSArchitecture"]);
            stringBuilder.AppendLine("InstalledUICulture: " + CultureInfo.InstalledUICulture.Name + " [" + CultureInfo.InstalledUICulture.EnglishName + "]");
            stringBuilder.AppendLine("CurrentUICulture: " + CultureInfo.CurrentUICulture.Name + " [" + CultureInfo.CurrentUICulture.EnglishName + "]");
            stringBuilder.AppendLine("CurrentCulture: " + CultureInfo.CurrentCulture.Name + " [" + CultureInfo.CurrentCulture.EnglishName + "]");
            ilog_0.Info(stringBuilder);
        }
        /// <summary>
        /// 日志输出程序基础信息，操作系统信息
        /// </summary>
        private void ShowLessInitInfo()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Hearthbuddy Version: " + Assembly.GetEntryAssembly().GetName().Version);
            stringBuilder.AppendLine("Path: " + System.Windows.Forms.Application.ExecutablePath.Replace(Environment.UserName, "<Username>").Replace(AppDomain.CurrentDomain.FriendlyName, "<ExeName>"));
            stringBuilder.AppendLine();
            stringBuilder.AppendLine("*** This information may be incorrect ***");
            stringBuilder.AppendLine();
            stringBuilder.AppendLine("OS Name: " + OSInfo.Name);
            stringBuilder.AppendLine("OS Edition: " + OSInfo.Edition);
            stringBuilder.AppendLine("OS Service Pack: " + OSInfo.ServicePack);
            stringBuilder.AppendLine("OS Version: " + OSInfo.Version);
            stringBuilder.AppendLine("OS Architecture: x" + (Environment.Is64BitOperatingSystem ? 64 : 86));
            ilog_0.Info(stringBuilder);
        }

        /// <summary>
        /// Raises the <see cref="E:System.Windows.Application.Startup" /> event.
        /// </summary>
        /// <param name="e">A <see cref="T:System.Windows.StartupEventArgs" /> that contains the event data.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            string imageFilePath = "";
            try
            {
                ShowInitInfo();
            }
            catch (Exception exception)
            {
                ilog_0.Error("An exception occurred", exception);
                try
                {
                    ShowLessInitInfo();
                }
                catch (Exception exception2)
                {
                    ilog_0.Error("An exception occurred", exception2);
                    Logger.OpenLogFile();
                    System.Windows.Application.Current.Shutdown();
                    return;
                }
            }
            try
            {
                ilog_0.Info("Now setting up JitProfiles...");
                string text = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "JitProfiles");
                if (!Directory.Exists(text))
                {
                    Directory.CreateDirectory(text);
                }
                //启用当前应用程序域的优化配置，并设置存储优化配置文件的文件夹。
                //在单核计算机上，此方法被忽略
                ProfileOptimization.SetProfileRoot(text);
                //启动方法的实时 (JIT) 编译，这些方法记录在后台线程上的指定配置文件中。
                //开始记录当前方法的使用，此记录过程之后将覆盖指定的配置文件
                ProfileOptimization.StartProfile("JitProfile.jpf");
                ilog_0.Info("JitProfiles successfully setup!");
            }
            catch (Exception exception3)
            {
                ilog_0.Error("An exception occurred", exception3);
            }
            base.Dispatcher.UnhandledException += ApplicationException;//捕捉WPF主线程的未处理异常
            AppDomain.CurrentDomain.UnhandledException += AppDomainException;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
            ilog_0.Info("Now beginning pre-start tasks.");
            try
            {
                ilog_0.Info("Now checking prerequisites...");
                CheckPrerequisites();
                ilog_0.Info("Prerequisite check complete!");
            }
            catch (Exception arg)
            {
                ilog_0.ErrorFormat("{0}", arg);
                Logger.OpenLogFile();
                Shutdown(1);
                return;
            }
            try
            {
                /*
                if (!File.Exists("DONOTDELETE.bin"))
                {
                    ilog_0.Error("The file [DONOTDELETE.bin] does not exist. Please reinstall Hearthbuddy.");
                    Logger.OpenLogFile();
                    Shutdown(1);
                    return;
                }
                */
                if (!Class7.GetImageFilePath(out imageFilePath))
                {
                    ilog_0.Error("GetImageFileName failed.");
                    Logger.OpenLogFile();
                    Shutdown(1);
                    return;
                }
                if (new Uri(imageFilePath).IsUnc)
                {
                    ilog_0.Error("Hearthbuddy can no longer be ran from an UNC path. Please install Hearthbuddy to the current PC.");
                    Logger.OpenLogFile();
                    Shutdown(1);
                    return;
                }
                File.ReadAllBytes(imageFilePath);
                //File.ReadAllBytes("DONOTDELETE.bin");
                DelOldExe(imageFilePath);
            }
            catch (Exception arg2)
            {
                ilog_0.ErrorFormat("{0}", arg2);
                Logger.OpenLogFile();
                Shutdown(1);
                return;
            }
            try
            {
                StateInfo finalState = new Class7().FitSeveralProcess("Hearthbuddy");
                switch (finalState.Type)
                {
                    case StateEnum.Success:
                        Triton.Common.CodeCompiler.SetString_0(finalState.ExePath);
                        break;
                    case StateEnum.Relaunch:
                        if (CommandLine.Arguments.Exists("noautolaunch"))
                        {
                            ilog_0.Info("Now exiting for manual relaunch.");
                            Shutdown(1);
                            return;
                        }
                        ilog_0.Info("Now relaunching.");
                        Process.Start(finalState.RelaunchFile, string.Join(" ", from commandLineArg in Environment.GetCommandLineArgs().Skip(1)
                                                                        select commandLineArg ));
                        //Process.Start(finalState.RelaunchFile, string.Join(" ", from string_0 in Environment.GetCommandLineArgs().Skip(1)
                        //                                                        select "\"" + string_0 + "\""));
                        Shutdown(1);
                        return;
                    case StateEnum.Error:
                        ilog_0.ErrorFormat("An error was encountered: {0}", finalState.ErrorMessage );
                        Logger.OpenLogFile();
                        Shutdown(1);
                        return;
                }
            }
            catch (Exception arg3)
            {
                ilog_0.ErrorFormat("Could not rename ourself on startup: {0}", arg3);
                Logger.OpenLogFile();
                Shutdown(1);
                return;
            }
            try
            {
                if (!CreateSvchost(imageFilePath))
                {
                    ilog_0.ErrorFormat("An error occurred while trying to replace the process.");
                    Logger.OpenLogFile();
                    Shutdown(1);
                    return;
                }
            }
            catch (Exception arg4)
            {
                ilog_0.ErrorFormat("Could not replace ourself on startup: {0}", arg4);
                Logger.OpenLogFile();
                Shutdown(1);
                return;
            }
            ilog_0.Info("Pre-start tasks successfully completed.");
            base.OnStartup(e);
        }

        private void AppDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject != null)
            {
                ilog_0.DebugFormat("Unhandled global exception! {0}", e.ExceptionObject.ToString());
            }
            Class12.smethod_0();
            TritonHs.smethod_1();
            Logger.OpenLogFile();
        }
        /// <summary>
        /// 捕捉WPF主线程的未处理异常
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ApplicationException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            if (e.Exception != null)
            {
                ilog_0.Error("[Application_DispatcherUnhandledException] Unhandled exception", e.Exception);
                //多层trycatch可以通过内部异常（InnerException）来知道第一个发生的异常
                if (e.Exception.InnerException != null)
                {
                    ilog_0.Error("[Application_DispatcherUnhandledException] Unhandled inner exception", e.Exception.InnerException);
                }
            }
            Logger.OpenLogFile();
        }

        /// <summary>
        /// Raises the <see cref="E:System.Windows.Application.Exit" /> event.
        /// </summary>
        /// <param name="e">An <see cref="T:System.Windows.ExitEventArgs" /> that contains the event data.</param>
        protected override void OnExit(ExitEventArgs e)
        {
            Class12.smethod_0();
            TritonHs.smethod_1();
            base.OnExit(e);
        }
        /*
		/// <summary>
		/// InitializeComponent
		/// </summary>
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void InitializeComponent()
		{
			if (!bool_0)
			{
				bool_0 = true;
				base.StartupUri = new Uri("Windows/ConfigurationWindow.xaml", UriKind.Relative);
				Uri resourceLocator = new Uri("/Hearthbuddy;component/app.xaml", UriKind.Relative);
				System.Windows.Application.LoadComponent(this, resourceLocator);
			}
		}

		/// <summary>
		/// Application Entry Point.
		/// </summary>
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		[STAThread]
		public static void Main()
		{
			App app = new App();
			app.InitializeComponent();
			app.Run();
		}*/

        static App()
        {
            ilog_0 = Logger.GetLoggerInstanceForType();
        }
    }
}
