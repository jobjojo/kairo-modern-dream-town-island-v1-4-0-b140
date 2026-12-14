using System.Collections.Generic;

namespace MyFormEditor;

public class SoftLabel
{
	public enum SOFT
	{
		NONE = 0,
		KETTEI = 1,
		SYURYOU = 2,
		MODORU = 3,
		HAI = 4,
		IIE = 5,
		KAKUNIN = 6,
		SAVE = 7,
		MENU = 8,
		PASSWORD = 9,
		RENAME = 10,
		SETTING = 11,
		SITE = 12,
		GO = 13,
		NEXT = 14,
		OK = 15,
		ITEM = 16,
		OPEN = 17,
		EDIT = 18,
		BONUS = 19,
		AFTER = 20,
		SUPPORT = 21,
		RESTORE = 22,
		OMAKASE = 23,
		ALL = 24,
		REMOVAL = 25,
		DISMISSAL = 26,
		RIYOU_KIYAKU = 27,
		KIRIKAE = 28,
		SKIP = 29,
		DELETE = 30,
		LIST = 31,
		SORT = 32,
		STAFF_ROOM = 33,
		PREDICTION = 34,
		DETAILS = 35,
		HISTORY = 36,
		FOCUS = 37,
		REBUILD = 38,
		RETIRE = 39,
		AREA_BONUS = 40,
		COMMAND = 41,
		CANCEL = 42,
		MAX = 43
	}

	public static readonly Dictionary<SOFT, string> softLabels_;
}
