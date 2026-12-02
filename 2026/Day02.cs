public static class DayTwoProgram
{
  public static void Main(string[] args)
  {
    var input = File.ReadAllText(args[1]);

    SolvePartOne(input);
  }

  private static void SolvePartOne(string path)
  {
    var dists = new Dictionary<string, int>();
    var seq = "roygbvroygbv";
    for (var i=0; i<6; i++)
    {
      for (var d=1; d<=6; d++)
      {
        var key = new char[2];
        var key[0]=seq[i];
        var key[1]=seq[i+d];
        dists[new string(key)] = d;
      }
    }

    var partOne = 0;
    for (var p=1; p<path.Length; p++)
    {
      var step = new string(new char[] { path[p-1], path[p] });
      partOne += dists[step];
    }

    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
