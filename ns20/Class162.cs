using System.Linq.Expressions;

namespace ns20
{
	internal class Class162 : ExpressionVisitor
	{
		internal static readonly object object_0 = new object();

		protected override Expression VisitConditional(ConditionalExpression node)
		{
			if (node.IfFalse.NodeType == ExpressionType.Throw)
			{
				return Expression.Condition(node.Test, node.IfTrue, Expression.Constant(object_0));
			}
			return base.VisitConditional(node);
		}
	}
}
