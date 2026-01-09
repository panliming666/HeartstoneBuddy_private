using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Buddy.Coroutines
{
	public sealed class Coroutine : IDisposable
	{
		private class Class65 : INotifyCompletion
		{
			[CompilerGenerated]
			private bool bool_0;

			public bool Boolean_0
			{
				[CompilerGenerated]
				get
				{
					return bool_0;
				}
				[CompilerGenerated]
				set
				{
					bool_0 = value;
				}
			}

			public bool Boolean_1 => false;
			public bool IsCompleted => false;
			public Class65 GetAwaiter()
			{
				return this;
			}

			public void method_1()
			{
				if (Boolean_0)
				{
					throw smethod_1();
				}
			}
			public void GetResult() { }
			public void OnCompleted(Action continuation)
			{
				if (Current.action_0 != null)
				{
					Current.bool_0 = true;
				}
				Current.action_0 = continuation;
			}
		}

		[CompilerGenerated]
		private sealed class Class66
		{
			public Func<Task> func_0;

			public async Task<object> method_0()
			{
				await func_0();
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class Class67
		{
			public Coroutine coroutine_0;

			public Func<Task<object>> func_0;

			public void method_0()
			{
				Task<object> task;
				try
				{
					task = func_0();
				}
				catch (Exception innerException)
				{
					throw coroutine_0.method_1(new CoroutineUnhandledException("Exception was thrown by root coroutine task producer", innerException));
				}
				if (task == null)
				{
					throw coroutine_0.method_1(new CoroutineBehaviorException("The root coroutine task producer returned null"));
				}
				coroutine_0.task_0 = task;
			}
		}

		private readonly Class65 class65_0 = new Class65();

		private Task<object> task_0;

		private Action action_0;

		private bool bool_0;

		[ThreadStatic]
		private static Coroutine coroutine_0;

		[CompilerGenerated]
		private object object_0;

		[CompilerGenerated]
		private CoroutineStatus coroutineStatus_0;

		[CompilerGenerated]
		private bool bool_1;

		[CompilerGenerated]
		private CoroutineException coroutineException_0;

		[CompilerGenerated]
		private int int_0;

		public static Coroutine Current => coroutine_0;

		public object Result
		{
			[CompilerGenerated]
			get
			{
				return object_0;
			}
			[CompilerGenerated]
			private set
			{
				object_0 = value;
			}
		}

		public CoroutineStatus Status
		{
			[CompilerGenerated]
			get
			{
				return coroutineStatus_0;
			}
			[CompilerGenerated]
			private set
			{
				coroutineStatus_0 = value;
			}
		}

		public bool IsDisposed
		{
			[CompilerGenerated]
			get
			{
				return bool_1;
			}
			[CompilerGenerated]
			private set
			{
				bool_1 = value;
			}
		}

		public CoroutineException FaultingException
		{
			[CompilerGenerated]
			get
			{
				return coroutineException_0;
			}
			[CompilerGenerated]
			private set
			{
				coroutineException_0 = value;
			}
		}

		public bool IsFinished
		{
			get
			{
				if (Status != CoroutineStatus.RanToCompletion && Status != CoroutineStatus.Faulted)
				{
					return Status == CoroutineStatus.Stopped;
				}
				return true;
			}
		}

		public int Ticks
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			private set
			{
				int_0 = value;
			}
		}

		private static Func<Task<object>> smethod_0(Func<Task> func_0)
		{
			return async delegate
			{
				await func_0();
				return null;
			};
		}

		public Coroutine(Func<Task> taskProducer)
			: this(smethod_0(taskProducer))
		{
		}

		public Coroutine(Func<Task<object>> taskProducer)
		{
			Coroutine coroutine_0 = this;
			if (taskProducer == null)
			{
				throw new ArgumentNullException("taskProducer");
			}
			action_0 = delegate
			{
				Task<object> task;
				try
				{
					task = taskProducer();
				}
				catch (Exception innerException)
				{
					throw coroutine_0.method_1(new CoroutineUnhandledException("Exception was thrown by root coroutine task producer", innerException));
				}
				if (task == null)
				{
					throw coroutine_0.method_1(new CoroutineBehaviorException("The root coroutine task producer returned null"));
				}
				coroutine_0.task_0 = task;
			};
			Status = CoroutineStatus.Runnable;
		}

		public void Resume()
		{
			if (IsDisposed)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
			if (IsFinished)
			{
				throw new InvalidOperationException("This coroutine has finished execution and cannot be resumed.");
			}
			if (coroutine_0 == this)
			{
				throw new InvalidOperationException("A coroutine cannot resume itself");
			}
			method_0(bool_2: false);//
		}

		private void method_0(bool bool_2)
		{
			SynchronizationContext current = SynchronizationContext.Current;
			Coroutine coroutine = coroutine_0;
			try
			{
				coroutine_0 = this;
				SynchronizationContext.SetSynchronizationContext(null);
				Action action = action_0;
				action_0 = null;
				action();
				if (!bool_2)
				{
					Ticks++;
				}
				method_2(bool_2);
			}
			finally
			{
				coroutine_0 = coroutine;
				SynchronizationContext.SetSynchronizationContext(current);
			}
		}

		private Exception method_1(CoroutineException coroutineException_1)
		{
			Status = CoroutineStatus.Faulted;
			FaultingException = coroutineException_1;
			return coroutineException_1;
		}

		private void method_2(bool bool_2)
		{
			switch (task_0.Status)
			{
			case TaskStatus.WaitingForActivation:
				if (bool_2)
				{
					throw method_1(new CoroutineBehaviorException("The coroutine could not successfully be disposed of. This is usually an indication that the CoroutineStoppedException was caught."));
				}
				if (action_0 == null)
				{
					throw method_1(new CoroutineBehaviorException("No continuation was queued and coroutine didn't finish. This is usually an indication that an external task was awaited, which is not supported by coroutines."));
				}
				if (bool_0)
				{
					throw method_1(new CoroutineBehaviorException("Multiple continuations were encountered in a single coroutine tick. This is usually an indication that a coroutine task was created but not awaited."));
				}
				break;
			default:
				throw method_1(new CoroutineBehaviorException("Unexpected task status " + task_0.Status));
			case TaskStatus.RanToCompletion:
				if (action_0 != null)
				{
					throw method_1(new CoroutineBehaviorException("The coroutine finished with a continuation queued. This is usually an indication that a task was created but not awaited."));
				}
				Status = CoroutineStatus.RanToCompletion;
				Result = task_0.Result;
				break;
			case TaskStatus.Canceled:
				try
				{
					task_0.Wait(0);
					throw method_1(new CoroutineBehaviorException("Coroutine was canceled without any exceptions"));
				}
				catch (AggregateException ex2)
				{
					throw method_1(new CoroutineUnhandledException("Exception was thrown by coroutine", ex2.InnerExceptions.FirstOrDefault()));
				}
			case TaskStatus.Faulted:
			{
				Exception ex = task_0.Exception.InnerExceptions.FirstOrDefault();
				if (!(ex is CoroutineStoppedException))
				{
					throw method_1(new CoroutineUnhandledException("Exception was thrown by coroutine", ex));
				}
				Status = CoroutineStatus.Stopped;
				break;
			}
			}
		}

		public void Dispose()
		{
			if (IsDisposed)
			{
				return;
			}
			if (Current == this)
			{
				IsDisposed = true;
				throw smethod_1();
			}
			if (Status == CoroutineStatus.Runnable)
			{
				if (task_0 != null)
				{
					class65_0.Boolean_0 = true;
					method_0(bool_2: true);
				}
				else
				{
					action_0 = null;
				}
			}
			IsDisposed = true;
		}

		public override string ToString()
		{
			switch (Status)
			{
			default:
				return "Invalid state";
			case CoroutineStatus.Runnable:
				return "Runnable";
			case CoroutineStatus.RanToCompletion:
				if (Result != null)
				{
					return "Ran to completion. Result: " + Result;
				}
				return "Ran to completion";
			case CoroutineStatus.Stopped:
				return "Stopped";
			case CoroutineStatus.Faulted:
				if (FaultingException != null)
				{
					return "Faulted with exception " + FaultingException.InnerException.GetType();
				}
				return "Faulted";
			}
		}

		internal static Exception smethod_1()
		{
			return new CoroutineStoppedException("Coroutine was stopped");
		}

		private static void smethod_2()
		{
			if (coroutine_0 == null)
			{
				throw new InvalidOperationException("This function can only be used from within a coroutine");
			}
		}

		private static async Task smethod_3()
		{
			Class65 @class = Current.class65_0.GetAwaiter();
			if (!@class.Boolean_1)
			{
				await Current.class65_0;
				//object obj = default(object);
				//@class = (Class65)obj;
			}
			@class.method_1();
			@class = null;
		}
		/// <summary>
		/// ¼ì²écoroutine_0ÊÇ·ñÎª¿Õ£¬
		/// </summary>
		/// <returns></returns>
		public static Task Yield()
		{
			smethod_2();
			return smethod_3();
		}

		private static async Task smethod_4(TimeSpan timeSpan_0)
		{
			object obj = default(object);
			if (!(timeSpan_0 == Timeout.InfiniteTimeSpan))
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				do
				{
					Class65 @class = Current.class65_0.GetAwaiter();
					if (!@class.Boolean_1)
					{
						await @class;
						//@class = (Class65)obj;
						//obj = null;
					}
					@class.method_1();
				}
				while (stopwatch.Elapsed < timeSpan_0);
				return;
			}
			while (true)
			{
				Class65 class2 = Current.class65_0.GetAwaiter();
				if (!class2.Boolean_1)
				{
					await class2;
					//class2 = (Class65)obj;
					//obj = null;
				}
				class2.method_1();
			}
		}

		public static Task Sleep(TimeSpan timeout)
		{
			if (timeout < TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			smethod_2();
			return smethod_4(timeout);
		}

		public static Task Sleep(int milliseconds)
		{
			if (milliseconds < 0 && milliseconds != -1)
			{
				throw new ArgumentOutOfRangeException("milliseconds");
			}
			return Sleep(new TimeSpan(0, 0, 0, 0, milliseconds));
		}

		private static async Task<bool> smethod_5(TimeSpan timeSpan_0, Func<bool> func_0)
		{
			if (timeSpan_0 == TimeSpan.Zero)
			{
				return func_0();
			}
			object obj = default(object);
			if (!(timeSpan_0 == Timeout.InfiniteTimeSpan))
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (!func_0())
				{
					Class65 @class = Current.class65_0.GetAwaiter();
					if (!@class.Boolean_1)
					{
						await @class;
						//@class = (Class65)obj;
						//obj = null;
					}
					@class.method_1();
					if (!(stopwatch.Elapsed < timeSpan_0))
					{
						return false;
					}
				}
				return true;
			}
			while (!func_0())
			{
				Class65 class2 = Current.class65_0.GetAwaiter();
				if (!class2.Boolean_1)
				{
					await class2;
					//class2 = (Class65)obj;
					//obj = null;
				}
				class2.method_1();
			}
			return true;
		}

		public static Task<bool> Wait(TimeSpan maxWaitTimeout, Func<bool> condition)
		{
			if (maxWaitTimeout < TimeSpan.Zero && maxWaitTimeout != Timeout.InfiniteTimeSpan)
			{
				throw new ArgumentOutOfRangeException("maxWaitTimeout", "Cannot wait for a negative timespan");
			}
			if (condition == null)
			{
				throw new ArgumentNullException("condition");
			}
			smethod_2();
			return smethod_5(maxWaitTimeout, condition);
		}

		public static Task<bool> Wait(int maxWaitMs, Func<bool> condition)
		{
			if (maxWaitMs < 0 && maxWaitMs != -1)
			{
				throw new ArgumentOutOfRangeException("maxWaitMs", "Cannot wait for a negative amount of time");
			}
			return Wait(new TimeSpan(0, 0, 0, 0, maxWaitMs), condition);
		}

		private static async Task<bool> smethod_6(Task task_1, TimeSpan timeSpan_0)
		{
			if (timeSpan_0 == TimeSpan.Zero)
			{
				return task_1.Wait(0);
			}
			object obj = default(object);
			if (!(timeSpan_0 == Timeout.InfiniteTimeSpan))
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (!task_1.Wait(0))
				{
					Class65 @class = Current.class65_0.GetAwaiter();
					if (!@class.Boolean_1)
					{
						await @class;
						//@class = (Class65)obj;
						//obj = null;
					}
					@class.method_1();
					if (!(stopwatch.Elapsed < timeSpan_0))
					{
						return false;
					}
				}
				return true;
			}
			while (!task_1.Wait(0))
			{
				Class65 class2 = Current.class65_0.GetAwaiter();
				if (!class2.Boolean_1)
				{
					await class2;
					//class2 = (Class65)obj;
					//obj = null;
				}
				class2.method_1();
			}
			return true;
		}

		public static Task ExternalTask(Task externalTask)
		{
			return ExternalTask(externalTask, Timeout.InfiniteTimeSpan);
		}

		public static Task<bool> ExternalTask(Task externalTask, TimeSpan timeout)
		{
			if (externalTask == null)
			{
				throw new ArgumentNullException("externalTask");
			}
			if (timeout < TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			smethod_2();
			return smethod_6(externalTask, timeout);
		}

		public static Task<bool> ExternalTask(Task externalTask, int millisecondsTimeout)
		{
			if (millisecondsTimeout != -1 && millisecondsTimeout < 0)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout", "Timeout cannot be negative");
			}
			return ExternalTask(externalTask, new TimeSpan(0, 0, 0, 0, millisecondsTimeout));
		}

		private static async Task<ExternalTaskWaitResult<T>> smethod_7<T>(Task<T> task_1, TimeSpan timeSpan_0)
		{
			if (timeSpan_0 == TimeSpan.Zero)
			{
				return task_1.Wait(0) ? ExternalTaskWaitResult<T>.smethod_0(task_1.Result) : ExternalTaskWaitResult<T>.externalTaskWaitResult_0;
			}
			object obj = default(object);
			if (!(timeSpan_0 == Timeout.InfiniteTimeSpan))
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (!task_1.Wait(0))
				{
					Class65 @class = Current.class65_0.GetAwaiter();
					if (!@class.Boolean_1)
					{
						await @class;
						//@class = (Class65)obj;
						//obj = null;
					}
					@class.method_1();
					if (!(stopwatch.Elapsed < timeSpan_0))
					{
						return ExternalTaskWaitResult<T>.externalTaskWaitResult_0;
					}
				}
				return ExternalTaskWaitResult<T>.smethod_0(task_1.Result);
			}
			while (!task_1.Wait(0))
			{
				Class65 class2 = Current.class65_0.GetAwaiter();
				if (!class2.Boolean_1)
				{
					await class2;
					//class2 = (Class65)obj;
					//obj = null;
				}
				class2.method_1();
			}
			return ExternalTaskWaitResult<T>.smethod_0(task_1.Result);
		}

		private static async Task<T> smethod_8<T>(Task<ExternalTaskWaitResult<T>> task_1)
		{
			ExternalTaskWaitResult<T> externalTaskWaitResult = await task_1;
			return externalTaskWaitResult.Result;
		}

		public static Task<T> ExternalTask<T>(Task<T> externalTask)
		{
			Task<ExternalTaskWaitResult<T>> task_ = ExternalTask(externalTask, Timeout.InfiniteTimeSpan);
			return smethod_8(task_);
		}

		public static Task<ExternalTaskWaitResult<T>> ExternalTask<T>(Task<T> externalTask, TimeSpan timeout)
		{
			if (externalTask == null)
			{
				throw new ArgumentNullException("externalTask");
			}
			if (timeout < TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan)
			{
				throw new ArgumentOutOfRangeException("timeout", "Timeout cannot be negative");
			}
			smethod_2();
			return smethod_7(externalTask, timeout);
		}

		public static Task<ExternalTaskWaitResult<T>> ExternalTask<T>(Task<T> externalTask, int millisecondsTimeout)
		{
			if (millisecondsTimeout < 0 && millisecondsTimeout != -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout", "Timeout cannot be negative");
			}
			return ExternalTask(externalTask, new TimeSpan(0, 0, 0, 0, millisecondsTimeout));
		}
	}
}
