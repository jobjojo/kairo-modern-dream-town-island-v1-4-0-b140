using System.Collections.Generic;
using ext.util;
using game;

namespace data;

public class ChipModelData : BaseData
{
	public enum TYPE
	{
		ROAD = 0,
		HOUSE = 1,
		DUMMY = 2,
		BUILDING_1x1 = 3,
		BUILDING_2x2 = 4,
		BUILDING_3x3 = 5,
		BUILDING_4x4 = 6,
		NATURE = 7,
		DECORATION = 8,
		SLOPE = 9,
		PUBLIC_TRANSPORT = 10,
		SAMPLE = 11,
		SAMPLE2 = 12,
		SLOPE_2 = 20,
		MAX = 21
	}

	public enum CLASSIFICATION
	{
		RESTAURANT = 0,
		ENTERTAINMENT = 1,
		VEHICLE = 2,
		SHOP = 3,
		SIGHTSEEING = 4,
		SCENERY = 5,
		HOUSE = 6,
		REST = 7,
		PUBLIC_FACILITY = 8
	}

	public enum CATEGORY
	{
		PARK = 0,
		VACANT = 1,
		SEA = 2,
		HARBOR = 3,
		WEDDING_HALL = 4,
		PHARMACY = 5,
		EMPTY_HOUSE = 6,
		PLANT_ZONE = 7,
		HOTEL = 8,
		YAKUBA = 9,
		RIVER = 10,
		SCHOOL = 11,
		REAL_ESTATE = 12,
		MAIL_BOX = 13
	}

	public enum SHAPE
	{
		PLANE = 0,
		SOLID = 1
	}

	public enum SIZE
	{
		_1x1 = 0,
		_2x2 = 1,
		_3x3 = 2,
		_4x4 = 3
	}

	public enum ACTION
	{
		NONE = -1,
		PREVIEW = 0,
		WORK = 1,
		VISIT = 2,
		PARK = 3,
		WEDDING = 4,
		RECRUIT = 5,
		OUT = 6,
		POST_LETTER = 7,
		HOTEL = 8,
		GO_TO_HOME = 9
	}

	public enum ACTION_VISIT_TYPE
	{
		BOTH = 0,
		ONLY_WEEKDAY = 1,
		ONLY_WEEKEND = 2
	}

	public enum VISIT_EFFECT_ID
	{
		CURE = 0,
		AURA = 1,
		GET_CITIZEN_MONEY = 2
	}

	public enum ROAD_EFFECT_TYPE
	{
		CITIZEN_MONEY = 0,
		CITIZEN_SPEED = 1,
		CITIZEN_CONDITION = 2
	}

	public static List<TYPE> DISUSE_WAY_TYPE_LIST;

	public static List<List<ChipModelData>> typeDataList_;

	public string name_ { get; private set; }

	public int shape_ { get; private set; }

	public int type_ { get; private set; }

	public int tab_ { get; private set; }

	public int classification_ { get; private set; }

	public EnumData.Group group_ { get; private set; }

	public int category_ { get; private set; }

	public string res_ { get; private set; }

	public int seb_ { get; private set; }

	public int prevSeb_ { get; private set; }

	public int[] img_ { get; private set; }

	public int rotateSeb_ { get; private set; }

	public int[] rotateImg_ { get; private set; }

	public int frame_ { get; private set; }

	public bool move_ { get; private set; }

	public int size_ { get; private set; }

	public int depth_ { get; private set; }

	public int floorModel_ { get; private set; }

	public bool isFloorLock_ { get; private set; }

	public bool isWalkable_ { get; private set; }

	public bool isDark_ { get; private set; }

	public bool isRender_ { get; private set; }

	public bool isPossibleReplace_ { get; private set; }

	public bool isOnLineup_ { get; private set; }

	public bool hasInside_ { get; private set; }

	public bool isHideHuman_ { get; private set; }

	public bool isPossibleSightseeing_ { get; private set; }

