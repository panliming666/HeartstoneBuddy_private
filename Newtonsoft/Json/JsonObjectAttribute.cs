using System;

namespace Newtonsoft.Json
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		private MemberSerialization memberSerialization_0;

		internal Required? nullable_4;

		public MemberSerialization MemberSerialization
		{
			get
			{
				return memberSerialization_0;
			}
			set
			{
				memberSerialization_0 = value;
			}
		}

		public Required ItemRequired
		{
			get
			{
				return nullable_4 ?? Required.Default;
			}
			set
			{
				nullable_4 = value;
			}
		}

		public JsonObjectAttribute()
		{
		}

		public JsonObjectAttribute(MemberSerialization memberSerialization)
		{
			MemberSerialization = memberSerialization;
		}

		public JsonObjectAttribute(string id)
			: base(id)
		{
		}
	}
}
