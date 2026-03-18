using FluentAssertions;

namespace cassidoo_2026_03_16
{
	[TestClass]
	public sealed class FireCoverageTests
	{
		private static void VerifyCoverage(int[,] actual, int[,] expected)
		{
			actual.Length.Should().Be(expected.Length);
			actual.Rank.Should().Be(2);
			for (int i = 0; i < actual.GetLength(0); i++)
			{
				for (int j = 0; j < actual.GetLength(1); j++)
				{
					actual[i, j].Should().Be(expected[i, j], "didn't match at coords ({0}, {1})", [i, j]);
				}
			}
		}

		[TestMethod]
		public void TestEmailExample3x3()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,]
			{
				{ 2, 0, 1 },
				{ 0, 2, 0 },
				{ 1, 0, 2 }
			}), new int[,]
			{
				{ 2, 1, 0 },
				{ 1, 2, 1 },
				{ 0, 1, 2 }
			});
		}

		[TestMethod]
		public void TestEmailExample4x4()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,]
			{
				{ 1, 0, 0, 1 },
				{ 0, 0, 0, 0 },
				{ 0, 0, 0, 0 },
				{ 1, 0, 0, 1 }
			}), new int[,]
			{
				{ 0, 1, 1, 0 },
				{ 1, 2, 2, 1 },
				{ 1, 2, 2, 1 },
				{ 0, 1, 1, 0 }
			});
		}

		[TestMethod]
		public void Test1x1s()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 0 } }), new int[,] { { -1 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 1 } }), new int[,] { { 0 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 2 } }), new int[,] { { -1 } });
		}

		[TestMethod]
		public void Test1x2s()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 0, 0 } }), new int[,] { { -1, -1 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 0, 1 } }), new int[,] { { 1, 0 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 0, 2 } }), new int[,] { { -1, -1 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 1, 0 } }), new int[,] { { 0, 1 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 1, 1 } }), new int[,] { { 0, 0 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 1, 2 } }), new int[,] { { 0, 1 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 2, 0 } }), new int[,] { { -1, -1 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 2, 1 } }), new int[,] { { 1, 0 } });
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] { { 2, 2 } }), new int[,] { { -1, -1 } });
		}

		[TestMethod]
		public void Test2x2sWithStation()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 0 },
					{ 0, 2 }
				}), new int[,] {
					{ 0, 1 },
					{ 1, 2 }
				});
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 2 },
					{ 0, 2 }
				}), new int[,] {
					{ 0, 1 },
					{ 1, 2 }
				});
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 2 },
					{ 2, 2 }
				}), new int[,] {
					{ 0, 1 },
					{ 1, -1 }
				});
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 1 },
					{ 0, 2 }
				}), new int[,] {
					{ 0, 0 },
					{ 1, 1 }
				});
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 0, 2 },
					{ 0, 1 }
				}), new int[,] {
					{ 2, 1 },
					{ 1, 0 }
				});
		}

		[TestMethod]
		public void Test2x2sWithoutStation()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 0, 2 },
					{ 0, 2 }
				}), new int[,] {
					{ -1, -1 },
					{ -1, -1 }
				});
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 0, 0 },
					{ 0, 0 }
				}), new int[,] {
					{ -1, -1 },
					{ -1, -1 }
				});
		}

		[TestMethod]
		public void Test3x2WithWall()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 0 },
					{ 2, 2 },
					{ 2, 0 }
				}), new int[,] {
					{ 0, 1 },
					{ 1, 2 },
					{ -1, -1 }
				});
		}

		[TestMethod]
		public void Test3x3WithWall()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 0, 0 },
					{ 2, 2, 2 },
					{ 2, 0, 0 }
				}), new int[,] {
					{ 0, 1, 2 },
					{ 1, 2, 3 },
					{ -1, -1, -1 }
				});
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 0, 2 },
					{ 2, 2, 2 },
					{ 2, 0, 0 }
				}), new int[,] {
					{ 0, 1, 2 },
					{ 1, 2, -1 },
					{ -1, -1, -1 }
				});
		}

		[TestMethod]
		public void Test3x3WithUShape()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 0, 0 },
					{ 2, 2, 0 },
					{ 2, 0, 0 }
				}), new int[,] {
					{ 0, 1, 2 },
					{ 1, 2, 3 },
					{ 6, 5, 4 }
				});
		}

		[TestMethod]
		public void Test3x3WithWallAndTwoStations()
		{
			VerifyCoverage(FireStation.FireStationCoverage(new int[,] {
					{ 1, 0, 2 },
					{ 2, 2, 2 },
					{ 2, 1, 0 }
				}), new int[,] {
					{ 0, 1, 2 },
					{ 1, 1, 2 },
					{ 1, 0, 1 }
				});
		}
	}
}
