using System;

namespace Supercell.Magic.Logic.Util
{
	public class LogicSavedPath
	{
		private int
			i_size,
			i_length,
			i_startTile,
			i_endTile,
			i_strategy,
			i_extractCount;

		private int[] ai_path;

		public LogicSavedPath(int size)
		{
			ai_path = new int[size];
			i_size = size;
			i_startTile = -1;
			i_endTile = -1;
		}

		public void Destruct()
		{
			ai_path = null;
			i_size = 0;
			i_length = 0;
			i_startTile = -1;
			i_endTile = -1;
			i_strategy = 0;
			i_extractCount = 0;
		}

		public int GetLength() =>
			i_length;

		public void StorePath(int[] path, int length, int startTile, int endTile, int costStrategy)
		{
			if (i_size >= length)
			{
				if (length > 0)
				{
					Array.Copy(path, ai_path, length);
				}

				i_extractCount = 0;
				i_startTile = startTile;
				i_endTile = endTile;
				i_length = length;
				i_strategy = costStrategy;
			}
		}

		public void ExtractPath(int[] path)
		{
			++i_extractCount;
			Array.Copy(ai_path, path, i_length);
		}

		public bool IsEqual(int startTile, int endTile, int costStrategy) =>
			i_startTile == startTile && i_endTile == endTile && i_strategy == costStrategy;
	}
}