using System.Text;

public static class DayEightProgram
{
  private static bool DebugLogging = false;
  
  public static void Main(string[] args)
  {
    Console.WriteLine("EXAMPLE:");
    //SolvePartOne("abcde", 60, 8, true);
    
    //AnalyseExample("abcde", 60L, 8);
    SolveCompactly("abcde", 60L, 8);

    SolveCompactly("abcde", 60L+100000000000000L, 8);
    
    Console.WriteLine("PART ONE:");
    SolveCompactly("gsvckrtf", 1476L, 16);
    //AnalysePartTwo("gsvckrtf", 1476L, 16);
    //SolvePartOne("gsvckrtf", 1476, 16, false);

    Console.WriteLine("PART TWO");
    //SolveCompactly("gsvckrtf", 1476L+100000000000000L, 16);
    //AnalysePartTwo("gsvckrtf", 1476L+100000000000000L, 16);
    //SolvePartTwo("gsvckrtf", 1476L+100000000000000L, 16);
  }

  private static void SolveCompactly(string seed, long start, int length)
  {
    StringBuilder result = new StringBuilder();
    for (long i = start; i < start + length; i++)
    {
      result.Append(SeedCharThatFeeds(i, seed));
      if (DebugLogging)
        Console.WriteLine(result);
    }
    Console.WriteLine(result);
  }

  // index = 1 ==> step = 1
  // index = 3 ==> step = 2
  // index = 4 ==> step = 3
  
  // Notionally the seed is at indexes [-x:0]
  private static char SeedCharThatFeeds(long index, string seed)
  {
    var reducedIndex = index;
    while (reducedIndex > seed.Length)
    {
      var newReducedIndex = SourceIndexFor(reducedIndex, seed.Length);
      if (newReducedIndex >= reducedIndex)
        throw new InvalidOperationException($"Mapped from {reducedIndex} to {newReducedIndex} - that's wrong!");
      reducedIndex = newReducedIndex;
    }
    // -1 shifts from 1-based to 0-based
    return seed[(int)reducedIndex - 1];
  }
  
  private static long SourceIndexFor(long index, long seedLength)
  {
    var segment = SegmentContainingIndex(index, seedLength);
  
    var distanceFromEnd = segment.CumulativeLength - index;
    if (DebugLogging)
      Console.WriteLine($"{index} is {distanceFromEnd} from the end of the string produced at step {segment.Step}");
    return segment.Step + distanceFromEnd;
  }
  
  private static Segment SegmentContainingIndex(long index, long seedLength)
  {
    long nextStep = 1;
    long cumulativeLength = seedLength;
    while (cumulativeLength < index)
    {
      cumulativeLength += nextStep;
      nextStep++;
    }
    return new Segment(nextStep-1, cumulativeLength);
  }
  
  private class Segment(long step, long cumulativeLength)
  {
    public long Step => step;
    public long CumulativeLength => cumulativeLength;
    public long Start => cumulativeLength - step;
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

  private static void AnalyseExample(string seed, long start, int length)
  {
    long requiredLength = start + (long)length - 1L - seed.Length;

    long stepNum = 1;
    long lengthAtStep = 1;
    while (lengthAtStep < requiredLength)
    {
      stepNum++;
      lengthAtStep += stepNum;
    }

    Console.WriteLine($"Password becomes available at step {stepNum}");

    long[] indexes = Enumerable.Range(0, length).Select(i => start + (long)i).ToArray();
    long[] stepNumForIndex = new long[length];
    for (int i = 0; i < stepNumForIndex.Length; i++)
    {
      stepNumForIndex[i] = indexes[i] - seed.Length < lengthAtStep - stepNum ?
        stepNum - 1L :
        stepNum;
    }
    for (long step = stepNum; step > 3L; step--)
    {
      long[] indexesPrevStep = new long[length];
      long[] prevStepNumForIndex = new long[length];
      for (var i = 0; i < indexes.Length; i++)
      {
        if (stepNumForIndex[i] == step)
        {
          // distance between indexes[i] and indexesPrevStep[i] increases by 2 with each i
          long offset = length - (i*2) - 1;
          indexesPrevStep[i] = indexes[i] - step + offset;
          var prevStepNum = step;
          var lengthAtPrevStepNum = lengthAtStep;
          while (indexesPrevStep[i] - seed.Length < lengthAtPrevStepNum - prevStepNum)
          {
            lengthAtPrevStepNum -= prevStepNum;
            prevStepNum--;
          }
          if (prevStepNum == step)
          {
            throw new InvalidOperationException("Should always be referring to an index that existed in a lower step");
          }
          prevStepNumForIndex[i] = prevStepNum;
        }
        else
        {
          indexesPrevStep[i] = indexes[i];
          prevStepNumForIndex[i] = stepNumForIndex[i];
        }
      }
      indexes = indexesPrevStep;
      stepNumForIndex = prevStepNumForIndex;
      
      var report = new StringBuilder();
      report.AppendFormat("At step {0} mapped to indexes: ", step);
      for (int i = 0; i < indexes.Length; i++)
        report.AppendFormat("{0} (step {1}), ", indexes[i], stepNumForIndex[i]);
      Console.WriteLine(report);
      
      lengthAtStep -= stepNum;
    }
    var indexDump = string.Join(",", indexes);
    Console.WriteLine($"When we're almost there, the characters from the password are at indexes {indexDump}");
  }

