using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Triton.Bot.Settings;
using Triton.Common;
using windows;

namespace Hearthbuddy.Windows
{
	/// <summary>
	/// Interaction logic for Configuration.xaml
	/// </summary>
	/// <summary>
	/// ConfigurationWindow
	/// </summary>
	public partial class ConfigurationWindow : Window, IComponentConnector
	{
		private readonly bool bool_0;

		//internal ComboBox comboBox_0;

		//internal Button button_0;

		//private bool bool_1;

		public void CloseWindow(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

		/// <summary> </summary>
		public ConfigurationWindow()
		{
			InitializeComponent();

			if (File.Exists(@"./我同意.txt"))
			{
				if (File.Exists(@"./我不同意.txt"))
				{
					File.Delete(@"./我不同意.txt");
				}
			}
			else
			{
				if (File.Exists(@"./我不同意.txt"))
				{
					AgreementWindow agreementWindow = new AgreementWindow();
					Application.Current.MainWindow = agreementWindow;
					agreementWindow.ShowDialog();
					if (!agreementWindow.a)
					{
						System.Environment.Exit(0);
					}
				}
				else
				{
					System.Windows.Forms.Timer TimerClose =
				    new System.Windows.Forms.Timer();
					TimerClose.Interval = 10000;
					TimerClose.Tick += CloseWindow;
					TimerClose.Start();
					System.Windows.MessageBox.Show("缺少协议文件，请重新解压（先关掉杀毒软件防火墙等）", "协议", MessageBoxButton.OK, MessageBoxImage.Hand);
					System.Environment.Exit(0);
				}
			}

			//获取命令行参数中config对应的值，放入Configuration.Instance.Name，不存在为Default
			if (CommandLine.Arguments.Exists("config"))
			{
				string text = CommandLine.Arguments.Single("config");
				if (new Regex("^[a-zA-Z0-9_]*$").IsMatch(text))
				{
					Configuration.Instance.Name = text;
					bool_0 = true;
				}
				else
				{
					Configuration.Instance.Name = "Default";
				}
			}
			else
			{
				Configuration.Instance.Name = "Default";
			}
			//LaunchLoginWindow("Default");
			button_0_Click(new object(), new RoutedEventArgs());//自动config
		}
		/// <summary>
		/// 添加配置文件，打开LoginWindow窗口，关闭当前窗口
		/// </summary>
		/// <param name="name"></param>
		private void LaunchLoginWindow(string name)
		{
			//GlobalSettings.Instance.Configurations内已有default
			if (!GlobalSettings.Instance.Configurations.Contains(name))
			{
				GlobalSettings.Instance.Configurations.Add(name);
			}
			GlobalSettings.Instance.LastUsedConfiguration = name;
			Configuration.Instance.Name = name;
			try
			{
				Visibility = Visibility.Hidden;
				LoginWindow loginWindow = new LoginWindow();
				int num = 0;
				//如果有配置文件和自动登录 loginWindow.NeedsToShow为False 不用显示loginWindow界面
				while (loginWindow.NeedsToShow)
				{
					Application.Current.MainWindow = loginWindow;
					loginWindow.ShowDialog();//loginWindow关闭时才会往下运行
					if (Application.Current.MainWindow == null || num > 5)
					{
						if (num > 5)
						{
							MessageBox.Show("Hearthbuddy has tried to login too many times. Please wait a short while and try again. Hearthbuddy will now close.", "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
						}
						Environment.Exit(0);
					}
					num++;
				}
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
				Environment.Exit(0);
			}
		}

		private void button_0_Click(object sender, RoutedEventArgs e)
		{
			//下拉框所给值，默认Default
			string text = comboBox_0.Text;
			if (string.IsNullOrEmpty(text))
			{
				MessageBox.Show("Please select or enter a valid configuration to use.", "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else if (!new Regex("^[a-zA-Z0-9_\\-]*$").IsMatch(text))
			{
				MessageBox.Show("The configuration name is invalid. Please use only alphanumeric, the underscore, or a dash characters (a-z, A-Z, 0-9, _, -).", "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else
			{
				LaunchLoginWindow(text);
			}
		}

		private void method_1(object sender, RoutedEventArgs e)
		{
			if (bool_0)
			{
				LaunchLoginWindow(Configuration.Instance.Name);
			}
		}
		/*
		/// <summary>
		/// InitializeComponent
		/// </summary>
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		public void InitializeComponent()
		{
			if (!bool_1)
			{
				bool_1 = true;
				Uri resourceLocator = new Uri("/Hearthbuddy;component/windows/configurationwindow.xaml", UriKind.Relative);
				Application.LoadComponent(this, resourceLocator);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			default:
				bool_1 = true;
				break;
			case 1:
				((ConfigurationWindow)target).Loaded += method_1;
				break;
			case 2:
				comboBox_0 = (ComboBox)target;
				break;
			case 3:
				button_0 = (Button)target;
				button_0.Click += button_0_Click;
				break;
			}
		}*/
	}
}
