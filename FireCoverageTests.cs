using FluentAssertions;

namespace cassidoo_2026_03_16
{
	[TestClass]
	public sealed class FireCoverageTests
	{
		private void VerifyCoverage(int[,] actual, int[,] expected)
		{
			actual.Length.Should().Be(expected.Length);
			actual.Rank.Should().Be(2);
			for (int i = 0; i < actual.GetLength(0); i++)
			{
				for (int j = 0; j < actual.GetLength(1); j++)
				{
					actual[i, j].Should().Be(expected[i, j]);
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
	}
}
