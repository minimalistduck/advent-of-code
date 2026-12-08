using System.Text;

public static class DayEightProgram
{
  public static void Main(string[] args)
  {
    //var lines = File.ReadAllLines(args[1]).ToArray();
    SolvePartOne("abcde", 68, 8);

    //SolvePartOne("gsvckrtf", 1476, 16);
  }

  private static void SolvePartOne(string seed, int start, int length)
  {
var requiredLength=start+length;

var n=1;
var current=new StringBuilder(seed);
while(current.Length < requiredLength) {
  for(var p=2*n-1; p>=n; p--) {
    current.Append(current[p]);
  }
  Console.WriteLine(current);
  n++;
}

var partOne=current.ToString().Substring(start, length);
Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
