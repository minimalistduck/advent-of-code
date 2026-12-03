public static class DayThreeProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();
    var width = lines[0].Length;
    var height = lines.Length;

    var grid = new char[width, height];

    for (int r = 0; r < lines.Length; r++)
    {
      for (int c = 0; c < lines[r].Length; c++)
      {
        grid[c,r] = lines[r][c];
      }
    }

    SolvePartOne(grid, width, height);
  }

  private static void SolvePartTwo(char[,] grid, int width, int height)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }

  private static void SolvePartOne(char[,] grid, int width, int height)
  {
    var partOne = 0;

    for (int x = 0; x < width - 1; x++)
    {
      for (int y = 0; y < height - 1; y++)
      {
        int maxSize = Math.Min(width - x - 1, height - y - 1);
        for (int size = 1; size <= maxSize; size++)
        {
          int x2 = x + size;
          int y2 = y + size;
          if (grid[x,y] == '#' && grid[x2,y] == '#' && grid[x,y2] == '#' && grid[x2,y2] == '#')
          {
            partOne++;
          }
        }
      }
    }

    Console.WriteLine(partOne);
  }
}
