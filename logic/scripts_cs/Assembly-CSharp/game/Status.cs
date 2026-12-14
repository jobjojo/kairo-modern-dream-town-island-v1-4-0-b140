using java.io;
using kairo.unity.util;

namespace game;

public class Status : BaseGame, ISerializable
{
	public class Param : BaseGame, ISerializable
	{
		public int value_;

		public int max_;

		public virtual void Serialize(OutputStream os)
		{
		}

		public virtual void Deserialize(InputStream stream)
		{
		}
	}

	public class Exp : BaseGame, ISerializable
	{
		public enum TYPE
		{
			A = 0,
			B = 1
		}

		public TYPE type_;

		public int baseValue_;

		public int value_;

		public Exp()
		{
		}

		public Exp(TYPE type, int baseValue)
		{
		}

		public int GetNextValue(float lv)
		{
			return 0;
		}

		public int GetNeedValue(int lv)
		{
			return 0;
		}

		public virtual void Serialize(OutputStream os)
		{
		}

		public virtual void Deserialize(InputStream stream)
		{
		}
	}

	public int id_;

	public int lv_;

	public Exp exp_;

	public const int LV_MAX = 99;

	public void Init(int id, Exp.TYPE expType, int expBaseValue, int lv = 1)
	{
	}

	public bool isLvMax()
	{
		return false;
	}

	public void LevelUp()
	{
	}

	public bool AddExp()
	{
		return false;
	}

	public void AddExp(int exp)
	{
	}

	public virtual void Serialize(OutputStream os)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}
}
