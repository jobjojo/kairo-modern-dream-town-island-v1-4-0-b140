using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Report : BaseGame, ISerializable
{
	public int value_;

	public int month_;

	public WeatherData weatherData_;

	public const int MAX = 12;

	public void Init(int value, int month, WeatherData weatherData)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
