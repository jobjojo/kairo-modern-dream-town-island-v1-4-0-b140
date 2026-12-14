using System.Collections.Generic;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;

namespace game;

public class Ship : Creature, ISerializable
{
	public class Script : BaseGame, ISerializable
	{
		public enum ID
		{
			WAIT = 0,
			WALK = 1,
			HIDE = 2,
			VIEW = 3,
			DISAPPEAR = 4,
			MOORING = 5
		}

		public ID id_;

		public int value_;

		public const int BACK_UP_MAX = 30;

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public List<Script> script_;

	public List<Script> bkScript_;

	public static int WIDTH;

	public static int HEIGHT;

	public void Init(Map map, POS pos, int dir)
	{
	}

	public override void Update()
	{
	}

	public override void Draw(Graphics g, float x, float y)
	{
	}

	public void Move()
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

	public void AddScript(Script.ID id, int value = -1)
	{
	}

	private void ExecuteScript()
	{
	}

	private bool Script_Walk()
	{
		return false;
	}

	private bool Script_Wait(int value)
	{
		return false;
	}

	private bool Script_Hide(int value)
	{
		return false;
	}

	private bool Script_View(int value)
	{
		return false;
	}

	private bool Script_Disappear()
	{
		return false;
	}

	private bool Script_Mooring()
	{
		return false;
	}
}
