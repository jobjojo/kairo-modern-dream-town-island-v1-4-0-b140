using System;
using System.Collections.Generic;
using UnityEngine;
using java.util;
using kairo.unity.m3d4.util3d;

namespace MyFormEditor;

internal class SaveOrLoad
{
	public static void Set<T>(IDisposable stream, ref T[] array) where T : new()
	{
	}

	public static List<T> Set<T>(IDisposable stream, List<T> list) where T : new()
	{
		return null;
	}

	public static void Set<T>(IDisposable stream, ref List<T> list) where T : new()
	{
	}

	public static List<T> Set<T>(IDisposable stream, List<T> list, bool isEnum) where T : struct
	{
		return null;
	}

	public static void Set<T>(IDisposable stream, ref List<T> list, bool isEnum) where T : new()
	{
	}

	public static void Set(IDisposable stream, ref Vector2Int vec)
	{
	}

	public static void Set(IDisposable stream, ref Vector2 vec)
	{
	}

	public static List<int> Set(IDisposable stream, List<int> list)
	{
		return null;
	}

	public static void Set(IDisposable stream, ref List<int> list)
	{
	}

	public static void Set(IDisposable stream, ref List<string> list)
	{
	}

	public static void Set(IDisposable stream, ref List<long> list)
	{
	}

	public static void Set<T>(IDisposable stream, ref Vector<T> list) where T : new()
	{
	}

	public static bool Set(IDisposable stream, bool flag)
	{
		return false;
	}

	public static void Set(IDisposable stream, ref bool[] array)
	{
	}

	public static int[] Set(IDisposable stream, int[] array)
	{
		return null;
	}

	public static void Set(IDisposable stream, ref int[] array)
	{
	}

	public static int[][] Set(IDisposable stream, int[][] array)
	{
		return null;
	}

	public static void Set(IDisposable stream, ref int[][] array)
	{
	}

	public static void Set<T>(IDisposable stream, ref T[][] array) where T : new()
	{
	}

	public static void Set(IDisposable stream, ref long[] array)
	{
	}

	public static void Set(IDisposable stream, ref string[] array)
	{
	}

	public static void Set(IDisposable stream, ref string value)
	{
	}

	public static string Set(IDisposable stream, string value)
	{
		return null;
	}

	public static void Set(IDisposable stream, ref int value)
	{
	}

	public static long Set(IDisposable stream, long value)
	{
		return 0L;
	}

	public static void Set(IDisposable stream, ref long value)
	{
	}

	public static void Set(IDisposable stream, ref float value)
	{
	}

	public static float Set(IDisposable stream, float value)
	{
		return 0f;
	}

	public static void Set(IDisposable stream, ref short value)
	{
	}

	public static void Set(IDisposable stream, ref bool value)
	{
	}

	public static void Set(IDisposable stream, ref Vector3D value)
	{
	}

	public static void Set<T>(IDisposable stream, ref Dictionary<T, int> value) where T : struct
	{
	}

	public static void Set<T>(IDisposable stream, ref Dictionary<T, long> value) where T : struct
	{
	}

	public static Dictionary<T1, T2> Set<T1, T2>(IDisposable stream, Dictionary<T1, T2> value) where T1 : struct where T2 : struct
	{
		return null;
	}

	public static void Set<T1, T2>(IDisposable stream, ref Dictionary<T1, T2> value) where T1 : struct where T2 : struct
	{
	}

	public static void SetInstance<T1, T2>(IDisposable stream, ref Dictionary<T1, T2> value) where T1 : struct where T2 : new()
	{
	}

	public static void Set<T>(IDisposable stream, ref Dictionary<T, float> value) where T : struct
	{
	}

	public static void Set<T>(IDisposable stream, ref Dictionary<T, bool>[] value) where T : struct
	{
	}

	public static Dictionary<T, bool> Set<T>(IDisposable stream, Dictionary<T, bool> value) where T : struct
	{
		return null;
	}

	public static void Set<T>(IDisposable stream, ref Dictionary<T, bool> value) where T : struct
	{
	}

	public static T Set<T>(IDisposable stream, T value) where T : struct
	{
		return default;
	}

	public static void Set<T>(IDisposable stream, ref T value) where T : struct
	{
	}

	public static void SetWithClassName<T>(IDisposable stream, ref List<T> list) where T : new()
	{
	}

	public static void SetWithClassName<T1, T2>(IDisposable stream, ref Dictionary<T1, T2> dict) where T1 : struct where T2 : new()
	{
	}

	public static void SetWithClassName<T>(IDisposable stream, ref T instance) where T : new()
	{
	}
}
