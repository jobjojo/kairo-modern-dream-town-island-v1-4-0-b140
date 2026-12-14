using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using ext.util;
using form;
using java.io;
using kairo.unity.form;
using kairo.unity.type;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class Map : MapBase, ISerializable
{
	public enum MODEL_TYPE
	{
		LOW = 0,
		TOP = 1
	}

	public class BuildingBase : BaseGame
	{
		[NonSerialized]
		public ChipModel chipModel_;

		public bool delete_;

		public POS pos_;

		public string name_;

		public ChipModelData baseModelData_;

		public ChipModelData modelData_;

		public List<QueueBonus> queueBonus_;

		public List<EffectPopUp> effectPopUpList_;

		public int period_;

		public int periodMax_;

		public const int PERIOD_MAX = 999;

		public int vacantPeriod_;

		public int vacantPeriodMax_;

		public int frame_;

		public bool isPopUp_;

		public int[] bonusValue_;

		public int[] addBonusValue_;

		public bool isBonusUpdate_;

		public bool hasCombination_;

		public int rebuildingFrame_;

		public const int REBUILDIG_FRAME_MAX = 120;

		public bool viewMatchingEffect_;

		public int matchingEffectFrame_;

		public static int MATCHING_FRAME_MAX;

		public int salesPopUpFrame_;

		public bool isPossibleRebuilding_;

		public int rebuildingCheckFrame_;

		public const int REBUILDING_CHECK_FRAME_MAX = 5;

		public int informRebuildMark_;

		public int informRebuildMarkFrame_;

		public const int INFORM_REBUILD_MARK_FRAME_MAX = 240;

		public int viewCloseFrame_;

		public const int VIEW_CLOSE_FRAME_MAX = 60;

		public virtual void Init(POS pos, ChipModelData modelData, Map map, int index)
		{
		}

		public virtual void Reset(POS pos)
		{
		}

		public void Update()
		{
		}

		public void Update2()
		{
		}

		public void _executeTimeZoneEvent()
		{
		}

		public void _executeDailyEvent()
		{
		}

		public ChipModel GetChipModel()
		{
			return null;
		}

		public int GetCost()
		{
			return 0;
		}

		public string GetName()
		{
			return null;
		}

		public string GetBaseName()
		{
			return null;
		}

		public bool CheckLot(int xi, int yi)
		{
			return false;
		}

		public Rect GetLot()
		{
			return default;
		}

		public Rect GetLot(POS pos)
		{
			return default;
		}

		public void AddViewEffPopup(EffectPopUp.TYPE type, string text, List<int> value, int addWait, bool isMax, MapChip.EFFECT effect)
		{
		}

		public void UpdateEffectPopup(Map map)
		{
		}

		public void DrawEffectPopUPList(Graphics g, float x, float y)
		{
		}

		public void AddQueueBonus(AreaBonusData.TYPE bonusType, int addValue, bool hasGoodCombination)
		{
		}

		public bool CheckLotBonus(Map map, int x, int y, int modelSize)
		{
			return false;
		}

		public bool IsReceiveBonus()
		{
			return false;
		}

		public bool HasBonus(AreaBonusData.TYPE bonusType)
		{
			return false;
		}

		public bool IsBonusMax(AreaBonusData.TYPE bonusType)
		{
			return false;
		}

		public int GetBonus(AreaBonusData.TYPE bonusType)
		{
			return 0;
		}

		public int GetBonusMax(AreaBonusData.TYPE bonusType)
		{
			return 0;
		}

		public BuildingRankData GetRankData()
		{
			return null;
		}

		public bool HasRank()
		{
			return false;
		}

		public int GetRank()
		{
			return 0;
		}

		public void ResetPeriod()
		{
		}

		public void StartFocus()
		{
		}
	}

	public class Building : BuildingBase, ISerializable
	{
		public struct TargetResult(int targetIndex, BuildingTargetData targetData, BuildingTargetResultData resultData)
		{
			public readonly int TargetIndex = 0;

			public readonly BuildingTargetData TargetData = null;

			public readonly BuildingTargetResultData ResultData = null;
		}

		public List<Citizen> citizenList_;

		public List<string> stayCitizenIdList_;

		public List<Queue> exitQueueList_;

		public Queue queue_;

		public int babyPeriod_;

		public Pet pet_;

		public List<Citizen[]> preCitizenList_;

		public List<string> preCitizenHistoryList_;

		public List<Citizen.Letter> letterList_;

		[NonSerialized]
		public int citizenMoney_;

		public int harvestPeriod_;

		public int harvestFrame_;

		public const int HARVEST_FRAME_MAX = 90;

		public int treeAge_;

		public bool hasTreeAgeEffect_;

		public List<string> workerList_;

		public List<Queue> visitQueueList_;

		public List<Queue> workQueueList_;

		public List<Queue> recruitQueueList_;

		public List<Queue> reserveQueueList_;

		public List<string> waitingList_;

		public int baseVisitIndex_;

		public List<string> visitHistory_;

		public List<string> workHistory_;

		public List<string> recuruitHistory_;

		public int yearlySales_;

		public int yearlyVisit_;

		public const int YEARLY_SALES_MAX = 999999999;

		public const int YEARLY_VISIT_MAX = 999999999;

		public int monthlySales_;

		public const int MONTHLY_SALES_MAX = 999999999;

		public int dailySales_;

		public const int DAILY_SALES_MAX = 999999999;

		public int wait_;

		public int plantProgress_;

		public int plantProgressMax_;

		public ChipModelData plantModelData_;

		public int bowTime_;

		public string bowFukidashi_;

		public Item.Develop itemDevelop_;

		[NonSerialized]
		public bool isPossibleReceiveTargetReward_;

		[NonSerialized]
		public int checkTargetRewardFrame_;

		[NonSerialized]
		public readonly bool ForPreview;

		public int touristAddTime_;

		public Ship ship_;

		public List<CitizenData.TYPE> touristList_;

		public void _initHouse()
		{
		}

		public void _initPet(ProductData productData)
		{
		}

		public void _updateHouse()
		{
		}

		public void _executeHourlyEvent_House(Map map)
		{
		}

		public void _executeTimeZoneEvent_House(Map map)
		{
		}

		public void _executeDailyEvent_House(ref bool isCitizenSick)
		{
		}

		public void _executeMonthlyEvent_House()
		{
		}

		public void _executeYearlyEvent_House()
		{
		}

		public bool IsHouse()
		{
			return false;
		}

		public bool HasCitizenRequest()
		{
			return false;
		}

		public bool IsPossibleLiving(Citizen citizen)
		{
			return false;
		}

		public int GetLivingBonus(Citizen citizen)
		{
			return 0;
		}

		public void Leave(string citizenId)
		{
		}

		public Citizen GetCitizen(string citizenId)
		{
			return null;
		}

		public void SetCitizen(List<Citizen> citizenList)
		{
		}

		public void AddCitizen(Citizen citizen)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public bool IsPreCitizenOver()
		{
			return false;
		}

		public bool IsPreCitizenError(Map map, Citizen[] citizenList)
		{
			return false;
		}

		public void RemoveAllPreCitizens(Map map)
		{
		}

		public bool IsLiving(string citizenId)
		{
			return false;
		}

		public int GetCitizenMax()
		{
			return 0;
		}

		public bool IsCitizenFull()
		{
			return false;
		}

		public int GetAllCitizenMoney()
		{
			return 0;
		}

		public bool IsAbsence()
		{
			return false;
		}

		public bool IsEveryoneSleeping(Map map)
		{
			return false;
		}

		public bool HasPet()
		{
			return false;
		}

		public bool IsNature()
		{
			return false;
		}

		public int GetTreeAgeMax()
		{
			return 0;
		}

		public int GetNatureImgId()
		{
			return 0;
		}

		public Building()
		{
		}

		public Building(bool forPreview)
		{
		}

		public override void Init(POS pos, ChipModelData modelData, Map map, int index)
		{
		}

		public override void Reset(POS pos)
		{
		}

		public void RemoveCitizen(string citizenId)
		{
		}

		public bool IsBuilding()
		{
			return false;
		}

		public bool IsPark()
		{
			return false;
		}

		public bool IsWeddingHall()
		{
			return false;
		}

		public void InitWait()
		{
		}

		public void _executeTimeZoneEvent_Building()
		{
		}

		public void _executeDailyEvent_Building()
		{
		}

		public void _executeMonthlyEvent_Building()
		{
		}

		public void _executeYearlyEvent_Building()
		{
		}

		public bool IsVisitQueueFull()
		{
			return false;
		}

		public Queue AddVisitQueue(string citizenId, CitizenData.TYPE citizenType = CitizenData.TYPE.CITIZEN)
		{
			return null;
		}

		public bool IsReserveQueueFull()
		{
			return false;
		}

		public bool AddReserveQueue(string citizenId, CitizenData.TYPE citizenType = CitizenData.TYPE.CITIZEN)
		{
			return false;
		}

		public void AddVititHistory(string id)
		{
		}

		public void AddWorkHistory(string id)
		{
		}

		public void AddRecruitHistory(string id)
		{
		}

		public bool IsWorker(string citizenId)
		{
			return false;
		}

		public bool IsWorkQueueFull()
		{
			return false;
		}

		public bool HasWorker()
		{
			return false;
		}

		public bool IsNoneWorker()
		{
			return false;
		}

		public bool IsPossibleRecruit()
		{
			return false;
		}

		public bool IsNobodyWorking()
		{
			return false;
		}

		public bool AddWorkQueue(string citizenId)
		{
			return false;
		}

		public bool IsWorkerFull()
		{
			return false;
		}

		public bool AddWorkerList(string id)
		{
			return false;
		}

		public bool IsRecruitQueueFull()
		{
			return false;
		}

		public void AddRecruitQueue(string citizenId)
		{
		}

		public void AddSales(int value)
		{
		}

		public void AddYearlyVisit(int value)
		{
		}

		public int GetSalary(Citizen citizen = null)
		{
			return 0;
		}

		public int GetVisitPrice()
		{
			return 0;
		}

		public ChipModel.VisitPriceDetail GetVisitPriceDetail()
		{
			return default;
		}

		private float _getUpRate(float min, float max, float weight, float value)
		{
			return 0f;
		}

		public int GetLevelBonusValue(int min, int max)
		{
			return 0;
		}

		public int GetBigPurchaseRate()
		{
			return 0;
		}

		public int GetProductSalesRate()
		{
			return 0;
		}

		public ProductData GetRandomProductData()
		{
			return null;
		}

		public int GetParkUseRate()
		{
			return 0;
		}

		public void InitPlant()
		{
		}

		public bool IsPlanting()
		{
			return false;
		}

		public bool IsPlantProgressMax()
		{
			return false;
		}

		public void AddPlantProgress(int value)
		{
		}

		public void SetPlant(ChipModelData modelData, int progressMax)
		{
		}

		public bool IsDevelopingItem()
		{
			return false;
		}

		public int GetVisitEffectRate()
		{
			return 0;
		}

		public Owner GetOwner()
		{
			return null;
		}

		public int[] GetTargetValueList(Map map, BuildingTargetData targetData)
		{
			return null;
		}

		public List<TargetResult> GetReceivableTargetList(Map map)
		{
			return null;
		}

		public void OnChangeReceiveTarget(Map map)
		{
		}

		public bool ExecuteReceiveTarget(MyFormBase form, Map map)
		{
			return false;
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}

		public void FinalDeserialize(InputStream stream)
		{
		}

		public void _initPublicTransport(Map map)
		{
		}

		public void _resetPublicTransport(POS pos)
		{
		}

		public bool IsPTransport()
		{
			return false;
		}

		public int GetTouristAddTime()
		{
			return 0;
		}

		public void InitTourist()
		{
		}

		public bool IsSpawnTime()
		{
			return false;
		}
	}

	public class Queue : BaseGame, ISerializable
	{
		public enum STATE
		{
			NONE = -1,
			PROPOSE = 0,
			PROPOSE_FINISH = 1,
			PROPOSE_ANSWER_SUCCESS = 2,
			PROPOSE_ANSWER_FAILED = 3
		}

		public string citizenId_;

		public CitizenData.TYPE citizenType_;

		public int index_;

		public bool isReady_;

		public STATE state_;

		public int wait_;

		public void Init(string citizenId, int wait)
		{
		}

		public void Init(string citizenId, CitizenData.TYPE citizenType, int index)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class QueueBonus : BaseGame, ISerializable
	{
		public bool delete_;

		public AreaBonusData.TYPE type_;

		public int value_;

		public bool hasGoodCombination_;

		public void Init(AreaBonusData.TYPE type, int value, bool hasGoodCombination)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class EffectPopUp : BaseGame, ISerializable
	{
		public enum TYPE
		{
			BONUS = 0,
			LEVEL_UP = 1
		}

		public int wait_;

		public int frame_;

		public int frameMax_;

		public bool delete_;

		public List<int> value_;

		public string text_;

		public bool isMax_;

		public TYPE type_;

		public MapChip.EFFECT effect_;

		public bool isEffect_;

		public void Init(TYPE type, string text, List<int> value, int frameMax, int wait, bool isMax, MapChip.EFFECT effect)
		{
		}

		public void Update()
		{
		}

		public void Draw(Graphics g, float x, float y)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class Invite : BaseGame, ISerializable
	{
		public enum STAT
		{
			NOT_READY = -1,
			ARRIVE = 0
		}

		public POS pos_;

		public STAT stat_;

		public void Init(POS pos)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public class BackupHouse : BaseGame, ISerializable
	{
		public ChipModelData modelData_;

		public List<Citizen> citizenList_;

		public void Init(ChipModelData modelData, List<Citizen> citizenList)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	private class TotalBonusCache
	{
		private class ValueCache : IDisposable
		{
			private int value_;

			private bool cached_;

			public bool Cached => false;

			public void Cache(int value)
			{
			}

			public bool TryGetValue(out int value)
			{
				value = default;
				return false;
			}

			public void Dispose()
			{
			}
		}

		private readonly ValueCache[] valueCaches_;

		public void ProcessWithCaches(Action action)
		{
		}

		public bool TryGetValue(AreaBonusData.TYPE type, out int value)
		{
			value = default;
			return false;
		}

		private void BeginCacheSection()
		{
		}

		private void EndCacheSection()
		{
		}
	}

	public struct RebuildingCondResult
	{
		public bool result_;

		public Dictionary<int, bool> list_;
	}

	public enum MODE
	{
		DESTROY = 0,
		REPLACE = 1,
		BUILD = 2
	}

	public struct AreaBonusDetail(int bonusRate, ChipModelData modelData, int xi, int yi)
	{
		public struct ChipInfo(ChipModelData modelData, int xi, int yi) : IEquatable<ChipInfo>
		{
			public static readonly ChipInfo Null;

			public readonly ChipModelData ModelData = null;

			public readonly int Xi = 0;

			public readonly int Yi = 0;

			public override bool Equals(object obj)
			{
				return false;
			}

			public bool Equals(ChipInfo other)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}

			public static bool operator ==(ChipInfo a, ChipInfo b)
			{
				return false;
			}

			public static bool operator !=(ChipInfo a, ChipInfo b)
			{
				return false;
			}
		}

		public readonly int BonusRate = 0;

		public readonly ChipInfo Chip = default;
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateAllCitizens_003Ed__55 : IEnumerable<Citizen>, IEnumerable, IEnumerator<Citizen>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Citizen _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private int _003Ci_003E5__2;

		private IEnumerator<Citizen> _003C_003E7__wrap2;

		Citizen IEnumerator<Citizen>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateAllCitizens_003Ed__55(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Citizen> IEnumerable<Citizen>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateAllBuildings_003Ed__62 : IEnumerable<Building>, IEnumerable, IEnumerator<Building>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Building _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool checkConstruct;

		public bool _003C_003E3__checkConstruct;

		private int _003Ci_003E5__2;

		private IEnumerator<Building> _003C_003E7__wrap2;

		Building IEnumerator<Building>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateAllBuildings_003Ed__62(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Building> IEnumerable<Building>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateAroundChips_003Ed__112 : IEnumerable<MapChip>, IEnumerable, IEnumerator<MapChip>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private MapChip _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private POS pos;

		public POS _003C_003E3__pos;

		private int modelSize;

		public int _003C_003E3__modelSize;

		private int range;

		public int _003C_003E3__range;

		public Map _003C_003E4__this;

		private bool exclude;

		public bool _003C_003E3__exclude;

		private int _003Cleft_003E5__2;

		private int _003Cright_003E5__3;

		private int _003Cbottom_003E5__4;

		private int _003Cy_003E5__5;

		private int _003Cx_003E5__6;

		MapChip IEnumerator<MapChip>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateAroundChips_003Ed__112(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<MapChip> IEnumerable<MapChip>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateBuildings_003Ed__156 : IEnumerable<Building>, IEnumerable, IEnumerator<Building>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Building _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Map _003C_003E4__this;

		private bool checkConstruct;

		public bool _003C_003E3__checkConstruct;

		private int _003Cwidth_003E5__2;

		private int _003Cheight_003E5__3;

		private int _003Ci_003E5__4;

		Building IEnumerator<Building>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateBuildings_003Ed__156(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Building> IEnumerable<Building>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateCitizens_003Ed__172 : IEnumerable<Citizen>, IEnumerable, IEnumerator<Citizen>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Citizen _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Map _003C_003E4__this;

		private List<Building>.Enumerator _003C_003E7__wrap1;

		private List<Citizen>.Enumerator _003C_003E7__wrap2;

		Citizen IEnumerator<Citizen>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateCitizens_003Ed__172(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Citizen> IEnumerable<Citizen>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public const int STEP_X = 24;

	public const int STEP_Y = 12;

	public const int SIZE_W = 48;

	public const int SIZE_H = 24;

	public MapChip[][] mapchips_;

	public MapData mapData_;

	public List<Psnger> psnger_;

	public int yearlyTouristNum_;

	public const int YEARLY_TOURIST_MAX = 999999999;

	public List<Bird> birdList_;

	public int birdAddSpeed_;

	public List<Building> buildingList_;

	[NonSerialized]
	public Building[] cellToBuildings_;

	[NonSerialized]
	public Dictionary<string, Citizen> dictionaryCitizenList_;

	public DIRECT_WALKABLE[][] directWalkableList_;

	public List<Phone> phoneList_;

	public int phoneInterval_;

	public List<Citizen> nextPreCitizenList_;

	public List<BackupHouse> backupHouseList_;

	public WeatherData weatherData_;

	public Invite invite_;

	private static readonly TotalBonusCache totalBonusCache_;

	public override int BASE_STEP_X => 0;

	public override int BASE_STEP_Y => 0;

	public override int BASE_SIZE_W => 0;

	public override int BASE_SIZE_H => 0;

	public override PADDING BASE_PADDING => default;

	public override PADDING BASE_PADDING_WIDE => default;

	public void Init(MapData mapData)
	{
	}

	public void FindNewBuildingsInOpenArea()
	{
	}

	public void Update()
	{
	}

	public void Update2()
	{
	}

	public void Draw(Graphics g, MODEL_TYPE modelType, int modelId, int xi, int yi, int offX, int offY, int frame, int layer, bool render, bool isDark, AppData.TIME_ZONE timeZone)
	{
	}

	public void DrawBuildingTable(Graphics g, FormBase form, Building building, int offX, int offY, bool viewDefWorker, bool isDark)
	{
	}

	public static void ExecuteFrameEvent()
	{
	}

	public static void ExecuteHourlyEvent()
	{
	}

	public static void ExecuteTimeZoneEvent()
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

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public void FinalSerialize(OutputStream os)
	{
	}

	public void FinalDeserialize(InputStream stream)
	{
	}

	public override MapChipBase[][] GetMapChip()
	{
		return null;
	}

	public override bool[][] GetWalkableMap()
	{
		return null;
	}

	public override bool isSlope(int x, int y)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CEnumerateAllCitizens_003Ed__55))]
	public static IEnumerable<Citizen> EnumerateAllCitizens()
	{
		return null;
	}

	public static int GetAllCitizenNum()
	{
		return 0;
	}

	public static List<Citizen> GetAllCitizenList()
	{
		return null;
	}

	public static Citizen GetCitizen(string citizenId)
	{
		return null;
	}

	public static string GetNewCitizenId()
	{
		return null;
	}

	public static bool HasBuilding(int modelId)
	{
		return false;
	}

	public static List<Building> GetAllBuildingList(bool checkConstruct)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateAllBuildings_003Ed__62))]
	public static IEnumerable<Building> EnumerateAllBuildings(bool checkConstruct)
	{
		return null;
	}

	public static List<Building> GetRankingBuildingList()
	{
		return null;
	}

	public static void ProcessWithTotalBonusCaches(Action action)
	{
	}

	public static int GetTotalBonus(AreaBonusData.TYPE bonusType)
	{
		return 0;
	}

	public static int GetTotalCost()
	{
		return 0;
	}

	public static int GetMonthlySales(ChipModelData modelData)
	{
		return 0;
	}

	public static int GetMonthlySales()
	{
		return 0;
	}

	public static int GetTotalYearlySales()
	{
		return 0;
	}

	public static int GetTotalYearlyTouristNum()
	{
		return 0;
	}

	public static int GetTotalCitizenYearlyMoney()
	{
		return 0;
	}

	public static int GetBuildingNum()
	{
		return 0;
	}

	public static List<Citizen[]> GetAllCoupleList()
	{
		return null;
	}

	public static int GetFriendNum()
	{
		return 0;
	}

	public static bool ExecuteTouchEvent(MyFormBase form, Map map, Building building)
	{
		return false;
	}

	public static Psnger GetPsnger(string citizenId)
	{
		return null;
	}

	public static Building GetHouse(string citizenId)
	{
		return null;
	}

	public static void AllCitizenGenderGreeting(int max)
	{
	}

	public static List<Building> GetYakubaList()
	{
		return null;
	}

	public static int GetPreCitizenNumOnEmptyHouse()
	{
		return 0;
	}

	public static void UpdateBestLandPrice(int landPrice)
	{
	}

	private void _executeFrameEvent()
	{
	}

	private void _executeHourlyEvent()
	{
	}

	private void _executeTimeZoneEvent()
	{
	}

	private void _executeDailyEvent()
	{
	}

	private void _executeMonthlyEvent()
	{
	}

	private void _executeYearlyEvent()
	{
	}

	public void LoadMap(string str)
	{
	}

	private void Setup()
	{
	}

	protected void InitViewRange()
	{
	}

	private void InitMap(int width, int height, StringArrayStream sa)
	{
	}

	public void InitWeather()
	{
	}

	public bool IsWeather(WeatherData.ID weatherId)
	{
		return false;
	}

	public void SetWeather(WeatherData weatherData)
	{
	}

	public void ResetWeather()
	{
	}

	public Dictionary<Rebuilding, bool> GetRebuildingList(Building building, ChipModelData modelData = null, bool includeHint = true, Building[] cellToBuildings = null)
	{
		return null;
	}

	public bool IsPossibleRebuilding(Building building, RebuildingData rebuildingData, Building[] cellToBuildings = null)
	{
		return false;
	}

	public RebuildingCondResult CheckRebuildingAround(Building building, RebuildingData rebuildingData, Building[] cellToBuildings = null)
	{
		return default;
	}

	public void FinishConstruct(int xi, int yi)
	{
	}

	public List<MapChip> GetChipList(BuildingBase building)
	{
		return null;
	}

	public List<MapChip> GetChipList(POS pos, int size)
	{
		return null;
	}

	public List<MapChip> GetAroundChipList(POS pos, int modelSize, int range, bool exclude = true)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateAroundChips_003Ed__112))]
	public IEnumerable<MapChip> EnumerateAroundChips(POS pos, int modelSize, int range, bool exclude = true)
	{
		return null;
	}

	public void Rotate()
	{
	}

	public bool IsArea(int xi, int yi)
	{
		return false;
	}

	public bool IsArea(int xi, int yi, int width, int height)
	{
		return false;
	}

	public bool IsWalkable(int x, int y)
	{
		return false;
	}

	public int GetDepth(MapChipBase chip)
	{
		return 0;
	}

	private void UpdateBuildNum()
	{
	}

	public void FinalSetTopModelId(bool addHaveNum = true)
	{
	}

	public void Destroy(POS pos, int size, bool isFinalize = true)
	{
	}

	public void Rebuilding(RebuildingData rebuildingData, POS newPos, int newSize, int newModelId, int flip, int turn, POS oldPos, int oldSize)
	{
	}

	public void Replace(POS newPos, int newSize, int newModelId, int flip, int turn, POS oldPos, int oldSize, bool resetPeriod)
	{
	}

	public void Build(POS pos, int size, int modelId, bool isEffect, int flip, int turn, bool addHaveNum, bool isFinalize = true)
	{
	}

	public void SetTopModelId(MODE mode, POS pos, int size, int modelId = -1, bool isEffect = false, int flip = 0, int turn = 0, POS oldPos = null)
	{
	}

	public void SetModelId(MapChip chip, ChipModelData modelData)
	{
	}

	private void CleanAroundChip(int xi, int yi, int size, bool resetFloor)
	{
	}

	public void CleanChip(int xi, int yi, bool resetFloor)
	{
	}

	private void BuildHarbor(POS pos, int size, int flip, int turn)
	{
	}

	private void SetBuildingBonusUpdate(POS pos, ChipModelData model, POS excludePos = null)
	{
	}

	public bool IsOpen(Building building)
	{
		return false;
	}

	public bool IsClose(Building building)
	{
		return false;
	}

	public void AddTouristNum()
	{
	}

	public void CreateTourist(POS pos, CitizenData.TYPE citizenType)
	{
	}

	public bool AddPreCitizen(string citizenId, POS pos)
	{
		return false;
	}

	public void AddTourist(string citizenId, POS pos)
	{
	}

	public Psnger AddPsnger(CitizenData.TYPE type, CitizenData.CATEGORY category, int citizenDataId, string citizenId, CitizenData.AGE age, POS pos, Citizen citizen = null, Psnger psnger2 = null)
	{
		return null;
	}

	public void AddNewCitizen(Building building, Citizen citizen)
	{
	}

	public void LeaveHouse(Building building, string citizenId)
	{
	}

	public void LeaveTown(Building building, Citizen citizen, bool viewPopUp)
	{
	}

	public MapChip GetChip(int xi, int yi)
	{
		return null;
	}

	public MapChip GetChip(POS pos)
	{
		return null;
	}

	public bool HasWay(Building building)
	{
		return false;
	}

	public bool HasFrontPos(MapChip chip)
	{
		return false;
	}

	public List<StructPos> GetFrontPosList(MapChip chip, bool checkWalkable)
	{
		return null;
	}

	public List<StructPos> GetFrontPosList(MapChip chip, ChipModelData model, MapChipBase.DIRECT direct, bool checkWalkable)
	{
		return null;
	}

	public List<StructPos> EnumerateFrontPos(MapChip chip, ChipModelData model, MapChipBase.DIRECT direct, bool checkWalkable)
	{
		return null;
	}

	public bool CheckFrontPos(MapChip baseChip, int frontXi, int frontYi)
	{
		return false;
	}

	public bool CheckFrontPosHarbor(MapChip baseChip, int frontXi, int frontYi)
	{
		return false;
	}

	public StructPos GetFrontPos(int posX, int posY, bool checkConstruct)
	{
		return default;
	}

	public ChipModelData GetTopModelData(POS pos)
	{
		return null;
	}

	public ChipModelData GetTopModelData(Building building)
	{
		return null;
	}

	public POS GetCenterPos(POS pos)
	{
		return null;
	}

	private List<Building> _getBuildingList(List<MapChip> chipList)
	{
		return null;
	}

	public List<Building> GetBuildingList(bool checkConstruct)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CEnumerateBuildings_003Ed__156))]
	public IEnumerable<Building> EnumerateBuildings(bool checkConstruct)
	{
		return null;
	}

	public List<Building> GetBuildingList(POS pos, ChipModelData.SIZE size)
	{
		return null;
	}

	public List<Building> GetAroundBuildingList(POS pos, ChipModelData.SIZE size, int range)
	{
		return null;
	}

	public int GetDistance(int startXi, int startYi, int endXi, int endYi)
	{
		return 0;
	}

	public void InitDirectWalkableMap()
	{
	}

	public DIRECT_WALKABLE[][] GetDirectWalkableList(bool checkWalkable)
	{
		return null;
	}

	public DIRECT_WALKABLE IsDirectWalkable(int x, int y)
	{
		return null;
	}

	public DIRECT_WALKABLE _isDirectWalkable(int x, int y)
	{
		return null;
	}

	public int GetBonus(POS pos, ChipModelData modelData, AreaBonusData.TYPE bonusType, bool exclude, POS excludePos, bool calcPostBuildBonuses = false)
	{
		return 0;
	}

	public int GetBonusRate(POS pos, ChipModelData model, AreaBonusData.TYPE bonusType, bool exclude, POS excludePos, bool calcPostBuildBonuses = false, List<AreaBonusDetail> details = null)
	{
		return 0;
	}

	public List<Building> GetBonusBuildingList(POS pos, ChipModelData model, AreaBonusData.TYPE bonusType, bool exclude, POS excludePos)
	{
		return null;
	}

	public void UpdateBuildingBonuses(ChipModel chipModel)
	{
	}

	public void UpdateBuildingBonus(Building building, bool popUp)
	{
	}

	public void OnChangeAreaBonus(Building building)
	{
	}

	public void LeaveCitizen(Citizen citizen)
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerateCitizens_003Ed__172))]
	public IEnumerable<Citizen> EnumerateCitizens()
	{
		return null;
	}

	private List<Building> GetNaiborBuildingList(POS pos)
	{
		return null;
	}

	public bool IsConstructing(Building building)
	{
		return false;
	}

	public bool isBuildingMax()
	{
		return false;
	}

	public POS GetPosition(int posX, int posY, int index, int layer)
	{
		return null;
	}

	public List<Building> GetAllEmptyHouse()
	{
		return null;
	}

	public List<Citizen[]> GetCoupleList()
	{
		return null;
	}

	public List<Citizen[]> GetPossibleMarryCoupleList()
	{
		return null;
	}

	public int GetBuildingIndex(Building building)
	{
		return 0;
	}
}
