using data;
using ext.util;
using java.io;
using kairo.unity.util;

namespace game;

public class TownRevitalization : BaseGame, ISerializable
{
	public TownRevitalizationData data_;

	public bool isFind_;

	public bool isNew_;

	public int period_;

	public void Init(TownRevitalizationData data)
	{
	}

	public void Find()
	{
	}

	public bool IsWorking()
	{
		return false;
	}

	public void StartWorking()
	{
	}

	private void _executeHourlyEvent()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void ExecuteHourlyEvent()
	{
	}

	public static bool IsWorkingMax()
	{
		return false;
	}

	public static int GetTownRevitalizationMax()
	{
		return 0;
	}

	public static int GetWorkingNum()
	{
		return 0;
	}

	public static bool IsWorking(EnumData.TownRevitalizationGroup group)
	{
		return false;
	}

	public static TownRevitalization GetWorkTownRevitalization(EnumData.TownRevitalizationGroup group)
	{
		return null;
	}

	public static int GetTownRevitalizationValue(EnumData.TownRevitalizationGroup group)
	{
		return 0;
	}
}
