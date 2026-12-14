using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.form;
using kairo.unity.util;

namespace game;

public class Medal : BaseGame, ISerializable
{
	public MedalData data_;

	public bool isNew_;

	public bool isReceiveReward_;

	public bool isNotice_;

	public bool isFavorite_;

	public void Init(MedalData data)
	{
	}

	public string GetName()
	{
		return null;
	}

	public bool CheckTerm()
	{
		return false;
	}

	public bool IsPossibleReceiveReward()
	{
		return false;
	}

	public bool IsCondOK()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static int GetValue(MedalData.TYPE medalType)
	{
		return 0;
	}

	public static List<Medal> GetMedalList()
	{
		return null;
	}

	public static int GetCompleteRate()
	{
		return 0;
	}

	public static void GetReward(FormBase form, List<Medal> medalList)
	{
	}
}
