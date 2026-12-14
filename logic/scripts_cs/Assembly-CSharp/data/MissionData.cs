namespace data;

public class MissionData : BaseData
{
	public enum TYPE
	{
		OTHER = 0,
		DEAL = 1,
		WIDEN_AREA = 2,
		INVITE = 3
	}

	public enum HUMAN_TYPE
	{
		CITIZEN = 0,
		CHARACTER = 1
	}

	public string name_ { get; private set; }

	public string arg_ { get; private set; }

	public int type_ { get; private set; }

	public int tab_ { get; private set; }

	public int weight_ { get; private set; }

	public int humanType_ { get; private set; }

	public int humanDataId_ { get; private set; }

	public int costType_ { get; private set; }

	public int cost_ { get; private set; }

	public int period_ { get; private set; }

	public bool isUnlimited_ { get; private set; }

	public int rebootTime_ { get; private set; }

	public bool isFind_ { get; private set; }

	public bool isDummy_ { get; private set; }

	public bool isCheck_ { get; private set; }

	public int[][] termScript_ { get; private set; }

	public int[][] viewTermScript_ { get; private set; }

	public int[][] findExecScript_ { get; private set; }

	public int[][] execScript_ { get; private set; }

	public int[][] startExecScript_ { get; private set; }

	public int[][] compExecScript_ { get; private set; }

	public bool isPushCompleteForm_ { get; private set; }

	public string intro_ { get; private set; }

	public string word_ { get; private set; }

	public int chipModelId_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public bool IsType(TYPE type)
	{
		return false;
	}
}
