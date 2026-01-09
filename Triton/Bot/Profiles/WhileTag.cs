using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Buddy.Coroutines;

namespace Triton.Bot.Profiles
{
	[ProfileElementName("While")]
	[XmlRoot("While")]
	public class WhileTag : ConditionalProfileGroupElement
	{
		[CompilerGenerated]
		private sealed class Class218
		{
			public ProfileElement profileElement_0;

			internal Task method_0()
			{
				return profileElement_0.ProfileTagLogic();
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class Class219
		{
			public static readonly Class219 Instance9 = new Class219();

			public static Func<ProfileElement, Coroutine> Instance9__17_0;

			internal Coroutine method_0(ProfileElement profileElement_0)
			{
				return new Coroutine((Func<Task>)new Class218
				{
					profileElement_0 = profileElement_0
				}.method_0);
			}
		}

		private bool bool_0;

		[CompilerGenerated]
		private bool bool_1;

		[XmlIgnore]
		public override string Name => "While";

		[XmlIgnore]
		public override string Author => "Bossland GmbH";

		public override string Description => "";

		[XmlIgnore]
		public override string Version => "1.0.0.0";

		[XmlIgnore]
		public override bool IsFinished => bool_0;

		[XmlAttribute("ExitImmediately")]
		public bool ExitImmediately
		{
			[CompilerGenerated]
			get
			{
				return bool_1;
			}
			[CompilerGenerated]
			set
			{
				bool_1 = value;
			}
		}

		public override void Reset()
		{
			base.Reset();
			bool_0 = false;
		}

		public override async Task ProfileTagLogic()
		{
			if (ExitImmediately)
			{
				await method_0();
				bool_0 = true;
				return;
			}
			while (Condition)
			{
				foreach (ProfileElement child in Children)
				{
					child.Reset();
					while (!child.IsFinished)
					{
						await child.ProfileTagLogic();
						await Coroutine.Yield();
					}
				}
				if (Children.Count == 0)
				{
					await Coroutine.Yield();
				}
			}
			bool_0 = true;
		}

		private async Task method_0()
		{
			Coroutine[] array = Children.Select((ProfileElement profileElement_0) => new Coroutine(() => profileElement_0.ProfileTagLogic())).ToArray();
			try
			{
				while (Condition)
				{
					foreach (ProfileElement child in Children)
					{
						child.Reset();
					}
					bool flag = false;
					Coroutine[] array2 = array;
					foreach (Coroutine coroutine in array2)
					{
						if (!coroutine.IsFinished)
						{
							coroutine.Resume();
							flag = true;
						}
					}
					if (!flag)
					{
						break;
					}
				}
			}
			finally
			{
				Coroutine[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Dispose();
				}
			}
		}
	}
}
