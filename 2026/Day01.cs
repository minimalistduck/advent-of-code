public static class DayOneProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();
    var counts = CountIds(lines);
    SolvePartOne(counts);
    SolvePartTwo(counts);
  }

  private static Dictionary<string, int> CountIds(string[] lines)
  {
    var result = new Dictionary<string, int>();
    foreach (var x in lines)
    {
      result[x] = 0;
    }
    foreach (var x in lines)
    {
      result[x] = result[x] + 1;
    }
    return result;
  }
  
  private static void SolvePartOne(Dictionary<string, int> counts)
  {
    var operands = counts.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => int.Parse(kvp.Key));
    
    var partOne = 1;
    foreach (var o in operands)
    {
      partOne *= o;
    }

    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(Dictionary<string, int> counts)
  {
    var operands = counts.OrderBy(kvp => kvp.Value).Take(3).Select(kvp => int.Parse(kvp.Key));
    
    var partTwo = 1;
    foreach (var o in operands)
    {
      partTwo *= o;
    }

    Console.WriteLine(partTwo);
  }
}
