using System;
using java.io;
using kairo.unity.util;
using main;

namespace data;

public abstract class BaseData : ISerializable
{
	protected static AppData apdat_;

	[NonSerialized]
	public int id_;

	[NonSerialized]
	public int flag_;

	public int id
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	public int flag
	{
		get
		{
			return 0;
		}
		protected set
		{
		}
	}

	public static string GetReplaceWords(string[] replaceWordList)
	{
		return null;
	}

	private void OnCreate()
	{
	}

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public BaseData()
	{
	}

	public virtual BaseData Load(string data)
	{
		return null;
	}

	public virtual void NewGame()
	{
	}

	public bool Check(int bit)
	{
		return false;
	}
}
