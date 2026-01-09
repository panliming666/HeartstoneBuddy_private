using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using GreyMagic;
using log4net;
using Triton.Common;
using Triton.Common.LogUtilities;
using Triton.Game;
//using Triton.Game.Mapping;

namespace Triton.Bot
{
	public static class BotManager
	{
		public delegate void BotEvent(IBot bot);

		private static readonly ILog ilog_0;

		[CompilerGenerated]
		private static List<IBot> list_0;

		[CompilerGenerated]
		private static BotEvent botEvent_0;

		[CompilerGenerated]
		private static BotEvent botEvent_1;

		[CompilerGenerated]
		private static BotEvent botEvent_2;

		[CompilerGenerated]
		private static BotEvent botEvent_3;

		[CompilerGenerated]
		private static BotEvent botEvent_4;

		[CompilerGenerated]
		private static BotEvent botEvent_5;

		private static readonly object object_0;

		private static readonly AutoResetEvent autoResetEvent_0;

		private static bool bool_0;

		private static bool bool_1;

		private static bool bool_2;

		private static IBot ibot_0;

		[CompilerGenerated]
		private static EventHandler<BotChangedEventArgs> eventHandler_0;

		[CompilerGenerated]
		private static EventHandler<ClientFrozenEventArgs> eventHandler_1;

		[CompilerGenerated]
		private static Thread thread_0;

		private static bool bool_3;

		private static int int_0;

		private static int int_1;

		public static List<IBot> Bots
		{
			[CompilerGenerated]
			get
			{
				return list_0;
			}
			[CompilerGenerated]
			private set
			{
				list_0 = value;
			}
		}

		private static string String_0 => Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);

		public static string BotsPath => Path.Combine(String_0, "Bots");

		public static IBot CurrentBot
		{
			get
			{
				return ibot_0;
			}
			set
			{
				lock (object_0)
				{
					if (IsRunning)
					{
						throw new InvalidOperationException("The CurrentBot cannot change while the bot is running. Please Stop it first.");
					}
					if (value == null)
					{
						throw new InvalidOperationException("The CurrentBot cannot be set to null.");
					}
					if (ibot_0 != value)
					{
						IBot old = ibot_0;
						ibot_0 = value;
						TritonHs.InvokeEvent(eventHandler_0, null, new BotChangedEventArgs(old, ibot_0));
					}
				}
			}
		}

		public static Thread BotThread
		{
			[CompilerGenerated]
			get
			{
				return thread_0;
			}
			[CompilerGenerated]
			private set
			{
				thread_0 = value;
			}
		}

		public static int MsBetweenTicks
		{
			get
			{
				return int_0;
			}
			set
			{
				int_0 = value;
				if (int_0 < 0)
				{
					int_0 = 0;
				}
				ilog_0.InfoFormat("[BotManager] MsBetweenTicks = {0}", int_0);
			}
		}

		public static bool ClientFrozen => bool_3;

		public static int MsBeforeNextTick
		{
			get
			{
				return int_1;
			}
			set
			{
				int_1 = value;
				if (int_1 < 0)
				{
					int_1 = 0;
				}
			}
		}

		public static bool IsRunning => BotThread != null;

