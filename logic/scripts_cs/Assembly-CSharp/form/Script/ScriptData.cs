using System.Collections.Generic;
using MyFormEditor;

namespace form.Script;

public class ScriptData
{
	public enum SEB_ID
	{
		NONE = -1,
		MAX = 0
	}

	public enum TYPE_ID
	{
		NONE = -1,
		MAX = 0
	}

	private static ScriptData instance_;

	public Dictionary<SEB_ID, SebAnimData> SebAnimData;

	public Dictionary<TYPE_ID, ScriptTypeData> ScriptTypeData;

	public static ScriptData GetInstance()
	{
		return null;
	}
}
