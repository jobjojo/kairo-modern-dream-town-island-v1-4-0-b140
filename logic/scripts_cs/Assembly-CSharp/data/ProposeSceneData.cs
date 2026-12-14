namespace data;

public class ProposeSceneData : BaseData
{
	public enum TYPE
	{
		DIRECT = 0,
		SNS = 1
	}

	public string name_ { get; private set; }

	public int type_ { get; private set; }

	public string res_ { get; private set; }

	public int imgId_ { get; private set; }

	public int cost_ { get; private set; }

	public int successRate_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
