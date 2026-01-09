using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using log4net;
using ns2;
using Triton.Bot.Settings;
using Triton.Common;
using Triton.Common.LogUtilities;

namespace Hearthbuddy.Windows
{
	/// <summary>
	/// Interaction logic for LoginWindow.xaml
	/// </summary>
	/// <summary>
	/// LoginWindow
	/// </summary>
	public partial class LoginWindow : Window, IComponentConnector
	{
		private static readonly ILog ilog_0 = Logger.GetLoggerInstanceForType();

		private MainWindow mainWindow_0;

		[CompilerGenerated]
		private bool bool_0;

		//internal TextBox textBox_0;

		//internal Button button_0;

		//internal ComboBox comboBox_0;

		private bool bool_1;

		/// <summary>Does the login window need to be shown by the ConfigurationWindow. </summary>
		public bool NeedsToShow{ get; private set; }
		
		/// <summary> </summary>
		public LoginWindow()
		{
			InitializeComponent();
			NeedsToShow = true;
			mainWindow_0 = new MainWindow();
			if (CommandLine.Arguments.Exists("loginkey"))
			{
				GlobalSettings.Instance.LoginKey = CommandLine.Arguments.Single("loginkey");
			}
			textBox_0.Text = GlobalSettings.Instance.LoginKey;
			Keyboard.Focus(button_0);
			//有密码且自动登录 则跳转到mainwindow
			if (!string.IsNullOrEmpty(GlobalSettings.Instance.LoginKey) && (GlobalSettings.Instance.AuthLogin || CommandLine.Arguments.Exists("authlogin")))
			{
				JumpToMainWindow();
			}
		}

		private void button_0_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				GlobalSettings.Instance.LoginKey = textBox_0.Text.Trim();
				GlobalSettings.Instance.Save();
				if (!string.IsNullOrEmpty(GlobalSettings.Instance.LoginKey))
				{
					JumpToMainWindow();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "Hearthbuddy", MessageBoxButton.OK, MessageBoxImage.Hand);
				Environment.Exit(0);
			}
		}
		/// <summary>
		/// 直接跳转到mainwindow
		/// </summary>
		private void JumpToMainWindow()
		{
			base.Visibility = Visibility.Hidden;
			if (!CommandLine.Arguments.Exists("noupdate") && !GlobalSettings.Instance.DisableUpdateCheck)
			{
				try
				{
					Class12.VersionCheck();
				}
				catch (Exception exception)
				{
					ilog_0.Error("An error occurred while checking for updates.", exception);
				}
			}
			Class12.CanAuthLogin(GlobalSettings.Instance.AuthRegion, GlobalSettings.Instance.LoginKey);
			Application.Current.MainWindow = mainWindow_0;
			mainWindow_0.Visibility = Visibility.Visible;
			mainWindow_0.Show();
			mainWindow_0 = null;
			Close();
			NeedsToShow = false;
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
				Uri resourceLocator = new Uri("/Hearthbuddy;component/windows/loginwindow.xaml", UriKind.Relative);
				Application.LoadComponent(this, resourceLocator);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			default:
				bool_1 = true;
				break;
			case 1:
				textBox_0 = (TextBox)target;
				break;
			case 2:
				button_0 = (Button)target;
				button_0.Click += button_0_Click;
				break;
			case 3:
				comboBox_0 = (ComboBox)target;
				break;
			}
		}*/
	}
}
