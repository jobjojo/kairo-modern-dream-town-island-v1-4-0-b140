using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Recruit : BaseGame, ISerializable
{
	public int frame_;

	public const int FRAME_MAX = 60;

	public CitizenData citizenData_;

	public CitizenData.AGE citizenAge_;

	public string citizenName_;

	public ChipModelData buildingModel_;

	public string buildingName_;

	public bool isSuccess_;

	public void Init(CitizenData citizenData, CitizenData.AGE citizenAge, string citizenName, ChipModelData buildingModel, string buildingName, bool isSuccess)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
