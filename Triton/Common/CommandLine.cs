using System;
using System.Runtime.CompilerServices;

namespace Triton.Common
{
	/// <summary>
	/// 命令行类
	/// <br/>Arguments:命令行参数
	/// </summary>
	public static class CommandLine
	{
		/// <summary>
		/// 命令行参数类
		/// </summary>
		public static Arguments Arguments{get;private set;}

		static CommandLine()
		{
			Arguments = new Arguments(Environment.GetCommandLineArgs());
		}
	}
}
