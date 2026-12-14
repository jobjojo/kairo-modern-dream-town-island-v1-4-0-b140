using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;

namespace game;

public class Owner : BaseGame, ISerializable
{
	public class StockPrice : BaseGame, ISerializable
	{
		public class Dividend : BaseGame, ISerializable
		{
			public int season_;

			public int haveStockNum_;

			public int money_;

			public void Init(int season, int haveStockNum, int money)
			{
			}

			public void Serialize(OutputStream os)
			{
			}

			public void Deserialize(InputStream stream)
			{
			}
		}

		public class StockPriceHistory : BaseGame, ISerializable
		{
			public enum TYPE
			{
				BUY = 0,
				SELL = 1,
				DIVIDED = 2
			}

			public int price_;

			public int num_;

			public TYPE type_;

			public void Init(TYPE type, int price, int num)
			{
			}

			public void Serialize(OutputStream os)
			{
			}

			public void Deserialize(InputStream stream)
			{
			}
		}

		public OwnerData data_;

		public int baseStockPriceMin_;

		public int baseStockPriceMax_;

		public int baseStockPrice_;

		public int haveStockNum_;

		public int haveStockMax_;

		public int stockAverage_;

		public List<int> monthlyStockPriceList_;

		public List<int> newMonthlyStockPriceList_;

		public const int MONTHLY_STOCK_PRICE_LIST_MAX = 1;

		public bool isStockPriceChargeBonus_;

		public int totalStockPriceProfit_;

		public List<Dividend> dividendList_;

		public List<StockPriceHistory> stockPriceHistoryList_;

		public const int STOCK_PRICE_HISTORY_MAX = 30;

		public int haveStockBest_;

		public void Init(OwnerData data)
		{
		}

		public void InitStockPriceChargeBonus()
		{
		}

		public void InitBaseStockPrice(int partnership)
		{
		}

		public void InitNewMonthlyStockPriceList()
		{
		}

		public List<int> GetNewStockPriceList()
		{
			return null;
		}

		public void AddBaseStockPrice(int price)
		{
		}

		public void _executeMonthlyEvent()
		{
		}

		public int GetHaveNumLimit()
		{
			return 0;
		}

		public void _executeYearlyEvent()
		{
		}

		public void UpdateMonthlyStockPriceList()
		{
		}

		public int GetLastMonthlyStockPrice()
		{
			return 0;
		}

		public int GetMonthlyStockPrice()
		{
			return 0;
		}

		public int GetHaveStockPrice()
		{
			return 0;
		}

		public void AddHaveStockNum(int val)
		{
		}

		public int GetStockPriceChargeRate()
		{
			return 0;
		}

		public int GetStockPriceChargeBonusRate()
		{
			return 0;
		}

		public int GetHaveStockNumRate()
		{
			return 0;
		}

		public int GetMonthlyDividend(int haveStockNum)
		{
			return 0;
		}

		public int GetHaveStockMax()
		{
			return 0;
		}

		public void AddStockPriceHistory(StockPriceHistory.TYPE type, int price, int num)
		{
		}

		public void AddTotalStockPriceProfit(int value)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public OwnerData data_;

	public bool isFind_;

	public StockPrice stockPrice_;

	public int partnership_;

	public int monthlySales_;

	public int dealCount_;

	public int dealSatisfaction_;

	public bool isNew_;

	public void Init(OwnerData data)
	{
	}

	public void _update()
	{
	}

	public void _executeDailyEvent()
	{
	}

	public void _executeMonthlyEvent()
	{
	}

	public void _executeYearlyEvent()
	{
	}

	public ChipModel GetChipModel()
	{
		return null;
	}

	public int GetImgId()
	{
		return 0;
	}

	public void Find()
	{
	}

	public OwnerPartnershipData GetPartnershipData()
	{
		return null;
	}

	public void AddPartnership(int value)
	{
	}

	public bool IsPartnershipMax()
	{
		return false;
	}

	public int GetPartnershipMax()
	{
		return 0;
	}

	public void AddSales(int price)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void Update()
	{
	}

	public static void DrawStockPriceChart(Graphics g, float x, float y, float w, float h, List<int> stockPriceList, int baseStockPriceMin, int baseStockPriceMax, int average)
	{
	}

	public static void ExecuteFrameEvent()
	{
	}

	public static void ExecuteDailyEvent()
	{
	}

	public static void ExecuteMonthlyEvent()
	{
	}

	public static void ExecuteYearlyEvent()
	{
	}

	public static void AddDividend()
	{
	}

	public static int GetTotalStockPriceProfit()
	{
		return 0;
	}
}
