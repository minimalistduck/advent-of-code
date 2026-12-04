public static class DayFourProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    var singles = 0;
    var remaining = new Queue<string>();
    
    foreach (var entry in lines)
    {
      var distinct = new HashSet<char>(entry);
      distinct.Remove('?');
      if (distinct.Count <= 1)
      {
        singles++;
      }
      else
      {
        remaining.Enqueue(entry);
      }
    }

    var worklist = remaining;
    remaining = new Queue<string>();
    var otherLengths = 0;
    while (worklist.Any())
    {
      var entry = worklist.Dequeue();
      var parts = entry.Split('?', StringSplitOptions.RemoveEmptyEntries);
      string longest = string.Empty;
      foreach (var part in parts)
      {
        if (longest.Length < part.Length)
        {
          longest = part;
        }
      }
      var minSize = int.MaxValue;
      for (var len = longest.Length; len >= 2; len--)
      {
        for (var start = 0; start <= longest.Length - len; start++)
        {
          var candidate = longest.Substring(start, len);
          if (IsValid(candidate, entry))
          {
            minSize = len;
          }
        }
      }
      if (minSize == int.MaxValue)
      {
        remaining.Enqueue(entry);
      }
      else
      {
        otherLengths += minSize;
      }
    }

    Console.WriteLine($"Part one has {singles} singles, {otherLengths} from simple matches and {remaining.Count} others");
    Console.WriteLine(singles + otherLengths);
    foreach (var entry in remaining.Take(5))
    {
      Console.WriteLine(entry);
    }
  }

  private static bool IsValid(string candidate, string entry)
  {
    for (var offset = 0; offset < candidate.Length; offset++)
    {
      var matched = true;
      for (var i = 0; i < entry.Length; i++)
      {
        if (entry[i] != '?')
        {
          var p = (i+offset) % candidate.Length;
          var c = candidate[p];
          if (entry[i] != c)
          {
            matched = false;
          }
        }
      }
      if (matched)
      {
        return true;
      }
    }
    return false;
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
