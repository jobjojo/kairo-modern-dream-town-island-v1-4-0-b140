namespace data;

public class ContestData : BaseData
{
	public enum TYPE
	{
		RUN = 0,
		BEAUTY = 1,
		QUIZ = 2
	}

	public string name_ { get; private set; }

	public int hobbyId_ { get; private set; }

	public int costPointId_ { get; private set; }

	public int costPointValue_ { get; private set; }

	public int citizenLevelId_ { get; private set; }

	public int[] paramList_ { get; private set; }

	public int[][] execScript_ { get; private set; }

	public int[][] execScriptFailed_ { get; private set; }

	public int[] addParamMaxList_ { get; private set; }

	public int trophyDataId_ { get; private set; }

	public string intro_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
