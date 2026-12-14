namespace data;

public class NewsData : BaseData
{
	public string title_ { get; private set; }

	public string res_ { get; private set; }

	public int charaSebId_ { get; private set; }

	public string[] text_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
