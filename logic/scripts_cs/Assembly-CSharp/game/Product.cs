using data;
using java.io;
using kairo.unity.util;

namespace game;

public class Product : BaseGame, ISerializable
{
	public ProductData data_;

	public bool isFind_;

	public void Init(ProductData data)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