	public bool hasLevel_ { get; private set; }

	public bool viewClose_ { get; private set; }

	public bool isEntryRanking_ { get; private set; }

	public bool hasCost_ { get; private set; }

	public bool isPossibleUseItem_ { get; private set; }

	public bool isPossibleLoop_ { get; private set; }

	public int buildingRankDataId_ { get; private set; }

	public bool isStocked_ { get; private set; }

	public int bootHaveNum_ { get; private set; }

	public bool isUnlimited_ { get; private set; }

	public bool isPossibleBuildCost_ { get; private set; }

	public int[] buildCost_ { get; private set; }

	public int constructTimeInterval_ { get; private set; }

	public int roadEffectType_ { get; private set; }

	public int roadEffectValue_ { get; private set; }

	public int roadEffectRate_ { get; private set; }

	public int areaBonusRange_ { get; private set; }

	public int[] areaBonusIdList_ { get; private set; }

	public int[] areaBonusRate_ { get; private set; }

	public int[] bootAreaBonus_ { get; private set; }

	public bool isAreaBonusReceive_ { get; private set; }

	public bool isAreaBonusOverlap_ { get; private set; }

	public int[] combinationList_ { get; private set; }

	public int newBuildingParamId_ { get; private set; }

	public int newBuildingParamValue_ { get; private set; }

	public int[][] newBuildingExecScript_ { get; private set; }

	public int expCondParamId_ { get; private set; }

	public int expCondParamValue_ { get; private set; }

	public int lvUpBonus_ { get; private set; }

	public int visitType_ { get; private set; }

	public bool hasTable_ { get; private set; }

	public int visitMax_ { get; private set; }

	public int visitWaitingMax_ { get; private set; }

	public int visitTime_ { get; private set; }

	public int[] visitPrice_ { get; private set; }

	public int visitEffectId_ { get; private set; }

	public int visitEffectValue_ { get; private set; }

	public int visitEffectRate_ { get; private set; }

	public int restValue_ { get; private set; }

	public int visitConditionValue_ { get; private set; }

	public int[][] getCitizenParamValueList_ { get; private set; }

	public int addHappiness_ { get; private set; }

	public int workerMax_ { get; private set; }

	public bool hasWorkTable_ { get; private set; }

	public bool isPossibleWork_ { get; private set; }

	public bool hasDefWorker_ { get; private set; }

	public int wokerUnlockLv_ { get; private set; }

	public int workTime_ { get; private set; }

	public int[] salary_ { get; private set; }

	public int workConditionValue_ { get; private set; }

	public int[] weightParamList_ { get; private set; }

	public int[][] getPointList_ { get; private set; }

	public int behaviorScriptDataId_ { get; private set; }

	public int[] spawnMonth_ { get; private set; }

	public int[] spawnTime_ { get; private set; }

	public int productSalesRateDataId_ { get; private set; }

	public int[] productDataIdList_ { get; private set; }

	public int[] productUnlockLvList_ { get; private set; }

	public int visitTransPosLayer_ { get; private set; }

	public int petPosLayer_ { get; private set; }

	public int addPetDepth_ { get; private set; }

	public int visitHumanMotion_ { get; private set; }

	public int visitHumanDir1_ { get; private set; }

	public int visitHumanDir2_ { get; private set; }

	public int visitHumanDir3_ { get; private set; }

	public int visitHumanDir4_ { get; private set; }

	public int workTransPosLayer_ { get; private set; }

	public int workHumanMotion_ { get; private set; }

	public bool isWorkHumanOutside_ { get; private set; }

	public int workHumanDir1_ { get; private set; }

	public int workHumanDir2_ { get; private set; }

	public int workHumanDir3_ { get; private set; }

	public int workHumanDir4_ { get; private set; }

	public bool isBigPurchase_ { get; private set; }

	public int visitFukidashiRate_ { get; private set; }

	public int visitFukidashiId_ { get; private set; }

	public int workFukidashiRate_ { get; private set; }

