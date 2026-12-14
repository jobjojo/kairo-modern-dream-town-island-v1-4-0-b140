using System.Collections.Generic;

namespace data;

public class MotionData : BaseData
{
	public enum ID
	{
		NONE = -1,
		WALK = 0,
		WALK_BRING = 1,
		WAIT = 2,
		WAIT_BRING = 3,
		SLEEP = 4,
		BABY = 5,
		TOURIST_WALK = 6,
		TOURIST_WAIT = 7,
		HAPPY = 8,
		GET_MONEY = 9,
		BORN = 10,
		EAT = 11,
		GET_PET = 12,
		SIT_DOWN_2 = 13,
		LOVE = 14,
		NEW_FRIEND = 15,
		FEELING_DOWN = 16,
		FIRST_VISIT = 17,
		DISAPPEAR = 18,
		HANDS_UP = 19,
		SICK = 20,
		PHONE_CALLING = 21,
		RUN = 22,
		SPRAWL = 23,
		READ_LETTER = 24,
		JERSEY_WAIT = 25,
		RESEARCH = 26,
		UMBRELLA_WALK = 27
	}

	public enum MOTION_ID
	{
		SHADOW = 0,
		BODY = 1,
		ARM = 2,
		HEAD = 3
	}

	public enum DIR
	{
		WAY_2 = 0,
		WAY_4 = 1
	}

	public string res_ { get; private set; }

	public int childSeb_ { get; private set; }

	public int adultSeb_ { get; private set; }

	public int agedSeb_ { get; private set; }

	public int[] manImgIdList_ { get; private set; }

	public int[] womanImgIdList_ { get; private set; }

	public int replaceLayer_ { get; private set; }

	public int replaceProductDataId_ { get; private set; }

	public int dir_ { get; private set; }

	public int[] layer_ { get; private set; }

	public int refLayer_ { get; private set; }

	public int refLayerAura_ { get; private set; }

	public bool isRoop_ { get; private set; }

	public bool isHouseMotion_ { get; private set; }

	public bool isParkMotion_ { get; private set; }

	public int fukidashiId_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public static MotionData GetData(ID id)
	{
		return null;
	}

	public static MotionData GetData(int id)
	{
		return null;
	}

	public int GetImdId(int layer, CitizenData.GENDER gender)
	{
		return 0;
	}

	public bool IsDir(DIR dir)
	{
		return false;
	}

	public int GetSebId(CitizenData.AGE age = CitizenData.AGE.ADULT)
	{
		return 0;
	}

	public static int GetMaxFrame(ID id, CitizenData.AGE age = CitizenData.AGE.ADULT)
	{
		return 0;
	}

	public static List<ID> GetHouseMotion()
	{
		return null;
	}

	public static List<ID> GetParkMotion()
	{
		return null;
	}

	public bool HasFukidashi()
	{
		return false;
	}
}
