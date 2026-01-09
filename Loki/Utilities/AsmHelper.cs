namespace Loki.Utilities
{
	public static class AsmHelper
	{
		public unsafe static int GetFloatInt(float val)
		{
			return *(int*)(&val);
		}

		public unsafe static uint GetFloatUInt(float val)
		{
			return *(uint*)(&val);
		}
	}
}
