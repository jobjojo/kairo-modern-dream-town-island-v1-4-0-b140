using ext.util;
using game;

namespace data;

public class ProposeMotionData : BaseData
{
	public enum ID
	{
		NONE = -1,
		DEFAULT = 0
	}

	public int motionDataId_ { get; private set; }

	public string name_ { get; private set; }

	public string fukidashi_ { get; private set; }

	public string[] answerFukidashi_ { get; private set; }

	public int costPointId_ { get; private set; }

	public int costPointValue_ { get; private set; }

	public int successRate_ { get; private set; }

	public EnumData.PersonalityGroup group_ { get; private set; }

	public int groupRate_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public int GetPersonalityRate(Citizen citizen)
	{
		return 0;
	}
}
