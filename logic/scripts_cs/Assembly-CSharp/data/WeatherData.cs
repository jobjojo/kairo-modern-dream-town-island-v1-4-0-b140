namespace data;

public class WeatherData : BaseData
{
	public enum ID
	{
		SUNNY = 0,
		CLOUD = 1,
		RAINY = 2,
		SNOW = 3,
		MAX = 4
	}

	public int goOutRate_ { get; private set; }

	public int touristGoOutRate_ { get; private set; }

	public int[] useProductRate_ { get; private set; }

	public int saleRate_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
