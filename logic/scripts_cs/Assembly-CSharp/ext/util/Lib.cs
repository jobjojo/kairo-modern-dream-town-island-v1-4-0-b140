using System;
using System.Collections;
using System.Collections.Generic;
using MyFormEditor;
using data;
using form;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace ext.util;

public class Lib
{
	public delegate double SortJudge(object obj);

	public delegate int DrawWaveFunc(float x, float y);

	public delegate void DrawScaleCenterRender(float x, float y);

	private class CornerImg
	{
		public Image img_;

		public int color1_;

		public int color2_;

		public int color3_;

		public CornerImg(int color1, int color2, int color3)
		{
		}

		public void FirstRender()
		{
		}
	}

	public class Variator
	{
		[Flags]
		public enum OptionFlags
		{
			None = 0,
			Yellow = 1
		}

		private const int IDLE_SPAN = 10;

		private const int MOVE_SPAN = 20;

		private const int FADE_SPAN = 5;

		private const int FIX_SPAN = 40;

		private const int TOTAL_SPAN = 70;

		private OptionFlags optionFlags_;

		private int[,] values_;

		private int[] currentValues_;

		private int[] plusValues_;

		private bool visible_;

		private int delay_;

		private int seNo_;

		public int Count { get; private set; }

		public int PosY { get; private set; }

		public int Alpha { get; private set; }

		public int[] CurrentValues => null;

		public int[] PlusValues => null;

		public bool IsPlusVisible => false;

		public int ValueLength => 0;

		public int TotalSpan => 0;

		public void Start(int[,] values, int delay = 0, int seNo = -1, OptionFlags optionFlags = OptionFlags.None)
		{
		}

		public void Fix()
		{
		}

		public void Stop()
		{
		}

		public void Update()
		{
		}

		public bool DrawPlus(Graphics g, int basex, int basey, int id, int imgId = -1, int val = 0)
		{
			return false;
		}
	}

	private static AppData apdat_;

	public const sbyte ERR_NUM = -1;

	public const sbyte NO = 1;

	public const sbyte YES = 0;

	public static SecureString host_;

	private static long processTime_;

	private static Vector<object[]> calTime_;

	private static int[] getTimeSplit_;

	public const int COMPARA_OVER_UP = 0;

	public const int COMPARA_OVER = 1;

	public const int COMPARA_UNDER = 2;

	public const int COMPARA_LESS = 3;

	public const int COMPARA_EQUAL = 4;

	public const int COMPARA_NOT_EQUAL = 5;

	public static string[] COMPARA_LIST;

	public const int COL_RND = 0;

	public const int COL_ADD = 1;

	public const int COL_SUB = 2;

	public const int COL_MUL = 3;

	public const int COL_DIV = 4;

	public const int COL_MOD = 5;

	public const sbyte DIR_UP = 0;

	public const sbyte DIR_RIGHT = 1;

	public const sbyte DIR_DOWN = 2;

	public const sbyte DIR_LEFT = 3;

	public static int[][] DIR_LIST;

	public static int[] DIR_BITS;

	public static string[] DIR_STR;

	public const sbyte DIR_EX_RIGHT_UP = 0;

	public const sbyte DIR_EX_RIGHT_DOWN = 1;

	public const sbyte DIR_EX_LEFT_DOWN = 2;

	public const sbyte DIR_EX_LEFT_UP = 3;

	public static int[][] DIR_EX_LIST;

	private static int[] sin_angle;

	private static JRandom random_;

	private static long nextTime_;

	private static int fpsCount_;

	private static int skipFps_;

	private static int fpsAveFocus_;

	private static int[] fpsAve_;

	private static bool frameSkip_;

	private static int aveFps_;

	private static int skipCount_;

	private static int frameSkipCount_;

	private static int[] frameSkipList_;

	private const int BUILD_TIMESTAMP_ALLOW = 21600;

	private static int[] drawAnchorSebTmp_;

	public static int FLIP_HORIZONTAL;

	public static int FLIP_VERTICAL;

	public static int FLIP_ROTATE;

	public static int callCount_;

	private static List<CornerImg> cornerImgList_;

	private static int[][][] CornerTable;

	private static int[] clipAreaTmp_;

	private static int[] getGradationColorTmp_;

	private static int[] anchor_tmp;

	private static int quickSortBufferSize_;

