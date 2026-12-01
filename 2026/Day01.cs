public static class DayOneProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    var counter = new Dictionary<string, int>();
    foreach (var x in lines)
    {
      counter[x] = 0;
    }
    foreach (var x in lines)
    {
      counter[x] = counter[x] + 1;
    }
    var operands = counter.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => int.Parse(kvp.Key));
    
    var partOne = 1;
    foreach (var o in operands)
    {
      partOne *= o;
    }

    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