	public int workFukidashiId_ { get; private set; }

	public int rebuildingModelId_ { get; private set; }

	public string resNight_ { get; private set; }

	public int nightImg_ { get; private set; }

	public int nightRotateImg_ { get; private set; }

	public int treeAgeMax_ { get; private set; }

	public string res2_ { get; private set; }

	public int treeAgeMaxMotion_ { get; private set; }

	public int treeAgeMaxImgId_ { get; private set; }

	public int harvestPeriod_ { get; private set; }

	public int harvestItem_ { get; private set; }

	public int hobbyDataId_ { get; private set; }

	public int[][] visitChemistryList_ { get; private set; }

	public int[] buildingTargetList_ { get; private set; }

	public int[] buildingTargetResultList_ { get; private set; }

	public string advice_ { get; private set; }

	public string intro_ { get; private set; }

	public bool isDummy_ { get; private set; }

	public override void NewGame()
	{
	}

	public static ChipModelData GetData(int id)
	{
		return null;
	}

	public static ChipModelData GetData(TYPE type, CATEGORY category)
	{
		return null;
	}

	public static ChipModelData GetSeaModel()
	{
		return null;
	}

	public bool isShape(SHAPE shape)
	{
		return false;
	}

	public bool isModelType(TYPE type)
	{
		return false;
	}

	public bool IsModelClassification(CLASSIFICATION classification)
	{
		return false;
	}

	public bool IsModelCategory(CATEGORY category)
	{
		return false;
	}

	public bool isHouse()
	{
		return false;
	}

	public bool IsBuilding()
	{
		return false;
	}

	public ChipModelData GetGroundInPreview()
	{
		return null;
	}

	public static ChipModelData GetEmptyHouseModel()
	{
		return null;
	}

	public bool NeedWay()
	{
		return false;
	}

	public int GetImageId()
	{
		return 0;
	}

	public int GetRotateImgId()
	{
		return 0;
	}

	public bool isPossibleRotate()
	{
		return false;
	}

	public bool HasBonusEffect()
	{
		return false;
	}

	public bool HasBonusEffect(AreaBonusData.TYPE bonusType)
	{
		return false;
	}

	public int GetBonusRange()
	{
		return 0;
	}

	public bool HasPosition()
	{
		return false;
	}

	public bool IsPossibleWork()
	{
		return false;
	}

	public bool IsPossibleVisit()
	{
		return false;
	}

	public int[] GetWorkHumanDirectList()
	{
		return null;
	}

	public int GetWorkHumanDir(int chipDir)
	{
		return 0;
	}

	public int[] GetVisitHumanDirectList()
	{
		return null;
	}

	public int GetVisitHumanDir(int chipDir)
	{
		return 0;
	}

	public int GetPrevSebId()
	{
		return 0;
	}

	public int[] GetProductIdList()
	{
		return null;
	}

	public bool IsWorkUntilNight()
	{
		return false;
	}

	public bool IsVisitType(ACTION_VISIT_TYPE type)
	{
		return false;
	}

	public int GetWorkCond(CitizenParamData.ID paramId)
	{
		return 0;
	}

	public MotionData.ID GetVisitMotionId()
	{
		return MotionData.ID.WALK;
	}

	public MotionData.ID GetWorkMotionId()
	{
		return MotionData.ID.WALK;
	}

	public bool HasTreeAgeMaxMotion()
	{
		return false;
	}

	public bool IsPossiblePet()
	{
		return false;
	}

	public bool HasHobby()
	{
		return false;
	}

	public bool IsHobby(int hobbyDataId)
	{
		return false;
	}

	public bool HasVisitPrice()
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

	public int GetRecruitSuccessRate(Citizen citizen)
	{
		return 0;
	}

	public bool IsRoadEffectType(ROAD_EFFECT_TYPE type)
	{
		return false;
	}

	public bool HasBuildingTarget()
	{
		return false;
	}

	public override BaseData Load(string data)
	{
		return null;
	}
}
