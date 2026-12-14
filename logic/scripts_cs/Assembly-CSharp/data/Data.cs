using kairo.unity.util;

namespace data;

public class Data
{
	private static readonly Data instance_;

	public SubFormData[] subFormData_;

	public DialogData[] dialogData_;

	public TutorialData[] tutorialData_;

	public ToastData[] toastData_;

	public ManualData[] manualData_;

	public PopUpData[] popUpData_;

	public NewsData[] newsData_;

	public TalkData[] talkData_;

	public CharacterData[] characterData_;

	public EventMsgData[] eventMsgData_;

	public EventData[] eventData_;

	public TownMeetingData[] townMeetingData_;

	public MissionData[] missionData_;

	public MedalData[] medalData_;

	public OwnerData[] ownerData_;

	public OwnerPartnershipData[] ownerPartnershipData_;

	public OwnerEventData[] ownerEventData_;

	public ShopData[] shopData_;

	public RebuildingData[] rebuildingData_;

	public VacantData[] vacantData_;

	public TownRankData[] townRankData_;

	public TownRankCondData[] townRankCondData_;

	public RankingData[] rankingData_;

	public YearlyScoreData[] yearlyScoreData_;

	public YearlyScoreRankData[] yearlyScoreRankData_;

	public TownRevitalizationData[] townRevitalizationData_;

	public FukidashiData[] fukidashiData_;

	public ChipModelData[] chipModelData_;

	public CombinationData[] combinationData_;

	public BuildingRankData[] buildingRankData_;

	public MatchingData[] matchingData_;

	public TouristData[] touristData_;

	public BuildingLevelData[] buildingLevelData_;

	public BuildingTargetData[] buildingTargetData_;

	public BuildingTargetResultData[] buildingTargetResultData_;

	public BehaviorScriptData[] behaviorScriptData_;

	public BehaviorData[] behaviorData_;

	public CitizenData[] citizenData_;

	public CitizenPersonaliryData[] citizenPersonaliryData_;

	public CitizenLevelData[] citizenLevelData_;

	public MotionData[] motionData_;

	public HobbyData[] hobbyData_;

	public ContestData[] contestData_;

	public CitizenDiaryData[] citizenDiaryData_;

	public SchoolData[] schoolData_;

	public ProposeSceneData[] proposeSceneData_;

	public ProposeMotionData[] proposeMotionData_;

	public CitizenResultData[] citizenResultData_;

	public ItemData[] itemData_;

	public SeedsData[] seedsData_;

	public ProductData[] productData_;

	public VehicleData[] vehicleData_;

	public PetData[] petData_;

	public FoodData[] foodData_;

	public GoodsData[] goodsData_;

	public MapData[] mapData_;

	public PointData[] pointData_;

	public SeasonData[] seasonData_;

	public WeatherData[] weatherData_;

	public FamilyNameData[] familyNameData_;

	public LastNameData[] lastNameData_;

	public AchievementData[] achievementData_;

	public MissionTabData[] missionTabData_;

	public CitizenParamData[] citizenParamData_;

	public RalityData[] ralityData_;

	public TrophyData[] trophyData_;

	public MedalRankData[] medalRankData_;

	public ProductSalesRateData[] productSalesRateData_;

	public AreaData[] areaData_;

	public LocationData[] locationData_;

	public AreaBonusData[] areaBonusData_;

	public static Data instance => null;

	public static int num => 0;

	public static SubFormData[] subFormData => null;

	public static DialogData[] dialogData => null;

	public static TutorialData[] tutorialData => null;

	public static ToastData[] toastData => null;

	public static ManualData[] manualData => null;

	public static PopUpData[] popUpData => null;

	public static NewsData[] newsData => null;

	public static TalkData[] talkData => null;

	public static CharacterData[] characterData => null;

	public static EventMsgData[] eventMsgData => null;

	public static EventData[] eventData => null;

	public static TownMeetingData[] townMeetingData => null;

	public static MissionData[] missionData => null;

	public static MedalData[] medalData => null;

	public static OwnerData[] ownerData => null;

	public static OwnerPartnershipData[] ownerPartnershipData => null;

	public static OwnerEventData[] ownerEventData => null;

	public static ShopData[] shopData => null;

	public static RebuildingData[] rebuildingData => null;

	public static VacantData[] vacantData => null;

	public static TownRankData[] townRankData => null;

	public static TownRankCondData[] townRankCondData => null;

	public static RankingData[] rankingData => null;

	public static YearlyScoreData[] yearlyScoreData => null;

	public static YearlyScoreRankData[] yearlyScoreRankData => null;

	public static TownRevitalizationData[] townRevitalizationData => null;

	public static FukidashiData[] fukidashiData => null;

	public static ChipModelData[] chipModelData => null;

	public static CombinationData[] combinationData => null;

	public static BuildingRankData[] buildingRankData => null;

	public static MatchingData[] matchingData => null;

	public static TouristData[] touristData => null;

	public static BuildingLevelData[] buildingLevelData => null;

	public static BuildingTargetData[] buildingTargetData => null;

	public static BuildingTargetResultData[] buildingTargetResultData => null;

	public static BehaviorScriptData[] behaviorScriptData => null;

	public static BehaviorData[] behaviorData => null;

	public static CitizenData[] citizenData => null;

	public static CitizenPersonaliryData[] citizenPersonaliryData => null;

	public static CitizenLevelData[] citizenLevelData => null;

	public static MotionData[] motionData => null;

	public static HobbyData[] hobbyData => null;

	public static ContestData[] contestData => null;

	public static CitizenDiaryData[] citizenDiaryData => null;

	public static SchoolData[] schoolData => null;

	public static ProposeSceneData[] proposeSceneData => null;

	public static ProposeMotionData[] proposeMotionData => null;

	public static CitizenResultData[] citizenResultData => null;

	public static ItemData[] itemData => null;

	public static SeedsData[] seedsData => null;

	public static ProductData[] productData => null;

	public static VehicleData[] vehicleData => null;

	public static PetData[] petData => null;

	public static FoodData[] foodData => null;

	public static GoodsData[] goodsData => null;

	public static MapData[] mapData => null;

	public static PointData[] pointData => null;

	public static SeasonData[] seasonData => null;

	public static WeatherData[] weatherData => null;

	public static FamilyNameData[] familyNameData => null;

	public static LastNameData[] lastNameData => null;

	public static AchievementData[] achievementData => null;

	public static MissionTabData[] missionTabData => null;

	public static CitizenParamData[] citizenParamData => null;

	public static RalityData[] ralityData => null;

	public static TrophyData[] trophyData => null;

	public static MedalRankData[] medalRankData => null;

	public static ProductSalesRateData[] productSalesRateData => null;

	public static AreaData[] areaData => null;

	public static LocationData[] locationData => null;

	public static AreaBonusData[] areaBonusData => null;

	static Data()
	{
	}

	private Data()
	{
	}

	public static Data GetInstance()
	{
		return null;
	}

	public void Load(byte[] data, ref int count)
	{
	}

	public void Load(JarInflater jar, ref int count)
	{
	}

	public void Load(string[][] data, ref int count)
	{
	}

	public T[] LoadData<T>(string[] data) where T : BaseData, new()
	{
		return null;
	}

	public Type[] AdjustData<Type>(Type[] dats) where Type : BaseData
	{
		return null;
	}

	public void InitAllData()
	{
	}

	public static BaseData[] GetData(int type)
	{
		return null;
	}
}
