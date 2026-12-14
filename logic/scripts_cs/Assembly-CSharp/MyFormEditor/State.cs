using System;

namespace MyFormEditor;

public class State<T> where T : struct
{
	private bool initFlag_;

	private T id_;

	public int counter_;

	public int counterMax_;

	public State()
	{
	}

	public State(T id)
	{
	}

	public bool Update()
	{
		return false;
	}

	public void Set(T id)
	{
	}

	public void Set()
	{
	}

	public bool Wait(int waitFrame)
	{
		return false;
	}

	public T Get()
	{
		return default;
	}

	public bool IsInit(bool changeFlag = true)
	{
		return false;
	}

	public void SaveOrLoad(IDisposable stream)
	{
	}
}