  private static void AnalysePartTwo(string seed, long start, int length)
  {
    long requiredLength = start + (long)length - 1L - seed.Length;

    long stepNum = 1;
    long lengthAtStep = 1;
    while (lengthAtStep < requiredLength)
    {
      stepNum++;
      lengthAtStep += stepNum;
    }

    Console.WriteLine($"Password becomes available at step {stepNum}");

    long[] indexes = Enumerable.Range(0, length).Select(i => start + (long)i).ToArray();
    long[] stepNumForIndex = new long[length];
    for (int i = 0; i < stepNumForIndex.Length; i++)
    {
      stepNumForIndex[i] = indexes[i] - seed.Length < lengthAtStep - stepNum ?
        stepNum - 1L :
        stepNum;
    }
    for (long step = stepNum; step > 3L; step--)
    {
      long[] indexesPrevStep = new long[length];
      long[] prevStepNumForIndex = new long[length];
      for (var i = 0; i < indexes.Length; i++)
      {
        if (stepNumForIndex[i] == step)
        {
          long offset = length - i - 1;
          indexesPrevStep[i] = indexes[i] - step + offset;
          var prevStepNum = step;
          var lengthAtPrevStepNum = lengthAtStep;
          while (indexesPrevStep[i] - seed.Length < lengthAtPrevStepNum - prevStepNum)
          {
            lengthAtPrevStepNum -= prevStepNum;
            prevStepNum--;
          }
          prevStepNumForIndex[i] = prevStepNum;
        }
        else
        {
          indexesPrevStep[i] = indexes[i];
          prevStepNumForIndex[i] = stepNumForIndex[i];
        }
      }
      indexes = indexesPrevStep;
      stepNumForIndex = prevStepNumForIndex;
      lengthAtStep -= stepNum;
    }
    var indexDump = string.Join(",", indexes);
    Console.WriteLine($"When we're almost there, the characters from the password are at indexes {indexDump}");
  }
  
  private static void SolvePartTwo(string seed, long start, int length)
  {
    long requiredLength = start + (long)length - 1L - seed.Length;

    var stepStart = 1L;
    var n = 1L;
    var steps = new List<Step>();
    do {
      steps.Add(new Step(stepStart, n));
      stepStart += n;
      n++;
    } while (stepStart < requiredLength);

    var result = new char[length];
    for (var i = 0; i < result.Length; i++)
    {
      var k = (long)i + start;
      result[i] = ResolveChar(seed.ToCharArray(), steps, k);
    }
    Console.WriteLine(new string(result));    
  }

  private static char ResolveChar(char[] seed, List<Step> steps, long k)
  {
    var j = k;
    while (j >= 1)
    {
      var relevantStep = steps.Single(st => st.ContainsIndex(j));
      j = relevantStep.Map(j);
    }
    throw new NotImplementedException();
    // TODO: use j as an offset into seed
  }
  
  private class Step(long start, long length)
  {
    public bool ContainsIndex(long index) => throw new NotImplementedException();
    
    // Returns a smaller position that contains the same character
    public long Map(long position)
    {
      throw new NotImplementedException();
      // TODO
    }   
  }}
