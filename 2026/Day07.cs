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

    var dupInfo = string.Join(",",dupKeys);
    Console.WriteLine($"Duplicate info about {dupInfo}");
    //Console.WriteLine(instr["SHOVEL"]);

    var breadcrumb = new Stack<string>();
    var worklist = new Queue<string>();
    var reverseInfoNeeded = new Queue<string>();
    worklist.Enqueue("SHOVEL");
    while (worklist.Any())
    {
      var currLocation = worklist.Dequeue();
      string currInstr;
      if (!instr.TryGetValue(currLocation, out currInstr))
      {
        // Maybe this is listed in the values, not the keys?
        reverseInfoNeeded.Enqueue(currLocation);
        Console.WriteLine($"No instructions for {currLocation}");
        continue;
      }
      var instrParts = currInstr.Split(" ");
      if (instrParts[2] == "at")
      {
        breadcrumb.Push($"{currLocation} {currInstr}");
      }
      else if (instrParts[2] == "between")
      {
        breadcrumb.Push($"{currLocation} {currInstr}");
        var one = instrParts[3];
        var two = instrParts[5];
        Console.WriteLine($"Need info about {one} and {two}");
        worklist.Enqueue(one);
        worklist.Enqueue(two);
      }
      else if (instrParts[3] == "from")
      {
        breadcrumb.Push($"{currLocation} {currInstr}");
        Console.WriteLine($"Need info about {instrParts[4]}");
        worklist.Enqueue(instrParts[4]);
      }
      else
      {
        throw new NotSupportedException(currInstr);
      }
    }

    foreach (var crumb in breadcrumb)
    {
      Console.WriteLine(crumb);
    }
    //var partOne = 0;

    //Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }

  private class Node(string Name)
  {
    private readonly List<Rule> _related;

    public void AddRule(Rule rule)
    {
      _related.Add(rule);
    }
  }

  // Rule relating the location of nodes
  private abstract class Rule
  {
  }

  private class ExactLocationRule : Rule
  {
  }

  private class OffsetRule : Rule
  {
  }

  private class EquidistantRule : Rule
  {
  }
}
