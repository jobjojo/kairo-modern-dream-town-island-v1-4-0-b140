using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Mission : BaseGame, ISerializable
{
	public enum STAT
	{
		NONE = 0,
		RUNNING = 1
	}

	public MissionData data_;

	public bool isNew_;

	public bool isFind_;

	public int time_;

	public int rebootTime_;

	public bool isReady_;

	public STAT state_;

	public bool isComplete_;

	public int frame_;

	public void Init(MissionData data)
	{
	}

	public void _update()
	{
	}

	public void _executeDailyEvent()
	{
	}

	public string GetName()
	{
		return null;
	}

	public void Find()
	{
	}

	public bool CheckTerm()
	{
		return false;
	}

	public void StartMission()
	{
	}

	public float GetTimeProgress()
	{
		return 0f;
	}

	public void ResetMission()
	{
	}

	public void Complete()
	{
	}

	public int GetRebootTimeMax()
	{
		return 0;
	}

	public int GetTimeMax()
	{
		return 0;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static List<Mission> GetMissionList()
	{
		return null;
	}

	public static void Update()
	{
	}

	public static void ExecuteDailyEvent()
	{
	}

	public static bool IsMissionMax()
	{
		return false;
	}

	public static int GetMissionMax()
	{
		return 0;
	}

	public static int GetMissionRemine()
	{
		return 0;
	}

	public static List<Mission> GetRunningList()
	{
		return null;
	}
}
