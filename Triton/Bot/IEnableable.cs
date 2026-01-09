namespace Triton.Bot
{
	public interface IEnableable
	{
		bool IsEnabled { get; }

		void Enable();

		void Disable();
	}
}
