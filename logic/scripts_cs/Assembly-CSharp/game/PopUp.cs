using data;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;

namespace game;

public class PopUp : BaseGame, ISerializable
{
	public PopUpData data_;

	public CitizenData[] citizenDataList_;

	public CitizenData.AGE[] citizenAgeList_;

	public bool isHideCitizen_;

	public bool viewLockIcon_;

	public HobbyData hobbyData_;

	public int x_;

	public int y_;

	public int startY_;

	public int wait_;

	public string arg_;

	public bool delete_;

	public int render_;

	public const int SHOW_NUM = 3;

	public const int ADD_Y_SPEED = 4;

	public const int WAIT = 90;

	public void Init(PopUpData data, int startY, string arg, Citizen[] citizenList, bool isHideCitizen, bool viewLockIcon)
	{
	}

	public void Draw(Graphics g, int x, int y, bool debug = false)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static int GetHeight()
	{
		return 0;
	}

	public static int GetWidth()
	{
		return 0;
	}

	public static void Add(PopUpData.ID popUpDataId, string arg = "", Citizen[] citizenList = null, bool isHideCitizen = false, bool viewLockIcon = false)
	{
	}

	public static void UpdatePopUp()
	{
	}

	public static void DrawPopUp(Graphics g, int x, int y)
	{
	}
}
