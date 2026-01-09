using System.Threading.Tasks;

namespace Triton.Bot
{
	public interface ILogic
	{
		Task<bool> Logic(string type, params dynamic[] param);

		object Execute(string name, params dynamic[] param);
	}
}
