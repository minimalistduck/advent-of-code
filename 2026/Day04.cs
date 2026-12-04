public static class DayFourProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    var singles = 0;
    var remaining = new Queue<string>();
    
    foreach(var entry in lines)
    {
      var distinct = new HashSet<char>(entry);
      distinct.Remove('?');
      if (distinct.Count <= 1)
      {
        singles++;
      }
      else
      {
        remaining.Enqueue(entry);
      }
    }

    Console.WriteLine($"Part one has {singles} singles and {remaining.Count} others");
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
