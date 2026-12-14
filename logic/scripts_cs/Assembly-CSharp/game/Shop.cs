using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Shop : BaseGame, ISerializable
{
	public ShopData data_;

	public int stockNum_;

	public bool isNew_;

	public void Init(ShopData data)
	{
	}

	public bool IsSoldOut()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static List<Shop> GetShopList()
	{
		return null;
	}

	public static void ExecuteDailyEvent()
	{
	}

	public static void InitShopList()
	{
	}
}
