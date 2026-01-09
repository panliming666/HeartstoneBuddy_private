using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Newtonsoft.Json.Serialization
{
	public class MemoryTraceWriter : ITraceWriter
	{
		private readonly Queue<string> queue_0;

		[CompilerGenerated]
		private TraceLevel traceLevel_0;

		public TraceLevel LevelFilter
		{
			[CompilerGenerated]
			get
			{
				return traceLevel_0;
			}
			[CompilerGenerated]
			set
			{
				traceLevel_0 = value;
			}
		}

		public MemoryTraceWriter()
		{
			LevelFilter = TraceLevel.Verbose;
			queue_0 = new Queue<string>();
		}

		public void Trace(TraceLevel level, string message, Exception ex)
		{
			string item = DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff", CultureInfo.InvariantCulture) + " " + level.ToString("g") + " " + message;
			if (queue_0.Count >= 1000)
			{
				queue_0.Dequeue();
			}
			queue_0.Enqueue(item);
		}

		public IEnumerable<string> GetTraceMessages()
		{
			return queue_0;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in queue_0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(item);
			}
			return stringBuilder.ToString();
		}
	}
}
