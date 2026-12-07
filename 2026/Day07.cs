public static class DaySevenProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    Dictionary<string,string> instr = new();
    List<string> dupKeys = new();
    foreach (var line in lines)
    {
      var split = line.Split(" ");
      if (instr.ContainsKey(split[0]))
      {
        dupKeys.Add(split[0]);
      }
      else
      {
        instr.Add(split[0], line.Replace(split[0],""));
      }
    }

    Console.WriteLine("Duplicate info about {string.Join(",",dupKeys)}");
    Console.WriteLine(instr["SHOVEL"]);
    //var partOne = 0;

    //Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
