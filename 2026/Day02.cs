public static class DayTwoProgram
{
  private const string Colours = "roygbv";
  public static void Main(string[] args)
  {
    var input = File.ReadAllText(args[1]).Trim();

    SolvePartOne(input);
    SolvePartTwo(input);
  }

  private static void SolvePartOne(string path)
  {
    var dists = new Dictionary<string, int>();
    var seq = Colours.Concat(Colours).ToArray();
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

  private static void SolvePartTwo(string path)
  {
    var counts = new int[6];
    for (var c=0; c<Colours.Length; c++)
    {
      counts[c]=path.Count(p => p==Colours[c]);
      Console.WriteLine($"{Colours[c]} {counts[c]}");
    }
    if (counts.Min()==0)
    {
      throw new NotSupportedException();
    }
    var partTwo = 0;
    partTwo += counts[0]*6; // r
    partTwo += 5 + (counts[5]-1)*6; // v
    partTwo += 5 + (counts[4]-1)*6; // b
    partTwo += 5 + (counts[3]-1)*6; // g
    partTwo += 5 + (counts[2]-1)*6; // y
    partTwo += 5 + (counts[1]-1)*6; // o
    Console.WriteLine(partTwo);
  }
}
