using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Loop : BaseGame, ISerializable
{
	public List<CitizenData> citizenDataList_;

	public List<PreCitizen> preCitizenList_;

	public List<ChipModel> chipModelList_;

	public long money_;

	public List<Point> pointList_;

	public List<Item> itemList_;

	public List<Rebuilding> rebuildingList_;

	public List<Matching> matchingList_;

	public void Save()
	{
	}

	public void Restore()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