	private static List<int[]> quickSortBuffer_;

	private static float[][] getHitLineArc_tmp;

	private static float[][] isContainPoint_vec1;

	private static float[][] isContainPoint_vec2;

	private static float[] getTriangleCenter_tmp;

	private static float[] getNormalVector_tmp;

	private static int[] getCrossPlane_result;

	private static Vector3D vecToAngle_tmp1;

	private static Vector3D vecToAngle_tmp2;

	private static float[] rotatePoint_result;

	private static int[] getBoundingRect_result;

	private static long[] measureMemoryList_;

	public static void BeginSample(string tag)
	{
	}

	public static void EndSample()
	{
	}

	public static void LoadCount()
	{
	}

	public static void LoadEnd()
	{
	}

	public static void Setup(AppData apdat)
	{
	}

	public static void process()
	{
	}

	public static string CommaMoney(long value)
	{
		return null;
	}

	public static int GetLvParam(int lv, int lvMax, int def, int max)
	{
		return 0;
	}

	public static SubForm CreateTutorial(string text)
	{
		return null;
	}

	public static List<T> Sort<T>(bool upsort, List<T> list, SortJudge judge)
	{
		return null;
	}

	public static int[][][] GetCopySeb(Seb seb)
	{
		return null;
	}

	public static int GetSoundCurrentPosition(int bgm)
	{
		return 0;
	}

	public static void StartCalTime()
	{
	}

	public static void CheckCalTime(string tag)
	{
	}

	public static void ShowCalTime(Graphics g, int x, int y)
	{
	}

	public static bool IsInstalledApplication(string appID)
	{
		return false;
	}

	public static void OpenNotesPage(FormBase form)
	{
	}

	public static string GetPlatform()
	{
		return null;
	}

	public static string GetNotesUrl()
	{
		return null;
	}

	public static string GetFAQUrl()
	{
		return null;
	}

	public static string GetDeclinedPaymentsUrl()
	{
		return null;
	}

	public static void SetHost(string host)
	{
	}

	public static byte[] ConnectPHP(string cgi)
	{
		return null;
	}

	public static void SetFontSize(Graphics g, int size)
	{
	}

	public static void SetFontSize(Graphics g, Font f, int size)
	{
	}

	public static string GetYesNoStr(sbyte flag)
	{
		return null;
	}

	public static int TagStringWidth(Graphics g, string value, string args = "")
	{
		return 0;
	}

	public static int TagStringWidth(Font font, string value, string args = "")
	{
		return 0;
	}

	public static string GetEraseTagStr(string value, string args = "")
	{
		return null;
	}

	public static int DrawTagString(Graphics g, string s, int x, int y, int color, int anchor)
	{
		return 0;
	}

	public static int[] GetTimeSplit(long time)
	{
		return null;
	}

	public static string GetTimeStr(long time)
	{
		return null;
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}

	public static int Col(int ope, int original, int value)
	{
		return 0;
	}

	public static string GetDIRString(int dir)
	{
		return null;
	}

	public static int Pow(int loop, int value)
	{
		return 0;
	}

	public static void Gc()
	{
	}

	public static int Bezier(long x1, long x2, long x3, int t)
	{
		return 0;
	}

	public static bool CheckHitPointRect2(int x, int y, int rcx, int rcy, int rcw, int rch)
	{
		return false;
	}

	public static void ShowDialog(string str)
	{
	}

	public static void Log(object obj)
	{
	}

	public static void Log(long val)
	{
	}

	public static void Log()
	{
	}

	public static void Log(string str)
	{
	}

	public static sbyte GetDir(int x, int y)
	{
		return 0;
	}

	public static bool BitCheck(long value, long bit)
	{
		return false;
	}

	public static int BitON(int value, int bit)
	{
		return 0;
	}

	public static int BitOFF(int value, int bit)
	{
		return 0;
	}

	public static int GetPageMax(int size, int onePageMax)
	{
		return 0;
	}

	public static int GetRatioValue(int value, int minRatio, int maxRatio)
	{
		return 0;
	}

	public static int GetRatio(double now, double max)
	{
		return 0;
	}

	public static int GetRatio(long now, long max)
	{
		return 0;
	}

	public static int GetRatio(double now, double max, int range)
	{
		return 0;
	}

	public static int GetRatio(long now, long max, int range)
	{
		return 0;
	}

