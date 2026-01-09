using System.Windows.Controls;
using Triton.Common;

namespace Triton.Bot
{
	public interface IConfigurable
	{
		UserControl Control { get; }

		JsonSettings Settings { get; }
	}
}
