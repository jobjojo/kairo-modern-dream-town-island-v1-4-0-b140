using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.util;

namespace game;

public abstract class MapBase : BaseGame, ISerializable
{
	public struct PADDING
	{
		public int LEFT;

		public int RIGHT;

		public int TOP;

		public int BTM;
	}

	public class DIRECT_WALKABLE : BaseGame, ISerializable
	{
		public bool BACK_RIGHT;

		public bool FRONT_RIGHT;

		public bool FRONT_LEFT;

		public bool BACK_LEFT;

		public bool CENTER;

		public void SetAllTrue()
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public struct StructPos
	{
		public int X;

		public int Y;
	}

	public struct ROUTE
	{
		public List<int[]> moveList_;

		public int distance_;
	}

	public enum ROUTE_TYPE
	{
		DEFAULT = 0,
		ONLY_DISTANCE = 1
	}

	public class Node
	{
		public int NodeX_;

		public int NodeY_;

		public int NodeCost_;

		public Node NodeFrom_;

		public bool NodeFix_;

		public const int BACK_RIGHT = 0;

		public const int FRONT_RIGHT = 1;

		public const int FRONT_LEFT = 2;

		public const int BACK_LEFT = 3;

		public static int[][] DIRECT;

		public Node[][] NodeRouteMap_;

		public List<Node> move_;

		private MinHeap priorityQueue_;

		public Node()
		{
		}

		public Node(int x, int y)
		{
		}

		public void GetRouteMap(MapBase map, int fromX, int fromY, POS exclude, DIRECT_WALKABLE[][] walkableMap)
		{
		}

		private void PriorityQueuePush(MinHeap queue, Node node)
		{
		}

		private Node PriorityQueuePop(MinHeap queue)
		{
			return null;
		}
	}

	private class MinHeap
	{
		private readonly Node[] buffer_;

		private int length_;

		public int Count => 0;

		public int Capacity => 0;

		public MinHeap(int capacity)
		{
		}

		public void Push(Node element)
		{
		}

		public Node Pop()
		{
			return null;
		}

		private void CascadeUp(Node element, int startIndex)
		{
		}

		private void CascadeDown(Node element, int startIndex)
		{
		}

		public bool Contains(Node node)
		{
			return false;
		}

		public void Clear()
		{
		}
	}

	[NonSerialized]
	public int viewX_;

	[NonSerialized]
	public int viewY_;

	[NonSerialized]
	public int viewW_;

	[NonSerialized]
	public int viewH_;

	private int[] getCellCenter_tmp;

	private int[] getCellLocation_tmp;

	private Node node_;

	public abstract int BASE_STEP_X { get; }

	public abstract int BASE_STEP_Y { get; }

	public abstract int BASE_SIZE_W { get; }

	public abstract int BASE_SIZE_H { get; }

	public abstract PADDING BASE_PADDING { get; }

	public abstract PADDING BASE_PADDING_WIDE { get; }

	public MapBase()
	{
	}

	public virtual void Serialize(OutputStream os)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public abstract bool[][] GetWalkableMap();

	public abstract MapChipBase[][] GetMapChip();

	public abstract bool isSlope(int xi, int yi);

	public T[][] InitSize<T>(int sizeX, int sizeY) where T : MapChipBase, new()
	{
		return null;
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
	}

	public bool CheckLot(int xi, int yi)
	{
		return false;
	}

	public bool CheckLot(int xi, int yi, int width, int height)
	{
		return false;
	}

	public bool CheckLot2(int xi, int yi)
	{
		return false;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public StructPos GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return default;
	}

	public POS GetCellLocation(int x, int y)
	{
		return null;
	}

	public StructPos GetCellLocation(int x, int y, bool flg)
	{
		return default;
	}

	public POS GetCurCellLocation()
	{
		return null;
	}

	public ROUTE GetRoute(ROUTE_TYPE routeType, MapChipBase chip, int x, int y, POS exclude, DIRECT_WALKABLE[][] walkableMap)
	{
		return default;
	}

	public Node GetNode(MapChipBase chip, int x, int y, POS exclude, DIRECT_WALKABLE[][] walkableMap)
	{
		return null;
	}

	private void ChkAround(ref int toXi, ref int toYi, Node[][] node)
	{
	}
}
