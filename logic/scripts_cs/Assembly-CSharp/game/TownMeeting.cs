using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class TownMeeting : BaseGame, ISerializable
{
	public TownMeetingData data_;

	public bool isNew_;

	public bool isFind_;

	public bool isExecuted_;

	public int momentum_;

	[NonSerialized]
	private long randSeed_;

	public void Init(TownMeetingData data)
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

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void ExecuteHourlyEvent()
	{
	}

	public static List<TownMeeting> GetTownMeetingList()
	{
		return null;
	}

	public static List<Citizen> GetCitienList()
	{
		return null;
	}

	public string GetResultText(Citizen[] citizens, out string debugText, bool forFukidashi = false)
	{
		debugText = null;
		return null;
	}
}
