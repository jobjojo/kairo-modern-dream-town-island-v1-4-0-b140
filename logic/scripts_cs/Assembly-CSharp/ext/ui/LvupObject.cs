using java.io;

namespace ext.ui;

public class LvupObject
{
	public delegate int LvMax();

	public delegate long LvExp(int lv);

	public int lv_;

	public long exp_;

	public LvMax lvMax_;

	public LvExp lvExp_;

	public void SetLvMax(LvMax lvMax)
	{
	}

	public void SetLvExp(LvExp lvExp)
	{
	}

	public bool IsLvMax()
	{
		return false;
	}

	public int AddExp(int exp)
	{
		return 0;
	}

	public int GetExpLv()
	{
		return 0;
	}

	public int GetNextExpRatio()
	{
		return 0;
	}

	public long GetNextExp()
	{
		return 0L;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream ism)
	{
	}
}
