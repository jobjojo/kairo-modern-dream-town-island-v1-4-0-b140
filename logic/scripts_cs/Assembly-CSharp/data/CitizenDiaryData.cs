namespace data;

public class CitizenDiaryData : BaseData
{
	public enum ID
	{
		WORK = 0,
		OUT = 1,
		VISIT = 2,
		RECRUIT = 3,
		COMMUNICATION = 4,
		PROPOSE = 5,
		PROPOSED = 6,
		WEDDING = 7,
		NEW_FRIEND = 8,
		NEW_BABY = 9,
		POST_LETTER = 10,
		RCV_LETTER = 11,
		PHONE = 12,
		FIRST_VISIT = 13,
		GET_PET = 14
	}

	public string text_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
