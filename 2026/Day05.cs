public static class DayFiveProgram
{
  public static void Main(string[] args)
  {
    // input: [*9] [bksp] [1->9] [9] [0->6] [*8] [2] [/3] [oct]

    var buttonActions = new Func<string, string>[9];
    
    // [2]
    buttonActions[0] = x => x == "0" ? "2" : $"{x}2";
    // [9]
    buttonActions[1] = x => x == "0" ? "9" : $"{x}9";
    // [*8]
    buttonActions[2] = x => Multiply(x, 8);
    // [*9]
    buttonActions[3] = x => Multiply(x, 9);
    // [/3]
    buttonActions[4] = x => Divide(x, 3);
    // [0->6]
    buttonActions[5] = x => x.Replace('0', '6');
    // [1->9]
    buttonActions[6] = x => x.Replace('1', '9');
    // [oct]
    buttonActions[7] = x => Convert.ToString(int.Parse(x), 8);
    // [bksp]
    buttonActions[8] = x => x.Length == 1 ? "0" : x[..^1];

    //SolvePartOne(buttonActions);
    SolvePartTwo(buttonActions);
  }

  private static void SolvePartOne(Func<string, string>[] buttonActions)
  {
    var found = new HashSet<string>[4];
    found[0] = ["0"];
    for (var i = 1; i < found.Length; i++)
    {
      found[i] = new();
      foreach (var prev in found[i-1])
      {
        foreach (var b in buttonActions)
        {
          found[i].Add(b(prev));
        }
      }
    }
    var allFound = new HashSet<string>(found[0]);
    for (int i = 1; i < found.Length; i++)
    {
      allFound.UnionWith(found[i]);
    }

    var partOne = 0L;
    foreach (var f in allFound)
    {
      partOne += long.Parse(f);
    }
    
    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(Func<string, string>[] buttonActions)
  {
    var found = new HashSet<string>();
    var unexplored = new Queue<string>();
    found.Add("0");
    unexplored.Enqueue("0");

    while (unexplored.Any())
    {
      var exploring = unexplored.Dequeue();
      found.Add(exploring);

      foreach (var b in buttonActions)
      {
        var next = b(exploring);
        if (next.Length > 4)
          continue;
        if (found.Add(next))
          unexplored.Enqueue(next);
      }
    }

    var partTwo = 0L;
    foreach (var f in found)
    {
      partTwo += long.Parse(f);
    }

    Console.WriteLine(partTwo);
  }

  private static string Multiply(string x, int y) =>
    (int.Parse(x) * y).ToString();

  private static string Divide(string x, int y) =>
    (int.Parse(x) / y).ToString();
}
