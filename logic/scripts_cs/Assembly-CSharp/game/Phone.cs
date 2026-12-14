using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Phone : BaseGame, ISerializable
{
	public enum STATE
	{
		NONE = -1,
		INVITE = 0,
		RINGING = 1,
		INVITE_200_OK = 2,
		ACK = 3,
		RTP = 4,
		BYE = 5,
		BYE_200_OK = 6
	}

	public enum RTP_ID
	{
		NONE = 0,
		A_1_S = 1,
		A_1_E = 2,
		B_1_S = 3,
		B_1_E = 4,
		A_2_S = 5,
		A_2_E = 6,
		B_2_S = 7,
		B_2_E = 8,
		MAX = 9
	}

	public class Caller : BaseGame, ISerializable
	{
		public CitizenData data_;

		public string citizenId_;

		public CitizenData.AGE age_;

		public Citizen.Param param_;

		public bool bye_;

		public void Init(CitizenData data, string citizenId, CitizenData.AGE age, Citizen.Param param)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public bool delete_;

	public List<Caller> callerList_;

	public STATE state_;

	public int frame_;

	public RTP_ID rtpId_;

	public void Init(CitizenData data, string citizenId, CitizenData.AGE age, Citizen.Param param, CitizenData data2, string citizenId2, CitizenData.AGE age2, Citizen.Param param2)
	{
	}

	public void _update()
	{
	}

	public bool IsState(STATE state)
	{
		return false;
	}

	public bool Contains(string citizenId)
	{
		return false;
	}

	public bool IsReceiver(string citizenId)
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
