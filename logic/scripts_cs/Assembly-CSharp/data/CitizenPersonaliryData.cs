using ext.util;

namespace data;

public class CitizenPersonaliryData : BaseData
{
	public string name_ { get; private set; }

	public EnumData.PersonalityGroup group_ { get; private set; }

	public int conditionMax_ { get; private set; }

	public int[] getParamRateList_ { get; private set; }

	public int[] addParamList_ { get; private set; }

	public int[] recruitAddSuccessRateList_ { get; private set; }

	public int friendshipBaseAddValue_ { get; private set; }

	public int tiredStayHomeRate_ { get; private set; }

	public int wakeUpTime_ { get; private set; }

	public int bedtime_ { get; private set; }

	public int[] proposeMotionList_ { get; private set; }

	public int[] ownerDealBonusRatioList_ { get; private set; }

	public string greeting_ { get; private set; }

	public string phrase_ { get; private set; }

	public string startGameFukidashi_ { get; private set; }

	public string movingFukidashi_ { get; private set; }

	public string[] houseFukidashiList_ { get; private set; }

	public static CitizenPersonaliryData GetRandData()
	{
		return null;
	}

	public string GetHouseFukidashi()
	{
		return null;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
