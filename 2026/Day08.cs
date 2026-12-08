using System.Text;

public static class DayEightProgram
{
  public static void Main(string[] args)
  {
    //var lines = File.ReadAllLines(args[1]).ToArray();
    SolvePartOne("abcde", 60, 8, true);

    SolvePartOne("gsvckrtf", 1476, 16, false);
  }

  private static void SolvePartOne(string seed, int start, int length, bool log)
  {
    var requiredLength=start-1+length;
    
    var n=1;
    var current=new StringBuilder(seed);
    while(current.Length < requiredLength) {
      for(var p=2*n-2; p>=n-1; p--) {
        current.Append(current[p]);
      }
      if (log)
        Console.WriteLine(current);
      n++;
    }
    
    var partOne=current.ToString().Substring(start-1, length);
    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
