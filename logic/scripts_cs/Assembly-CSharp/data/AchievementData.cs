namespace data;

public class AchievementData : BaseData
{
	public enum ID
	{
		BUILDING = 0,
		CITIZEN = 1,
		TOWN_MEETING = 2,
		OWNER = 3,
		AREA = 4,
		MEDAL = 5,
		CITIZEN_GENERATION = 6
	}

	public string name_ { get; private set; }

	public int value_ { get; private set; }

	public string intro_ { get; private set; }

	public string GetIntro()
	{
		return null;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
