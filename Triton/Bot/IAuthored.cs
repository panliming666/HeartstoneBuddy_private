namespace Triton.Bot
{
	public interface IAuthored
	{
		string Name { get; }

		string Author { get; }

		string Description { get; }

		string Version { get; }
	}
}
