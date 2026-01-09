namespace Triton.Bot
{
	public interface IRunnable
	{
		void Start();

		void Tick();

		void Stop();
	}
}
