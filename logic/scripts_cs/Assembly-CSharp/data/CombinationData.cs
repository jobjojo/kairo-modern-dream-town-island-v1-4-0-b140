using ext.util;

namespace data;

public class CombinationData : BaseData
{
	public EnumData.Group group_ { get; private set; }

	public string fukidashiText_ { get; private set; }

	public int value_ { get; private set; }

	public int[] values_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
