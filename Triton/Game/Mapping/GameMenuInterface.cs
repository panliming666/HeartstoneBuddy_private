namespace Triton.Game.Mapping
{
	public interface GameMenuInterface
	{
		GameObject GameMenuGetGameObject();

		void GameMenuHide();

		bool GameMenuIsShown();

		void GameMenuShow();

		void GameMenuShowOptionsMenu();
	}
}