		public static event BotEvent PreStart
		{
			[CompilerGenerated]
			add
			{
				BotEvent botEvent = botEvent_0;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Combine(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_0, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
			[CompilerGenerated]
			remove
			{
				BotEvent botEvent = botEvent_0;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Remove(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_0, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
		}

		public static event BotEvent PostStart
		{
			[CompilerGenerated]
			add
			{
				BotEvent botEvent = botEvent_1;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Combine(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_1, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
			[CompilerGenerated]
			remove
			{
				BotEvent botEvent = botEvent_1;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Remove(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_1, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
		}

		public static event BotEvent PreTick
		{
			[CompilerGenerated]
			add
			{
				BotEvent botEvent = botEvent_2;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Combine(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_2, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
			[CompilerGenerated]
			remove
			{
				BotEvent botEvent = botEvent_2;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Remove(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_2, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
		}

		public static event BotEvent PostTick
		{
			[CompilerGenerated]
			add
			{
				BotEvent botEvent = botEvent_3;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Combine(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_3, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
			[CompilerGenerated]
			remove
			{
				BotEvent botEvent = botEvent_3;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Remove(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_3, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
		}

		public static event BotEvent PreStop
		{
			[CompilerGenerated]
			add
			{
				BotEvent botEvent = botEvent_4;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Combine(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_4, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
			[CompilerGenerated]
			remove
			{
				BotEvent botEvent = botEvent_4;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Remove(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_4, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
		}

		public static event BotEvent PostStop
		{
			[CompilerGenerated]
			add
			{
				BotEvent botEvent = botEvent_5;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Combine(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_5, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
			[CompilerGenerated]
			remove
			{
				BotEvent botEvent = botEvent_5;
				BotEvent botEvent2;
				do
				{
					botEvent2 = botEvent;
					BotEvent value2 = (BotEvent)Delegate.Remove(botEvent2, value);
					botEvent = Interlocked.CompareExchange(ref botEvent_5, value2, botEvent2);
				}
				while ((object)botEvent != botEvent2);
			}
		}

		public static event EventHandler<BotChangedEventArgs> OnBotChanged
		{
			[CompilerGenerated]
			add
			{
				EventHandler<BotChangedEventArgs> eventHandler = eventHandler_0;
				EventHandler<BotChangedEventArgs> eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler<BotChangedEventArgs> value2 = (EventHandler<BotChangedEventArgs>)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler<BotChangedEventArgs> eventHandler = eventHandler_0;
				EventHandler<BotChangedEventArgs> eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler<BotChangedEventArgs> value2 = (EventHandler<BotChangedEventArgs>)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
		}

		public static event EventHandler<ClientFrozenEventArgs> OnClientFrozen
		{
			[CompilerGenerated]
			add
			{
				EventHandler<ClientFrozenEventArgs> eventHandler = eventHandler_1;
				EventHandler<ClientFrozenEventArgs> eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler<ClientFrozenEventArgs> value2 = (EventHandler<ClientFrozenEventArgs>)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler<ClientFrozenEventArgs> eventHandler = eventHandler_1;
				EventHandler<ClientFrozenEventArgs> eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler<ClientFrozenEventArgs> value2 = (EventHandler<ClientFrozenEventArgs>)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
		}

		static BotManager()
		{
			ilog_0 = Logger.GetLoggerInstanceForType();
			autoResetEvent_0 = new AutoResetEvent(initialState: false);
			object_0 = new object();
			MsBetweenTicks = 5;
		}

		public static bool Load()
		{
			try
			{
				string botsPath = BotsPath;
				lock (object_0)
				{
					if (Bots != null)
					{
						ilog_0.ErrorFormat("[Load] This function can only be called once.");
						return false;
					}
					Bots = new List<IBot>();

					//判断文件是否存在
					if (!Directory.Exists(botsPath))
					{
						Directory.CreateDirectory(botsPath);
					}
					string path = Path.Combine(Path.GetDirectoryName(
						Assembly.GetExecutingAssembly().Location), "CompiledAssemblies");
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					string pathDefaultBot = Path.Combine(path, "DefaultBot.dll");

					//重新编译或加载
					if (File.Exists(pathDefaultBot))
					{
						Assembly ass = Assembly.LoadFrom(pathDefaultBot);
						Bots.AddRange(new TypeLoader<IBot>(ass));
					}
					else
					{
						AssemblyLoader<IBot> assemblyLoader = new AssemblyLoader<IBot>(botsPath, detectFileChanges: false);
						foreach (IBot item in assemblyLoader.Instances.AsReadOnly())
						{
							try
							{
								Bots.Add(item);
							}
							catch (Exception exception)
							{
								ilog_0.Debug("[Load] Exception thrown when initializing " +
									item.Name + ". Bot  will not be loaded.", exception);
							}
						}
					}

					//初始化
					foreach (IBot item in Bots)
					{
						try
						{
							Utility.smethod_0(item);
							item.Initialize();
						}
						catch (Exception exception)
						{
							ilog_0.Debug("[Load] Exception thrown when initializing " +
								item.Name + ". Bot  will not be loaded.", exception);
							Utility.smethod_1(item);
							item.Deinitialize();
						}
					}
					return true;
				}
			}
			catch (Exception arg)
			{
				ilog_0.ErrorFormat("[Load] An exception occurred: {0}.", arg);
			}
			return false;
		}

		internal static void smethod_0(IBot ibot_1)
		{
			try
			{
				lock (object_0)
				{
					if (bool_0)
					{
						return;
					}
					bool_0 = true;
				}
				smethod_3(ibot_1, botEvent_0);
				try
				{
					using (TritonHs.AcquireFrame())
					{
						using (TritonHs.Memory.TemporaryCacheState(enabledTemporarily: false))
						{
							TritonHs.Memory.ClearCache();
							ibot_1.Start();
						}
					}
				}
				catch (Exception exception)
				{
					ilog_0.Error("[Start] Exception during execution:", exception);
					throw;
				}
				smethod_3(ibot_1, botEvent_1);
			}
			finally
			{
				lock (object_0)
				{
					bool_0 = false;
				}
			}
		}

		internal static void smethod_1(IBot ibot_1)
		{
			try
			{
				lock (object_0)
				{
					if (bool_1)
					{
						return;
					}
					bool_1 = true;
				}
				smethod_3(ibot_1, botEvent_2);
				try
				{
					using (TritonHs.AcquireFrame())
					{
						using (TritonHs.Memory.TemporaryCacheState(enabledTemporarily: false))
						{
							TritonHs.Memory.ClearCache();
							ibot_1.Tick();//DefaultBots.Tick;
							TritonHs.smethod_2(bool_3: false);
						}
					}
				}
				catch (Exception exception)
				{
					ilog_0.Error("[Tick] Exception during execution:", exception);
					throw;
				}
				smethod_3(ibot_1, botEvent_3);
			}
			finally
			{
				lock (object_0)
				{
					bool_1 = false;
				}
			}
		}

		internal static void smethod_2(IBot ibot_1)
		{
			try
			{
				lock (object_0)
				{
					if (bool_2)
					{
						return;
					}
					bool_2 = true;
				}
				smethod_3(ibot_1, botEvent_4);
				try
				{
					using (TritonHs.AcquireFrame())
					{
						using (TritonHs.Memory.TemporaryCacheState(enabledTemporarily: false))
						{
							TritonHs.Memory.ClearCache();
							ibot_1.Stop();
						}
					}
				}
				catch (Exception exception)
				{
					ilog_0.Error("[Stop] Exception during execution:", exception);
					throw;
				}
				smethod_3(ibot_1, botEvent_5);
			}
			finally
			{
				lock (object_0)
				{
					bool_2 = false;
				}
			}
		}

		private static void smethod_3(IBot ibot_1, BotEvent botEvent_6)
		{
			if (botEvent_6 == null)
			{
				return;
			}
			try
			{
				using (TritonHs.AcquireFrame())
				{
					using (TritonHs.Memory.TemporaryCacheState(enabledTemporarily: false))
					{
						botEvent_6(ibot_1);
					}
				}
			}
			catch (Exception exception)
			{
				ilog_0.Error("[Invoke] Error during execution:", exception);
				throw;
			}
		}

		public static bool Start()
		{
			lock (object_0)
			{
				if (IsRunning)
				{
					ilog_0.ErrorFormat("[Start] The BotThread is already running. Please use BotManager.Stop first.");
					return false;
				}
				if (!TritonHs.Initialized)
				{
					ilog_0.ErrorFormat("[Start] TritonHs is not initialized yet.");
					return false;
				}
				if (CurrentBot == null)
				{
					ilog_0.ErrorFormat("[Start] There is no bot to run. Please assign a bot first.");
					return false;
				}
				ilog_0.InfoFormat("[Start] Now creating the BotThread.");
				bool_3 = false;
                BotThread = new Thread(smethod_4);
                BotThread.Name = "BotThread";
                BotThread.Start();
                return true;
			}
		}

		public static bool Stop()
		{
			lock (object_0)
			{
				if (BotThread == null)
				{
					ilog_0.ErrorFormat("[Stop] The BotThread is not running. Please use BotManager.Start first.");
					return false;
				}
				ilog_0.InfoFormat("[Stop] Now requesting the BotThread to stop.");
				autoResetEvent_0.Set();
				return true;
			}
		}

		private static void smethod_4()
		{
			lock (object_0)
			{
				Thread.Sleep(1);
			}
			TritonHs.Memory.DisableCache();
			TritonHs.Memory.ClearCache();
			TritonHs.Memory.Executor.FrameDropWaitTime = 15000u;
			TritonHs.Memory.Executor.ExecuteWaitTime = 15000;
			try
			{
				TritonHs.smethod_2();
			}
			catch
			{
			}
			try
			{
				smethod_0(CurrentBot);
			}
			catch
			{
				autoResetEvent_0.Set();
			}
			//等待0秒,如果当前实例收到信号,则为 true；否则为 false,
			//如果在指定的秒数后，没有收到任何信号，那么后续代码将继续执行
			while (!autoResetEvent_0.WaitOne(0))
			{
				try
				{
					if (MsBeforeNextTick != 0)
					{
						Thread.Sleep(MsBeforeNextTick);
						MsBeforeNextTick = 0;
					}
					smethod_1(CurrentBot);//
					bool_3 = false;
					if (MsBetweenTicks != 0)
					{
						Thread.Sleep(MsBetweenTicks);
					}
				}
				catch (InjectionDesyncException)
				{
					ilog_0.DebugFormat("[BotThreadFunction] An InjectionDesyncException was detected.");
					bool_3 = true;
					TritonHs.InvokeEvent(eventHandler_1, null, new ClientFrozenEventArgs());
				}
				catch
				{
				}
			}
			try
			{
				smethod_2(CurrentBot);
			}
			catch
			{
			}
			BotThread = null;
			if (bool_3)
			{
				TritonHs.InvokeEvent(eventHandler_1, null, new ClientFrozenEventArgs());
			}
			else
			{
				try
				{
					TritonHs.smethod_2();
				}
				catch
				{
				}
			}
		}

		public static void Deinitialize()
		{
			if (Bots == null)
			{
				return;
			}
			foreach (IBot bot in Bots)
			{
				try
				{
					bot.Deinitialize();
				}
				catch (Exception arg)
				{
					ilog_0.ErrorFormat("[BotManager] An exception occurred in {0}'s Deinitialize function. {1}", bot.Name, arg);
				}
			}
			Bots.Clear();
		}
	}
}
