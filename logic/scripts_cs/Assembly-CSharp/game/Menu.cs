using System.Collections.Generic;
using kairo.unity.form;

namespace game;

public class Menu : BaseGame
{
	public delegate FormBase method();

	public enum FLAG
	{
		NONE = -1,
		STOCK_PRICE = 0,
		TOWN_REVITALIZATION = 1,
		SHOP = 2,
		DUMMY = 3,
		MISSION = 4,
		OWNER_LIST = 5,
		RETIRE_LIST = 6,
		HIGH_SCORE = 7,
		TOWN_RANK = 8,
		REBUILDING_LIST = 9,
		CITIZEN_REQUEST_LIST = 10,
		MAX = 11
	}

	public enum TYPE
	{
		NONE = -1,
		SAVE = 0,
		KAIROPARK = 1,
		SETTINGS = 2,
		MANUAL = 3,
		HIGH_SCORE = 4,
		TERMINATE_GAME = 5,
		BUILD = 6,
		CITIZEN_LIST = 7,
		BUILDING_LIST = 8,
		TOWN_INFO = 9,
		DUMMY = 10,
		TOWN_REVITALIZATION = 11,
		SHOP = 12,
		STOCK_PRICE = 13,
		TOWN_RANK = 14,
		ITEM_LIST = 15,
		MISSION = 16,
		OWNER_LIST = 17,
		RETIRE_LIST = 18,
		MEDAL = 19,
		TOURIST_INFO = 20,
		PRECITIZEN_BOOK = 21,
		REBUILDING_LIST = 22,
		MATCHING_LIST = 23,
		CITIZEN_REQUEST_LIST = 24
	}

	public class Item
	{
		public TYPE type_;

		public string name_;

		public FLAG flag_;

		public method method_;
	}

	public static List<Item> LIST;

	private Menu()
	{
	}

	public static void Init()
	{
	}

	public static bool IsView(Item item)
	{
		return false;
	}

	public static FormBase Execute(TYPE type)
	{
		return null;
	}

	public static void AllUnlock()
	{
	}

	public static void Unlock(FLAG menu)
	{
	}

	public static bool IsUnlock(FLAG menu)
	{
		return false;
	}

	public static void DeleteNew(TYPE type)
	{
	}

	public static bool IsNew(TYPE type)
	{
		return false;
	}

	public static List<Item> GetNewList()
	{
		return null;
	}

	public static FormBase OpenKairoPark()
	{
		return null;
	}

	private static FormBase Terminate()
	{
		return null;
	}

	private static FormBase GetRankUpForm()
	{
		return null;
	}
}
