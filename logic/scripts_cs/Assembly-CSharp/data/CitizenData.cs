using System.Collections.Generic;

namespace data;

public class CitizenData : BaseData
{
	public enum TYPE
	{
		CITIZEN = 0,
		TOURIST = 1,
		OTHER = 2,
		MAX = 3
	}

	public enum CATEGORY
	{
		NONE = -1,
		PRE_CITIZEN = 0,
		INVITE = 1,
		DEBUG = 2
	}

	public enum GENDER
	{
		MAN = 0,
		WOMAN = 1
	}

	public enum IMG_ID_PARTS
	{
		HEAD = 0,
		BODY = 1,
		ARM = 2
	}

	public enum AGE
	{
		BABY = 0,
		CHILD = 1,
		ADULT = 2,
		AGED = 3,
		MAX = 4
	}

	public enum LIVING_COND
	{
		LAND_PRICE = 0,
		COMFORTABLE_LIVING = 1
	}

	public static string[] GENDER_TEXT;

	public static string[] AGE_TEXT;

	public static List<List<CitizenData>> typeDataList_;

	public int type_ { get; private set; }

	public int number_ { get; private set; }

	public string[] name_ { get; private set; }

	public int gender_ { get; private set; }

	public int babyPeriod_ { get; private set; }

	public int childPeriod_ { get; private set; }

	public string res_ { get; private set; }

	public int[] childImgId_ { get; private set; }

	public int adultPeriod_ { get; private set; }

	public string res2_ { get; private set; }

	public int[] adultImgId_ { get; private set; }

	public int agedPeriod_ { get; private set; }

	public string res3_ { get; private set; }

	public int[] agedImgId_ { get; private set; }

	public int[] headAddPos_ { get; private set; }

	public int ciizenLevel_ { get; private set; }

	public int mapId_ { get; private set; }

	public int[][] termScript_ { get; private set; }

	public int[][] execScript_ { get; private set; }

	public int[][] execScript2_ { get; private set; }

	public int inviteRange_ { get; private set; }

	public int jdgModelClassfication_ { get; private set; }

	public int satisfactionMax_ { get; private set; }

	public int[] jdgValue_ { get; private set; }

	public int livingBonus_ { get; private set; }

	public bool isFind_ { get; private set; }

	public bool isLoop_ { get; private set; }

	public bool isUnique_ { get; private set; }

	public bool isSpecial_ { get; private set; }

	public string[] newCitizenTalk_ { get; private set; }

	public string[] proposeTalk_ { get; private set; }

	public string inviteTalk_ { get; private set; }

	public string[] inviteFinishTalk_ { get; private set; }

	public override void NewGame()
	{
	}

	public static CitizenData GetData(int id)
	{
		return null;
	}

	public bool HasDefaultName()
	{
		return false;
	}

	public bool IsType(TYPE type)
	{
		return false;
	}

	public bool IsGender(GENDER gender)
	{
		return false;
	}

	public GENDER GetGender()
	{
		return GENDER.MAN;
	}

	public int GetImgId(IMG_ID_PARTS parts, AGE age = AGE.ADULT)
	{
		return 0;
	}

	public int GetAgePeriod(AGE age)
	{
		return 0;
	}

	public static bool IsPossibleWork(AGE age)
	{
		return false;
	}

	public static bool IsPossibleUseItem(AGE age)
	{
		return false;
	}

	public CitizenLevelData GetDefalutLevelData()
	{
		return null;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
