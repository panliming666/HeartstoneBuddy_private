using System;
using Buddy.Auth.SR;

namespace ns6
{
	internal class Class47 : IDisposable
	{
		private readonly TimeSpan timeSpan_0;

		private readonly AClient aclient_0;

		public Class47(AClient client, TimeSpan timeout)
		{
			aclient_0 = client;
			timeSpan_0 = client.Endpoint.Binding.SendTimeout;
			client.Endpoint.Binding.SendTimeout = timeout;
		}

		void IDisposable.Dispose()
		{
			aclient_0.Endpoint.Binding.SendTimeout = timeSpan_0;
		}
	}
}
