using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;

namespace game;

public class MapChipBase : BaseGame, ISerializable
{
	public enum DIRECT
	{
		BACK_RIGHT = 0,
		FRONT_RIGHT = 1,
		FRONT_LEFT = 2,
		BACK_LEFT = 3,
		MAX = 4
	}

	public int xi_;

	public int yi_;

	public int width_;

	public int height_;

	public int drawX_;

	public int drawY_;

	public int modelID_;

	public int topModelID_;

	public int decoModelID_;

	public int flip_;

	public int turn_;

	public LocationData.ID location_;

	public string fuki_;

	public int fukiTime_;

	public bool move_;

	public int frame_;

	public static List<int[]> DIRECT_LIST;

	public void Init(int xi, int yi, int width, int height, int drawX, int drawY)
	{
	}

	public virtual void Reset()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void Serialize(OutputStream os)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public virtual int GetDrawY()
	{
		return 0;
	}

	public virtual int GetDrawZ()
	{
		return 0;
	}

	public int GetCenterX()
	{
		return 0;
	}

	public int GetCenterY()
	{
		return 0;
	}

	public T GetModel<T>() where T : BaseData
	{
		return null;
	}

	public ChipModelData GetModel()
	{
		return null;
	}

	public T GetTopModel<T>() where T : BaseData
	{
		return null;
	}

	public ChipModelData GetTopModel()
	{
		return null;
	}

	public void SetModelId(int id)
	{
	}

	public void SetTopModelId(int id)
	{
	}

	private T GetData<T>(int modelId)
	{
		return default;
	}

	private ChipModelData GetData(int modelId)
	{
		return null;
	}

	public int GetDepth<T>(T map) where T : MapBase
	{
		return 0;
	}

	public DIRECT GetDirect()
	{
		return DIRECT.BACK_RIGHT;
	}

	public static DIRECT GetDirect(int flip, int turn)
	{
		return DIRECT.BACK_RIGHT;
	}

	public static int[] GetFlipTurn(DIRECT direct)
	{
		return null;
	}

	public bool isFrontLeft()
	{
		return false;
	}

	public bool isFrontRight()
	{
		return false;
	}

	public bool isBackLeft()
	{
		return false;
	}

	public bool isBackRight()
	{
		return false;
	}

	public bool isBack()
	{
		return false;
	}

	public bool isRight()
	{
		return false;
	}

	public static DIRECT GetReverseDirect(DIRECT direct)
	{
		return DIRECT.BACK_RIGHT;
	}

	public void SetLocation(int location)
	{
	}

	public LocationData.ID GetLocation()
	{
		return (LocationData.ID)0;
	}

	public string GetFuki()
	{
		return null;
	}

	public void SetFuki(string fuki, int fukiTime)
	{
	}

	public void ResetFuki()
	{
	}

	public void DrawFuki(Graphics g, int offX, int offY)
	{
	}
}
