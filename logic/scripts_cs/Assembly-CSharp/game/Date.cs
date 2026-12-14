using java.io;
using kairo.unity.util;

namespace game;

public class Date : BaseGame, ISerializable
{
	public int year_;

	public int month_;

	public int hour_;

	public int time_;

	public bool isHoliday_;

	public const int YEAR_MAX = 999;

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static Date GetCurrentDate()
	{
		return null;
	}
}
