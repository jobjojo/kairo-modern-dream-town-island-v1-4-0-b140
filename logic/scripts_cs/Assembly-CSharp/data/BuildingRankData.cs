namespace data;

public class BuildingRankData : BaseData
{
	public int levelDataId_ { get; private set; }

	public int expMax_ { get; private set; }

	public int[] addBonusList_ { get; private set; }

	public int[] value_ { get; private set; }

	public int rentPriceRate_ { get; private set; }

	public int cost_ { get; private set; }

	public int addVisitPrice_ { get; private set; }

	public int addSalary_ { get; private set; }

	public int addVisitEffectRate_ { get; private set; }

	public int addExpCondParamValue_ { get; private set; }

	public int buildingTargetReward_ { get; private set; }

	public int workCond_ { get; private set; }

	public int recruitPointId_ { get; private set; }

	public int recruitPoint_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
