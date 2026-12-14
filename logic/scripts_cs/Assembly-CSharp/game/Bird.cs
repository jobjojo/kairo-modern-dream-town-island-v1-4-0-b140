using java.io;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class Bird : Creature, ISerializable
{
	private int imgId_;

	private int seCount_;

	private Res.RESGAME_IMG[] IMG_ID_LIST;

	private const int FLY_SPEED = 2;

	public void Init(Map map)
	{
	}

	public override void Update()
	{
	}

	public override void Draw(Graphics g, float x, float y)
	{
	}

	public void Fly()
	{
	}

	private void InitPos(POS pos)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
