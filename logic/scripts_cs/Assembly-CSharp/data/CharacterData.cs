namespace data;

public class CharacterData : BaseData
{
	public enum ID
	{
		HISYO = 0,
		PUMPKIN = 1
	}

	public string name_ { get; private set; }

	public string res_ { get; private set; }

	public int imgId_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}
}
