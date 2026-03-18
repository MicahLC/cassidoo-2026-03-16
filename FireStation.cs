using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cassidoo_2026_03_16
{
	public class FireStation
	{

		public static int[,] FireStationCoverage(int[,] fireMap)
		{
			int[,] result = new int[fireMap.GetLength(0), fireMap.GetLength(1)];
			// initialize all spots to -1
			for (int i = 0; i < result.GetLength(0); i++)
			{
				for (int j = 0; j < result.GetLength(1); j++)
				{
					result[i, j] = -1;
				}
			}

			Queue<Tuple<int, int, int>> coordAndRoute = [];

			// find all fire stations in original grid
			for (int i = 0; i < fireMap.GetLength(0); i++)
			{
				for (int j = 0; j < fireMap.GetLength(1); j++)
				{
					if (fireMap[i, j] == 1)
					{
						// set them to be 0
						result[i, j] = 0;
						// then add all non-fire station neighbors to the list to process
						List<Tuple<int, int>> adjacents = [Tuple.Create(i - 1, j), Tuple.Create(i + 1, j), Tuple.Create(i, j - 1), Tuple.Create(i, j + 1)];
						adjacents.ForEach(a =>
						{
							if (a.Item1 >= 0 && a.Item2 >= 0 &&
								a.Item1 < fireMap.GetLength(0) && a.Item2 < fireMap.GetLength(1) &&
								fireMap[a.Item1, a.Item2] != 1)
							{
								coordAndRoute.Enqueue(Tuple.Create(a.Item1, a.Item2, 1));
							}
						});
					}
				}
			}

			// now process the list
			while (coordAndRoute.Count > 0)
			{
				// first two ints are indices, third is the distance traveled to get to this point.
				Tuple<int, int, int> spot = coordAndRoute.Dequeue();
				if (result[spot.Item1, spot.Item2] != -1)
				{
					// another truck got here first.
					continue;
				}
				result[spot.Item1, spot.Item2] = spot.Item3;

				if (fireMap[spot.Item1, spot.Item2] == 0)
				{
					// queue up the neighbors that don't already have a distance in the result matrix
					List<Tuple<int, int>> adjacents = GetAdjacentCoords(spot.Item1, spot.Item2);
					adjacents.ForEach(a =>
					{
						if (a.Item1 >= 0 && a.Item2 >= 0 &&
							a.Item1 < fireMap.GetLength(0) && a.Item2 < fireMap.GetLength(1) &&
							result[a.Item1, a.Item2] == -1)
						{
							coordAndRoute.Enqueue(new Tuple<int, int, int>(a.Item1, a.Item2, spot.Item3 + 1));
						}
					});
				}
			}
			return result;
		}

		private static List<Tuple<int, int>> GetAdjacentCoords(int i, int j)
		{
			return [Tuple.Create(i - 1, j), Tuple.Create(i + 1, j), Tuple.Create(i, j - 1), Tuple.Create(i, j + 1)];
		}
	}
}
