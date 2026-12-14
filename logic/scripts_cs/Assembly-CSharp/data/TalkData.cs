namespace data;

public class TalkData : BaseData
{
	public enum TYPE
	{
		CITIZEN = 0,
		CHARACTER = 1
	}

	public int type_ { get; private set; }

	public int humanId_ { get; private set; }

	public string res2_ { get; private set; }

	public int charaSeb_ { get; private set; }

	public string res_ { get; private set; }

	public int jingleId_ { get; private set; }

	public bool viewIntro_ { get; private set; }

	public string word_ { get; private set; }

	public string[] text_ { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public static TalkData GetData(int id)
	{
		return null;
	}
}
