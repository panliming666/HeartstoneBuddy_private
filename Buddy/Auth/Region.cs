using System.ComponentModel;

namespace Buddy.Auth
{
	public enum Region
	{
		[Description("- Best Latency -")]
		BestLatency,
		Europe,
		[Description("North America")]
		NorthAmerica,
		China,
		[Description("Southeast Asia")]
		SoutheastAsia
	}
}
