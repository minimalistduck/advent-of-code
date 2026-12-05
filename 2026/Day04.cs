public static class DayFourProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    Console.WriteLine($"We have {lines.Length} lines to analyse.");
    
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
    Console.WriteLine($"{singles} have a minimum path of length 1.");

    // Removed: This doesn't promise to find the minimum, e.g. ??rvrv??rv
    /*
    var worklist = remaining;
    remaining = new Queue<string>();
    var fromLongestFragment = 0;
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
        fromLongestFragment += minSize;
      }
    }

    Console.WriteLine($"{fromLongestFragment} is obtained by using the longest fragment.");
    */

    var fromOtherLengths = 0;
    while (remaining.Any())
    {
      fromOtherLengths += FindMinPatternLength(remaining.Dequeue());
    }
    Console.WriteLine($"{fromOtherLengths} comes from patterns of 2 or more characters.");

    Console.WriteLine($"My answer to part one is {singles + fromOtherLengths}");
  }

  private static int FindMinPatternLength(string entry)
  {
    var letters = new HashSet<char>(entry);
    letters.Remove('?');
    var periodicityLowerBound = letters.Count;
    var periodicityUpperBound = entry.Length;
    for (var periodicity = periodicityLowerBound; periodicity <= periodicityUpperBound; periodicity++)
    {
      for (var offset = 0; offset < periodicity; offset++)
      {
        if (IsFeasiblePattern(entry, periodicity, offset))
          return periodicity;
      }
    }
    throw new InvalidOperationException("This should be unreachable, because [periodicity = periodicityUpperBound; offset = 0] is always feasible");
  }

  // Returns true if a feasible pattern of the given length can be obtained by
  // mapping the known characters of entry into that pattern, offsetting by offset.
  private static bool IsFeasiblePattern(string entry, int offset, int patternLength)
  {
    char[] candidatePattern = Enumerable.Repeat('?', patternLength).ToArray();
    for (var c = 0; c < entry.Length; c++)
    {
      if (entry[c] == '?')
        continue;
      var mappedPos = (c + offset) % patternLength;
      if (candidatePattern[mappedPos] == '?')
        candidatePattern[mappedPos] = entry[c];
      else if (candidatePattern[mappedPos] != entry[c])
        return false; // found a conflict
    }
    return true; // no conflicts found
  }

  /*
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
  */

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }
}
