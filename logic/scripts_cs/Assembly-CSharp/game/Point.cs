using data;
using java.io;
using kairo.unity.form;
using kairo.unity.util;

namespace game;

public class Point : BaseGame, ISerializable
{
	public PointData data_;

	public int value_;

	public int monthlyValue_;

	public const int VALUE_MAX = 9999;

	public void Init(PointData data)
	{
	}

	public void _executeMonthlyEvent()
	{
	}

	public void AddMonthlyValue(int value)
	{
	}

	public void AddValue(int value)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void ExecuteMonthlyEvent()
	{
	}

	public static void ExecuteUsePointError(FormBase form)
	{
	}
}
