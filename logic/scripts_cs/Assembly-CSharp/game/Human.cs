using System.Collections.Generic;
using data;
using kairo.unity.ui;

namespace game;

public class Human : Creature
{
	public enum ICON
	{
		NONE = -1,
		NO_MONEY = 0,
		BORING = 1,
		NO_JOB = 2,
		BAD_CONDITION = 3,
		PROPOSE = 4,
		TIRED = 5,
		INFORM = 6,
		MAX = 7
	}

	public CitizenData.TYPE type_;

	public CitizenData.CATEGORY category_;

	public CitizenData.AGE age_;

	public MotionData motionData_;

	public const int HEIGHT = 45;

	public const int WIDTH = 36;

	public ICON icon_;

	public List<ProductData> productDataList_;

	public ProductData motionProduct_;

	public int salary_;

	public bool hasBabyCar_;

	public bool hasLetter_;

	public bool isNotFound_;

	public bool hasUmbrella_;

	public void Init(int id, CitizenData.TYPE type = CitizenData.TYPE.TOURIST, CitizenData.CATEGORY category = CitizenData.CATEGORY.NONE, CitizenData.AGE age = CitizenData.AGE.ADULT)
	{
	}

	public void Reset()
	{
	}

	public override void Update()
	{
	}

	public static void DrawStuff(Graphics g, float x, float y, CitizenData.TYPE type, MotionData motionData, CitizenData.AGE age, int dir, int frame, List<ProductData> productDataList, int salary, bool hasBabyCar, bool hasLetter)
	{
	}

	public override void Draw(Graphics g, float x, float y)
	{
	}

	public static void Draw(Graphics g, float x, float y, int citizenDataId, CitizenData.AGE age)
	{
	}

	public static void Draw(Graphics g, float x, float y, int citizenDataId, int dir, MotionData motionData, CitizenData.AGE age, int frame, ProductData productData, bool notFound, TownRevitalization townRevitalization)
	{
	}

	public static void DrawVehicle(Graphics g, float x, float y, ProductData productData, CitizenData citizenData, CitizenData.AGE age, int dir, int frame, int scale)
	{
	}

	public static Seb GetMotionSeb(MotionData motionData, CitizenData.AGE age, int dir)
	{
		return null;
	}

	public static int GetMotionSebId(MotionData motionData, CitizenData.AGE age, int dir)
	{
		return 0;
	}

	public static void DrawHead(Graphics g, float x, float y, int citizenDataId, CitizenData.AGE age)
	{
	}

	public static void DrawHead(Graphics g, float x, float y, int headImgId)
	{
	}

	public static void DrawMotion(Graphics g, MotionData motionData, CitizenData.GENDER gender, int dir, float x, float y, int frame, int layer, CitizenData.AGE age = CitizenData.AGE.ADULT)
	{
	}

	public CitizenData GetData()
	{
		return null;
	}

	public void StartMotionWait()
	{
	}

	public void StartMotionWalk()
	{
	}

	public void StartMotion(MotionData.ID motionDataId, int wait = 0)
	{
	}

	public bool IsMotion(MotionData.ID motionId)
	{
		return false;
	}

	public static bool IsBringMotion(MotionData motionData)
	{
		return false;
	}

	public bool IsHouseMotion()
	{
		return false;
	}

	public virtual int GetHeight()
	{
		return 0;
	}

	public void ResetIcon()
	{
	}

	public void SetIcon(ICON icon)
	{
	}

	public void DrawIcon(Graphics g, int offX, int offY)
	{
	}
}