	public static int GetNumWidth(long num)
	{
		return 0;
	}

	public static long Length(long x1, long y1, long x2, long y2)
	{
		return 0L;
	}

	public static float Length(float x1, float y1, float x2, float y2)
	{
		return 0f;
	}

	public static void arrayChange(Vector list, int index1, int index2)
	{
	}

	public static int[] GetCopyIntArray(int[] ary)
	{
		return null;
	}

	public static float Sin(int angle)
	{
		return 0f;
	}

	public static float Cos(int angle)
	{
		return 0f;
	}

	public static int Asin(float value)
	{
		return 0;
	}

	public static double GetDegree(double x, double y, double x2, double y2)
	{
		return 0.0;
	}

	public static void setCalendar(JCalendar cal, int year, int month, int day, int hour, int min, int sec)
	{
	}

	private static int GetRand(int range)
	{
		return 0;
	}

	public static int Random(int range)
	{
		return 0;
	}

	public static T Random<T>(Array ary)
	{
		return default;
	}

	public static T Random<T>(List<T> list)
	{
		return default;
	}

	public static int GetRand(int range1, int range2)
	{
		return 0;
	}

	public static int GetRand(int[] range)
	{
		return 0;
	}

	public static int[] GetRandTable(int max)
	{
		return null;
	}

	public static int[] GetRandTable(int min, int max)
	{
		return null;
	}

	public static long GetRandSeed()
	{
		return 0L;
	}

	public static void SetRandSeed(long seed)
	{
	}

