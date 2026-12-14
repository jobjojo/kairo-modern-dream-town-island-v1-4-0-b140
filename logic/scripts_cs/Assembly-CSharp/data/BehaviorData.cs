namespace data;

public class BehaviorData : BaseData
{
	public enum ID
	{
		WAIT = 0,
		ENTER = 1,
		MOVE = 2,
		MOTION = 3,
		BOW = 4,
		DEFAULT_FUKIDASHI = 5,
		PAY = 6,
		DEFAULT_MOTION = 7,
		SET_POS = 8,
		DIRECT = 9,
		VIEW = 10,
		HIDE = 11,
		GO_IN_DOORS = 12,
		GO_OUT_DOORS = 13,
		WALK = 14,
		FUKIDASHI = 15,
		LODGING = 16
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
