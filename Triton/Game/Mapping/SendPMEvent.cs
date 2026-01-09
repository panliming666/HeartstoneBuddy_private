using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SendPMEvent")]
	public class SendPMEvent : MonoBehaviour
	{
		public string eventName => method_4("eventName");

		public SendPMEvent(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SendPMEvent(IntPtr address)
			: this(address, "SendPMEvent")
		{
		}

		public void SendEvent()
		{
			method_8("SendEvent");
		}
	}
}
