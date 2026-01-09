using System;
using ns20;

namespace Newtonsoft.Json.Schema
{
	public class ValidationEventArgs : EventArgs
	{
		private readonly JsonSchemaException jsonSchemaException_0;

		public JsonSchemaException Exception => jsonSchemaException_0;

		public string Path => jsonSchemaException_0.Path;

		public string Message => jsonSchemaException_0.Message;

		internal ValidationEventArgs(JsonSchemaException ex)
		{
			Class204.smethod_2(ex, "ex");
			jsonSchemaException_0 = ex;
		}
	}
}
