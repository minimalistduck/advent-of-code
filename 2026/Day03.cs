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

    //SolvePartOne(grid, width, height);
    SolvePartTwo(grid, width, height);
  }

  private static void SolvePartTwo(char[,] grid, int width, int height)
  {
    var partTwo = 0;
    
    for (int x = 0; x < width - 1; x++)
    {
      for (int y = 0; y < height - 1; y++)
      {
        int maxSize = Math.Min(width - x - 1, height - y - 1);
        for (int size = 1; size <= maxSize; size++)
        {
          // Iterate over the top line offsets, ranging
          // from (size,0) to (1,size-1)
          // TODO: Is sweeping 90 degrees enough?
          // TODO: Can there be a square bigger than size, with all points in bounds?
          for (int d1 = size; d1 > 0; d1--)
          {
            int d2 = size-d1;
            // x,y is still the first corner
            // TODO: Not sure about these - check the maths
            int[] allX = new int[] { x, x+d1, x+d1-d2, x-d2 }; // 0  1  -2  -3
            int[] allY = new int[] { y, y+d2, y+d2+d1, y+d1 }; // 0  3  4   1

            // Check for all four corners being in bounds before looking up
            if (allX.Any(n => n < 0 || n >= width))
              continue;
            if (allY.Any(n => n < 0 || n >= height))
              continue;

            bool isSquare = true;
            for(int i = 0; i < allX.Length; i++)
            {
              isSquare = isSquare && grid[allX[i],allY[i]] == '#';
            }
            if (isSquare)
            {
              partTwo++;
            }
          }
        }
      }
    }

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
