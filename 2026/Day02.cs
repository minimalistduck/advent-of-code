public static class DayTwoProgram
{
  public static void Main(string[] args)
  {
    var input = File.ReadAllText(args[1]).Trim();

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
        key[0]=seq[i];
        key[1]=seq[i+d];
        dists[new string(key)] = d;
      }
    }

    var fromTo = new char[2];
    fromTo[0] = 'r';
    var partOne = 0;
    for (var p=0; p<path.Length; p++)
    {
      fromTo[1]=path[p];
      var step = new string(fromTo);
      partOne += dists[step];
      fromTo[0]=fromTo[1];
    }

    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
