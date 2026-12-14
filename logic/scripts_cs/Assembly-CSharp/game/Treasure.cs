using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Treasure : BaseGame, ISerializable
{
	public ItemData itemData_;

	public int num_;

	public ChipModelData modelData_;

	public void Init(ItemData itemData, int num, ChipModelData modelData)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