	public static bool CheckLength(bool[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(bool[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(object[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(short[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(sbyte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(sbyte[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(byte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(byte[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(Vector ary, int index)
	{
		return false;
	}

	public static bool CheckLength(object[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength<T>(Vector<T> ary, int index)
	{
		return false;
	}

	public static bool CheckLength<T>(List<T> ary, int index)
	{
		return false;
	}

	public static bool CheckLength<T>(CacheArray<T> ary, int index)
	{
		return false;
	}

	public static void WriteIntArray(OutputStream os, int[] ary)
	{
	}

	public static void WriteIntList(OutputStream os, List<int> ary)
	{
	}

	public static void WriteExIntArray(OutputStream os, SecureInt[] ary)
	{
	}

	public static int[] ReadIntArray(InputStream var_in)
	{
		return null;
	}

	public static List<int> ReadIntList(InputStream var_in)
	{
		return null;
	}

	public static SecureInt[] ReadExIntArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteIntDoubleArray(OutputStream var_out, int[][] array)
	{
	}

	public static int[][] ReadIntDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongArray(OutputStream var_out, long[] ary)
	{
	}

	public static void WriteExLongArray(OutputStream var_out, SecureLong[] ary)
	{
	}

	public static long[] ReadLongArray(InputStream var_in)
	{
		return null;
	}

	public static SecureLong[] ReadExLongArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongDoubleArray(OutputStream var_out, long[][] ary)
	{
	}

	public static long[][] ReadLongDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteByteArray(OutputStream os, sbyte[] ary)
	{
	}

	public static sbyte[] ReadByteArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteByteDoubleArray(OutputStream os, sbyte[][] ary)
	{
	}

	public static sbyte[][] ReadByteDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteShortArray(OutputStream os, short[] ary)
	{
	}

	public static short[] ReadShortArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteIntArrayLength(OutputStream os, int[] ary)
	{
	}

	public static int[] ReadIntArrayLength(InputStream var_in, int[] def)
	{
		return null;
	}

	public static string ConvBlockWord(string str)
	{
		return null;
	}

	public static void InitFpsBoost()
	{
	}

	public static int GetFpsSkipNum()
	{
		return 0;
	}

	public static bool CheckFpsBoost()
	{
		return false;
	}

	public static void OpenGooglePlayBrowser(string destPackageName, string srcPackageName, string referrerName)
	{
	}

	public static void OpenAmazonStoreBrowser(string destPackageName, string srcPackageName, string referrerName)
	{
	}

	public static bool IsIllegalBuildTime()
	{
		return false;
	}

	public static long GetApkBuildTime()
	{
		return 0L;
	}

	public static string FormatDateString(long timeVal)
	{
		return null;
	}

	public static void GC()
	{
	}

	public static void FillBox(Graphics g, int x, int y, int w, int h, params int[] colors)
	{
	}

	public static bool IsLowBit(Graphics g)
	{
		return false;
	}

	public static void DrawWave(Graphics g, float x, float y, int[] table, int frame, int interval, params DrawWaveFunc[] draw)
	{
	}

	public static void DrawScaleCenter(Graphics g, float boxX, float boxY, int boxW, int boxH, int objW, int objH, float mul, DrawScaleCenterRender render)
	{
	}

	public static void FillFade(Graphics g, int frame, int length)
	{
	}

	public static void DrawSebUV(Graphics g, ResourceManager res, int seb, float x, float y, int imgU, int imgV, int flip = 0, Image img = null)
	{
	}

	public static void DrawSprite(Graphics g, ResourceManager res, int[] sp, float x, float y, float spScale = 1f)
	{
	}

	public static void DrawSprite(Graphics g, Image img, int[] sp, float x, float y, float spScale = 1f)
	{
	}

	public static void drawClipSeb(Graphics g, ResourceManager res, int x, int y, int seb, int frame)
	{
	}

	public static void drawTranslateSeb(Graphics g, ResourceManager res, int seb, int frame)
	{
	}

	public static void DrawTime(Graphics g, int x, int y, long sec, bool blue)
	{
	}

	public static int[] DrawAnchorSeb(Graphics g, ResourceManager res, int x, int y, int seb, int anchor)
	{
		return null;
	}

	public static int[] DrawAnchorSeb(Graphics g, ResourceManager res, int x, int y, int seb, int frame, int anchor)
	{
		return null;
	}

	public static int[] DrawAnchorSeb(Graphics g, ResourceManager res, int x, int y, int seb, int frame, int layer, int anchor)
	{
		return null;
	}

	public static void DrawSlashShining(Graphics g, ResourceManager res, int x, int y, int seb, int frame, int shineW, int moveX)
	{
	}

	public static void DrawSlashShiningImg(Graphics g, Image img, int x, int y, int shineW, int moveX)
	{
	}

	public static void DrawSlashShiningImg(Graphics g, Image img, int x, int y, int u, int v, int w, int h, int shineW, int moveX)
	{
	}

	public static void DrawRotate(Graphics g, ResourceManager res, float x, float y, int seb, int frame, float scale, int rotateMode, float angle)
	{
	}

	public static void DrawRotateImage(Graphics g, Image img, float x, float y, int u, int v, int w, int h, int rotateMode, float angle)
	{
	}

	public static void DrawRotateImage(Graphics g, Image img, float x, float y, int u, int v, int w, int h, int rotateMode, float angle, float scale)
	{
	}

	public static void DrawScaleSeb(Graphics g, ResourceManager res, float x, float y, int seb, int frame, float scale)
	{
	}

	public static void DrawScaleSeb(Graphics g, ResourceManager res, float x, float y, int seb, int frame, float scaleW, float scaleH)
	{
	}

	public static void DrawScaleSeb(Graphics g, ResourceManager res, float x, float y, int seb, int frame, int layer, float scaleW, float scaleH)
	{
	}

	public static void DrawCenterSeb(Graphics g, ResourceManager res, int x, int y, int w, int h, int seb, int frame)
	{
	}

	public static void DrawMater(Graphics g, int sebID, float x, float y, int ratio, int[] blendColor = null)
	{
	}

	public static void DrawMater(Graphics g, ResourceManager res, int sebID, float x, float y, int ratio, int[] blendColor = null)
	{
	}

	public static void DrawMaterReverse(Graphics g, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawMaterReverse(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawMaterV(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawWide(Graphics g, ResourceManager res, int seb, int x, int y, int width)
	{
	}

	public static void DrawWide(Graphics g, ResourceManager res, int seb, int x, int y, int width, int anchor)
	{
	}

	public static void DrawWide(Graphics g, ResourceManager res, int seb, int x, int y, int width, int height, int anchor, int layer = 0)
	{
	}

	public static void DrawHeight(Graphics g, ResourceManager res, int seb, int x, int y, int height)
	{
	}

	public static void DrawRepeat(Graphics g, ResourceManager res, int seb, int x, int y, int w)
	{
	}

	public static void DrawRepeatBox(Graphics g, ResourceManager res, int sebID, float x, float y, int w, int h, float scale = 1f)
	{
	}

	public static void DrawRepeat(Graphics g, Image[] img, Seb seb, float x, float y, int imgOff, int imgH, int cenW, float scale = 1f)
	{
	}

	public static void DrawMoveBack(Graphics g, int x, int y, int w, int h, ResourceManager res, int seb, int frame, int sx, int sy)
	{
	}

	public static void DrawRoundBox(Graphics g, int x, int y, int w, int h, int color1, int color2, int color3)
	{
	}

	private static CornerImg GetCornerImg(int color1, int color2, int color3)
	{
		return null;
	}

	public static void DrawCorner(Graphics g, int x, int y, int frame, int color1, int color2, int color3)
	{
	}

	public static void DrawBox(Graphics g, float x, float y, float w, float h, int[] color)
	{
	}

	public static void DrawBox(Graphics g, float x, float y, float w, float h, int[] color, int shadow)
	{
	}

	public static void DrawShadowString(Graphics g, string text, int x, int y, int anchor, int mainColor, int shadowColor)
	{
	}

	public static void DrawStringBold(Graphics g, string text, float x, float y, int anchor, int[] color)
	{
	}

	public static void DrawLine(Graphics g, float x1, float y1, float x2, float y2)
	{
	}

	public static int[] ClipArea(Graphics g, float x, float y, float w, float h)
	{
		return null;
	}

	public static int[] ClipArea(float clipX, float clipY, float clipW, float clipH, float x, float y, float w, float h)
	{
		return null;
	}

	public static void SetAlpha(Graphics g, int alpha)
	{
	}

	public static void SetHalfDarkAlpha(Graphics g)
	{
	}

	public static void ClearAlpha(Graphics g)
	{
	}

	public static void SetCenterOrigin(Graphics g)
	{
	}

	public static void SetCenterOrigin(Graphics g, int width, int height)
	{
	}

	public static void FillGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static void FillGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step, int maxRatio)
	{
	}

	public static void FillGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step, int maxRatio, bool reverse)
	{
	}

	public static void FillCenterGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static void FillCenterGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step, int maxRatio)
	{
	}

	public static void FillGradationRectU(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static int[] GetGradationColor(int startColor, int endColor, int ratio)
	{
		return null;
	}

	public static void DrawBrokenLine(Graphics g, int x, int y, int w, int step)
	{
	}

	public static int[] FillString(Graphics g, string s, int fontColor, int backColor, int x, int y, int anchor)
	{
		return null;
	}

	public static int[] GetAnchorPos(int x, int y, int objW, int objH, int anchor)
	{
		return null;
	}

	public static void DrawString2(Graphics g, string text, int x, int y, int anchor, int lineSpace)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2, int size)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2, int ofx, int ofy)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2, int ofx, int ofy, int size)
	{
	}

	public static void FillCross(Graphics g, int x, int y, int w, int h, int lineColor, int startColor, int endColor)
	{
	}

	public static void SetColor(Graphics g, int color)
	{
	}

	public static void SetGraphicsColor(Graphics g, int color)
	{
	}

	public static int GetColorOfRGB(int r, int g, int b)
	{
		return 0;
	}

	public static void SetBlendColor(Graphics g, int cr, int cg, int cb)
	{
	}

	public static void ClearBlendColor(Graphics g)
	{
	}

	public static void FillRect(Graphics g, float x, float y, float w, float h)
	{
	}

	public static void DrawRect(Graphics g, float x, float y, float w, float h)
	{
	}

	public static void QuickSort(long[] buf, int size, int[][] obj)
	{
	}

	private static void PushQuickSortBuffer(int v1, int v2)
	{
	}

	private static int[] PopQuickSortBuffer()
	{
		return null;
	}

	public static bool CheckHitLineArc(float x1, float y1, float x2, float y2, float cx, float cy, float cr, float startAngle, float arcAngle)
	{
		return false;
	}

	public static bool CheckHitLineArc(float x1, float y1, float x2, float y2, float cx, float cy, float cr, float startAngle, float arcAngle, Vector3D cross)
	{
		return false;
	}

	public static bool CheckHitLineArc(float x1, float y1, float x2, float y2, float cx, float cy, float cr, float arc1x, float arc1y, float arc2x, float arc2y)
	{
		return false;
	}

	public static bool CheckHitLineArc(float x1, float y1, float x2, float y2, float cx, float cy, float cr, float arc1x, float arc1y, float arc2x, float arc2y, Vector3D cross)
	{
		return false;
	}

	public static bool CheckHitCircle(float x1, float y1, float vx1, float vy1, float radius1, float x2, float y2, float vx2, float vy2, float radius2)
	{
		return false;
	}

	public static bool CheckHitCircle(float x1, float y1, float vx1, float vy1, float radius1, float x2, float y2, float vx2, float vy2, float radius2, Vector3D cross)
	{
		return false;
	}

	public static int GetCircularDifference(int v1, int v2, int max)
	{
		return 0;
	}

	public static float GetCircularDifference(float v1, float v2, float max)
	{
		return 0f;
	}

	public static void ArrayInit(sbyte[] list, sbyte value)
	{
	}

	public static void ArrayInit(byte[] list, byte value)
	{
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayInit(short[] list, short value)
	{
	}

	public static void ArrayInit(long[] list, long value)
	{
	}

	public static void ArrayInit(int[][] list, int value)
	{
	}

	public static void ArrayInit(long[][] list, long value)
	{
	}

	public static void ArrayInit(bool[] list, bool value)
	{
	}

	public static void ArrayInit(bool[][] list, bool value)
	{
	}

	public static void ArrayInit(int[][][] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(short[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(long[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(float[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(bool[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(object[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(Vector list, int index1, int index2)
	{
	}

	public static void ArrayChange(FastVector list, int index1, int index2)
	{
	}

	public static void ArrayChange(IList list, int index1, int index2)
	{
	}

	public static int[] ArrayCopy(int[] list)
	{
		return null;
	}

	public static short[] ArrayCopy(short[] list)
	{
		return null;
	}

	public static long[] ArrayCopy(long[] list)
	{
		return null;
	}

	public static float[] ArrayCopy(float[] list)
	{
		return null;
	}

	public static bool[] ArrayCopy(bool[] list)
	{
		return null;
	}

	public static float[][] ArrayCopy(float[][] list)
	{
		return null;
	}

	public static int[][] ArrayCopy(int[][] list)
	{
		return null;
	}

	public static int[][][] ArrayCopy(int[][][] list)
	{
		return null;
	}

	public static int[][][][] ArrayCopy(int[][][][] list)
	{
		return null;
	}

	public static string[] ArrayCopy(string[] list)
	{
		return null;
	}

	public static int[] ArrayRemove(int[] list, int index)
	{
		return null;
	}

	public static int[] ArrayExpand(int[] list, int newLength)
	{
		return null;
	}

	public static int[] ArrayExpand(int[] list, int newLength, int value)
	{
		return null;
	}

	public static int[] ArrayShift(int[] list, bool shiftRight, int value)
	{
		return null;
	}

	public static int Search(int[] array, int key, int offset = 0, int length = -1)
	{
		return 0;
	}

	public static int SearchLast(int[] array, int key)
	{
		return 0;
	}

	public static int Search(short[] array, short key, int offset = 0, int length = -1)
	{
		return 0;
	}

	public static int Search(string[] array, string key, int offset = 0, int length = -1)
	{
		return 0;
	}

	public static int Search(object[] array, object key, int offset = 0, int length = -1)
	{
		return 0;
	}

	public static int RandomChoice(int[] ratio)
	{
		return 0;
	}

	public static int RandomChoice(int[] ratio, int ratioTotal)
	{
		return 0;
	}

	public static void Randomize(long seed)
	{
	}

	public static short[] GetShortArray(string src)
	{
		return null;
	}

	public static byte[] GetByteArray(string src)
	{
		return null;
	}

	public static sbyte[] GetSByteArray(string src)
	{
		return null;
	}

	public static int[] GetIntArray(string src)
	{
		return null;
	}

	public static short[][] GetShort2Array(string src)
	{
		return null;
	}

	public static int[][] GetInt2Array(string src)
	{
		return null;
	}

	public static int[][][] GetInt3Array(string src)
	{
		return null;
	}

	public static int[][][][] GetInt4Array(string src)
	{
		return null;
	}

	public static byte[] BooleanToByteArray(bool[] bools)
	{
		return null;
	}

	public static bool[] SbyteArrayToBoolean(byte[] src)
	{
		return null;
	}

	public static bool[] SbyteArrayToBoolean(byte[] src, int size)
	{
		return null;
	}

	public static byte[] IntToByteArray(int[] ints)
	{
		return null;
	}

	public static int[] SbyteArrayToInt(byte[] src)
	{
		return null;
	}

	public static int[] SbyteArrayToInt(byte[] src, int size)
	{
		return null;
	}

	public static int SearchInteger(int[] array, int key)
	{
		return 0;
	}

	public static int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public static long Sum(long[] list)
	{
		return 0L;
	}

	public static int Sum(int[] list)
	{
		return 0;
	}

	public static int Avg(int[] list)
	{
		return 0;
	}

	public static int Around(float v)
	{
		return 0;
	}

	public static bool IsContainPoint(float[] points, int count, float x, float z)
	{
		return false;
	}

	public static bool CheckContainPolygons(float[] points1, int count1, float[] points2, int count2)
	{
		return false;
	}

	public static bool CheckHitLines(float[] points1, int count1, float[] points2, int count2)
	{
		return false;
	}

	public static float[] GetTriangleCenter(float x1, float y1, float x2, float y2, float x3, float y3)
	{
		return null;
	}

	public static bool CheckHitLinePlane(float a1x, float a1y, float a2x, float a2y, float b1x, float b1y, float b2x, float b2y)
	{
		return false;
	}

	public static bool CheckHitLinePoint(int x, int y, int x1, int y1, int x2, int y2)
	{
		return false;
	}

	public static float[] GetNormalVector(float x1, float y1, float x2, float y2)
	{
		return null;
	}

	public static bool CheckHitCylinder(float x, float y, float vx, float vy, float r, float px, float py)
	{
		return false;
	}

	public static float GetDistanceSq(float x1, float y1, float x2, float y2)
	{
		return 0f;
	}

	public static int Easing2(int v0, int v1, int length, int frame, int edging)
	{
		return 0;
	}

	public static float Easing2(float v0, float v1, float length, float frame, float edging)
	{
		return 0f;
	}

	public static int[] GetCrossIsometriPlane(int a1x, int a1y, int a2x, int a2y, int px, int py)
	{
		return null;
	}

	public static int GetNumFigures(long value)
	{
		return 0;
	}

	public static float VecToAngle(float x1, float y1, float z1, float x2, float y2, float z2)
	{
		return 0f;
	}

	public static string GetFileName(string path)
	{
		return null;
	}

	public static string GetFileNameWithoutExtension(string path)
	{
		return null;
	}

	public static string GetDirectoryName(string path)
	{
		return null;
	}

	public static string[] AdjustIndexedFileList(string[] filelist)
	{
		return null;
	}

	public static float GetVectorScaleSq(float[] vec)
	{
		return 0f;
	}

	public static float GetVectorScale(float[] vec)
	{
		return 0f;
	}

	public static float AdjustAngle(float angle)
	{
		return 0f;
	}

	public static int AdjustAngle(int angle)
	{
		return 0;
	}

	public static float[] RotatePoint(float x, float y, float angle)
	{
		return null;
	}

	public static int[] GetBoundingRect(Seb seb, int frame)
	{
		return null;
	}

	public static void DrawSilhouette(Graphics g, int dx, int dy, Seb seb, int frame, int color)
	{
	}

	public static void DrawStringShadow(Graphics g, string str, int x, int y, int color)
	{
	}

	public static void DrawStringShadow(Graphics g, string str, int x, int y, int color, int anchor)
	{
	}

	public static int GetStringLength(string s)
	{
		return 0;
	}

	private static bool IsSimpleChara(char c)
	{
		return false;
	}

	public static bool Check(long v, long bit)
	{
		return false;
	}

	public static long On(long v, long bit)
	{
		return 0L;
	}

	public static long Off(long v, long bit)
	{
		return 0L;
	}

	public static void MeasureMemory()
	{
	}

	public static void MeasureMemory(int id)
	{
	}

	public static void MeasureMemory(string log)
	{
	}

	public static void MeasureMemory(int id, string log)
	{
	}

	public static Matrix GetInvertMatrix(Matrix mtx)
	{
		return null;
	}

	public static void UpdateTouchState(TouchEvent e, Key.ID keyId, Action<bool> SetState)
	{
	}

	public static float GetBuildingScale(ChipModelData modelData, int boxWidth, int maxScaleRatio = -1)
	{
		return 0f;
	}

	public static void DrawGround(Graphics g, float basex, float basey, ChipModelData groundModel, int size, int bright, float scale)
	{
	}
}
