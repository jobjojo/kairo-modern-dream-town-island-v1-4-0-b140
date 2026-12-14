using ext.util;

namespace data;

public class TownRevitalizationData : BaseData
{
	public string name_ { get; private set; }

	public EnumData.TownRevitalizationGroup group_ { get; private set; }

	public int value_ { get; private set; }

	public int period_ { get; private set; }

	public bool isFind_ { get; private set; }

	public int cost_ { get; private set; }

	public string startText_ { get; private set; }

	public string intro_ { get; private set; }

	public string startTalk_ { get; private set; }

	public string res_ { get; private set; }

	public int sebId_ { get; private set; }

	public string res2_ { get; private set; }

	public int[] headImgIdList_ { get; private set; }

	public int[] armImgIdList_ { get; private set; }

	public int[] bodyImgIdList_ { get; private set; }

	public int[] wHeadImgIdList_ { get; private set; }

	public int[] wArmImgIdList_ { get; private set; }

	public int[] wBodyImgIdList_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
