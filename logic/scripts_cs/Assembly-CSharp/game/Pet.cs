using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class Pet : Creature, ISerializable
{
	public enum MOTION
	{
		WALK = 0,
		WAIT = 1,
		SLEEP = 2,
		MAX = 3
	}

	public class Script : BaseGame, ISerializable
	{
		public enum ID
		{
			WAIT = 0,
			WALK = 1,
			HIDE = 2,
			VIEW = 3,
			DISAPPEAR = 4,
			SET_POS = 5,
			SET_GOAL = 6,
			SET_DIR = 7,
			STAY_HOME = 8,
			MOTION_WAIT = 9
		}

		public ID id_;

		public List<int> value_;

		public const int BACK_UP_MAX = 30;

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	[NonSerialized]
	public Psnger psnger_;

	public Res.RESHUMAN_SEB sebId_;

	public MOTION motion_;

	public List<Script> script_;

	public List<Script> bkScript_;

	public const int HEIGHT = 36;

	public const int WIDTH = 48;

	public void Init(int id)
	{
	}

	public void Init(int id, Psnger psnger)
	{
	}

	public override void Update()
	{
	}

	public override void Draw(Graphics g, float x, float y)
	{
	}

	public ProductData GetData()
	{
		return null;
	}

	public PetData GetPetData()
	{
		return null;
	}

	public MOTION GetDefaultMotion()
	{
		return MOTION.WALK;
	}

	public void StartMotion(MOTION motion, int wait = 0)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void AddScript(Script.ID id, int value = 0)
	{
	}

	public void AddScript(Script.ID id, List<int> value)
	{
	}

	private void ExecuteScript()
	{
	}

	private bool Script_Walk(int value)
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

	private bool Script_SetPos(List<int> value)
	{
		return false;
	}

	private bool Script_SetGoal(List<int> value)
	{
		return false;
	}

	private bool Script_SetDir(int value)
	{
		return false;
	}

	private bool Script_StayHome()
	{
		return false;
	}

	private bool Script_MotionWait()
	{
		return false;
	}
}
