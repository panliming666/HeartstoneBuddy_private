namespace Triton.Common
{
	public class ViewModelBase<T> : NotificationObject where T : ViewModelBase<T>, new()
	{
		private static readonly T gparam_0 = new T();

		public static T Instance => gparam_0;
	}
}
