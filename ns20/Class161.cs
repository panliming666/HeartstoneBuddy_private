using System.Dynamic;
using System.Linq.Expressions;

namespace ns20
{
	internal class Class161 : SetMemberBinder
	{
		private readonly SetMemberBinder setMemberBinder_0;

		public Class161(SetMemberBinder innerBinder)
			: base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			setMemberBinder_0 = innerBinder;
		}

		public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = setMemberBinder_0.Bind(target, new DynamicMetaObject[1] { value });
			Class162 @class = new Class162();
			Expression expression = @class.Visit(dynamicMetaObject.Expression);
			return new DynamicMetaObject(expression, dynamicMetaObject.Restrictions);
		}
	}
}
