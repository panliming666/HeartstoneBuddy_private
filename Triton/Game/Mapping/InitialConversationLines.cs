using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("InitialConversationLines")]
	public class InitialConversationLines : MonoClass
	{
		public static List<string> BRM_INITIAL_CONVO_LINES => MonoClass.smethod_7<Class249>(TritonHs.MainAssemblyPath, "", "InitialConversationLines", "BRM_INITIAL_CONVO_LINES")?.method_25();

		public static List<string> LOE_INITIAL_CONVO_LINES => MonoClass.smethod_7<Class249>(TritonHs.MainAssemblyPath, "", "InitialConversationLines", "LOE_INITIAL_CONVO_LINES")?.method_25();

		public static List<string> KARA_INITIAL_CONVO_LINES => MonoClass.smethod_7<Class249>(TritonHs.MainAssemblyPath, "", "InitialConversationLines", "KARA_INITIAL_CONVO_LINES")?.method_25();

		public static List<string> ICC_INITIAL_CONVO_LINES => MonoClass.smethod_7<Class249>(TritonHs.MainAssemblyPath, "", "InitialConversationLines", "ICC_INITIAL_CONVO_LINES")?.method_25();

		public InitialConversationLines(IntPtr address, string className)
			: base(address, className)
		{
		}

		public InitialConversationLines(IntPtr address)
			: this(address, "InitialConversationLines")
		{
		}
	}
}
