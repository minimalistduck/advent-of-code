public static class DayElevenProgram
{
  private static readonly List<Rule> _rules = new List<Rule>();
  
  public static void Main(string[] args)
  {
    // The script Day11-preprocess.ps1 generates two C# files from the input file.
    // One is a standalone program that can be executed to solve Part 1
    // The other is a companion partial class to this one, defining the MakeRules method.
    // For upload, I have copied that generated method into this file.
    MakeRules();
    
    // 126 is too low
    SolvePartTwo();
  }
  
  private static void CreateRule(Rule rule)
  {
    _rules.Add(rule);
  }
  
  private static void CreateRule(Rule rule, Condition condition)
  {
    rule.Condition = condition;
    _rules.Add(rule);
  }

  private static void SolvePartTwo()
  {
    // Initialise a worklist with Segment.Full.
    // For each rule:
    //   initialise an empty newWorklist
    //   for each segment in worklist:
    //     if Rule.Condition is not null, Split each Segment
    //     add the following to newWorklist:
    //       * the result of applying Rule to each SplitSegment that Matched
    //       * each Segment from a SplitSegment that !Matched
    //   worklist := newWorklist
    // var partTwo = worklist.Where(seg => seg.Contains(2026) == Relation.XInSegment).Sum(seg.Count);
    throw new NotImplementedException();
  }

  private static void SolvePartTwo_Old()
  {
    var partTwo = 0L;
    var searcher = new CombinatorialPathExplorer(_rules, 2026L);
    var solutionTracker = new SolutionTracker();
    searcher.ResultFound += solutionTracker.OnResultFound;
    while (searcher.MoveNext())
    {
    }
    Console.WriteLine(partTwo);
    return;
    
    // older implementation
    /*
    IEnumerable<long> numbers = new long[] { 2026L };
    for (var r = _rules.Count - 1; r >= 0; r--)
    {
      //Console.Write($"Considering rule {r}: ");
      numbers = _rules[r].PossibleInputsForOutputs(numbers);
      //Console.WriteLine(string.Join(", ", numbers));
    }

    var partTwoNumbers = numbers.ToArray();
    Array.Sort(partTwoNumbers);
    //Console.WriteLine(string.Join(", ", partTwoNumbers));
    Console.Write("Count: ");
    Console.WriteLine(partTwoNumbers.Length);
    */
  }
  
  public static void MakeExampleRules()
  {
    CreateRule(new AddRule(48L), new Condition("<", 460L));
    CreateRule(new SubtractRule(1538L));
    CreateRule(new SubtractRule(2109L), new Condition(">", 1055L));
    CreateRule(new AddRule(513L));
    CreateRule(new AddRule(-8L), new Condition(">", 1554L));
    CreateRule(new SubtractRule(3937L));
    CreateRule(new SubtractRule(4773L), new Condition(">", 2385L));
    CreateRule(new AddRule(1L), new Condition(">", 2380L));
    CreateRule(new SubtractRule(4765L), new Condition("<", 2382L));
    CreateRule(new AddRule(-1L), new Condition("<", 2384L));
    CreateRule(new SubtractRule(4769L), new Condition("<", 2385L));
    CreateRule(new AddRule(-359L));
  }

  public static void MakeRules()
  {
    CreateRule(new SubtractRule(160663089953198L), new Condition(">", 80739620978108L));
    CreateRule(new AddRule(3328557010888L), new Condition(">", -27582340634089L));
    CreateRule(new SubtractRule(50729570574116L));
    CreateRule(new AddRule(-57670811963069L), new Condition(">", 25239830001979L));
    CreateRule(new SubtractRule(-6941241389865L), new Condition("<", -3501132317618L));
    CreateRule(new SubtractRule(21736571774220L), new Condition(">", 10825587271963L));
    CreateRule(new AddRule(9432953661L), new Condition(">", 5931389922951L));
    CreateRule(new SubtractRule(7492702218442L));
    CreateRule(new AddRule(-7091466155050L), new Condition(">", 3745267233708L));
    CreateRule(new AddRule(-133239930531L), new Condition("<", -2299298759626L));
    CreateRule(new AddRule(-341L));
    CreateRule(new SubtractRule(267996131998L), new Condition(">", 118514615630L));
    CreateRule(new AddRule(-99541078935L), new Condition("<", -2140989923900L));
    CreateRule(new AddRule(-341L));
    CreateRule(new AddRule(-44562146131L), new Condition("<", -2838050010031L));
    CreateRule(new SubtractRule(-3496287587815L));
    CreateRule(new AddRule(-42800438605L), new Condition("<", -3031107676969L));
    CreateRule(new SubtractRule(-3539088027281L), new Condition("<", -1769494561006L));
    CreateRule(new SubtractRule(-1637607400095L));
    CreateRule(new AddRule(149952346814L), new Condition(">", -1659005324251L));
    CreateRule(new SubtractRule(-1487655052598L));
    CreateRule(new AddRule(71662332292L), new Condition(">", -938113547636L));
    CreateRule(new SubtractRule(-1415992719449L));
    CreateRule(new SubtractRule(-1415992719367L), new Condition("<", -704278572104L));
    CreateRule(new AddRule(101934401814L), new Condition(">", -519549067410L));
    CreateRule(new AddRule(-105953729705L), new Condition("<", -211139541456L));
    CreateRule(new AddRule(623482023114L), new Condition("<", -180838179519L));
    CreateRule(new SubtractRule(263605929266L));
    CreateRule(new AddRule(-19897443678L), new Condition("<", -11853011751L));
    CreateRule(new AddRule(-859L));
    CreateRule(new AddRule(-322087316340L), new Condition(">", 122587806069L));
    CreateRule(new SubtractRule(-78378832215L), new Condition("<", -39410758268L));
    CreateRule(new AddRule(17467009490L), new Condition(">", 115480745464L));
    CreateRule(new SubtractRule(99490147309L));
    CreateRule(new AddRule(-10631344463L), new Condition("<", -35708291826L));
    CreateRule(new AddRule(997L));
    CreateRule(new SubtractRule(88858805524L), new Condition(">", 44466973229L));
    CreateRule(new AddRule(46371673501L), new Condition("<", -2453418630L));
    CreateRule(new SubtractRule(41573480109L));
    CreateRule(new AddRule(-3538420341L), new Condition("<", 37195410204L));
    CreateRule(new AddRule(585L));
    CreateRule(new AddRule(4682421015L), new Condition(">", 16842735932L));
    CreateRule(new SubtractRule(42717481847L));
    CreateRule(new AddRule(-26912613378L), new Condition(">", 21354698024L));
    CreateRule(new AddRule(398136211L), new Condition(">", 2527657598L));
    CreateRule(new AddRule(-436149270L), new Condition("<", 8280312123L));
    CreateRule(new AddRule(2368809156L), new Condition(">", -1066722793L));
    CreateRule(new SubtractRule(18135664399L), new Condition(">", 9133044039L));
    CreateRule(new AddRule(-63L));
    CreateRule(new SubtractRule(2921675130L), new Condition(">", 1425042471L));
    CreateRule(new SubtractRule(-4623222451L));
    CreateRule(new SubtractRule(-4623223024L), new Condition("<", -2324993327L));
    CreateRule(new AddRule(-113238972L), new Condition("<", 44650471L));
    CreateRule(new AddRule(603L));
    CreateRule(new AddRule(26259494L), new Condition(">", -2376586769L));
    CreateRule(new AddRule(-82967699L), new Condition("<", -1789055287L));
    CreateRule(new AddRule(1934041067L), new Condition("<", -545887117L));
    CreateRule(new SubtractRule(855057738L));
    CreateRule(new AddRule(328L));
    CreateRule(new AddRule(92237388L), new Condition(">", 33925739L));
    CreateRule(new AddRule(-909L));
    CreateRule(new AddRule(165493577L), new Condition(">", -270662133L));
    CreateRule(new SubtractRule(1112786617L), new Condition(">", 556393308L));
    CreateRule(new AddRule(-322L));
    CreateRule(new SubtractRule(27177769L), new Condition("<", 13588885L));
    CreateRule(new AddRule(19893962L), new Condition(">", 72786111L));
    CreateRule(new AddRule(859L));
    CreateRule(new SubtractRule(589878169L));
    CreateRule(new AddRule(-279673876L), new Condition(">", 295917422L));
    CreateRule(new AddRule(-950L));
    CreateRule(new SubtractRule(310203778L));
    CreateRule(new AddRule(-907L));
    CreateRule(new AddRule(-140785905L), new Condition(">", 154814636L));
    CreateRule(new AddRule(3240779L), new Condition(">", 67826035L));
    CreateRule(new AddRule(-13361746L), new Condition("<", 88223021L));
    CreateRule(new AddRule(3480550L), new Condition(">", 48085385L));
    CreateRule(new AddRule(-765L));
    CreateRule(new SubtractRule(162774879L), new Condition(">", 81387439L));
    CreateRule(new AddRule(-40464610L), new Condition(">", 40884021L));
    CreateRule(new AddRule(2242436L), new Condition(">", 226760L));
    CreateRule(new SubtractRule(44401491L));
    CreateRule(new AddRule(-608954L), new Condition("<", 33830398L));
    CreateRule(new AddRule(-21205611L), new Condition(">", 21947389L));
    CreateRule(new AddRule(1474610L), new Condition(">", 6076381L));
    CreateRule(new AddRule(-2308064L), new Condition("<", 11431928L));
    CreateRule(new SubtractRule(21753515L), new Condition(">", 10876757L));
    CreateRule(new AddRule(-6266020L), new Condition(">", 4586894L));
    CreateRule(new SubtractRule(2929945L), new Condition(">", 1464972L));
    CreateRule(new AddRule(848L));
    CreateRule(new SubtractRule(-213819L));
    CreateRule(new AddRule(146190L), new Condition(">", 455058L));
    CreateRule(new AddRule(1641499L), new Condition("<", -34839L));
    CreateRule(new AddRule(-311L));
    CreateRule(new SubtractRule(1573553L), new Condition(">", 786776L));
    CreateRule(new SubtractRule(747432L));
    CreateRule(new SubtractRule(746539L), new Condition(">", 373269L));
    CreateRule(new AddRule(3489L), new Condition(">", 79250L));
    CreateRule(new AddRule(-312L));
    CreateRule(new SubtractRule(337281L));
    CreateRule(new AddRule(19501L), new Condition(">", 15626L));
    CreateRule(new SubtractRule(356412L));
    CreateRule(new AddRule(-216935L), new Condition(">", 177159L));
    CreateRule(new AddRule(7838L), new Condition(">", 89565L));
    CreateRule(new AddRule(-311L));
    CreateRule(new AddRule(2704L), new Condition(">", 149854L));
    CreateRule(new AddRule(-21388L), new Condition("<", 119307L));
    CreateRule(new SubtractRule(126936L));
    CreateRule(new AddRule(-124447L), new Condition(">", 63460L));
    CreateRule(new AddRule(-62724L), new Condition(">", 969L));
    CreateRule(new AddRule(-5098L), new Condition("<", -61937L));
    CreateRule(new SubtractRule(-61549L));
    CreateRule(new AddRule(52L), new Condition(">", -5657L));
    CreateRule(new SubtractRule(-60543L), new Condition("<", -30271L));
    CreateRule(new SubtractRule(-27075L));
    CreateRule(new AddRule(-772L));
    CreateRule(new SubtractRule(-27027L));
    CreateRule(new AddRule(177L));
    CreateRule(new SubtractRule(-25738L));
    CreateRule(new AddRule(16384L), new Condition("<", -12847L));
    CreateRule(new AddRule(890L));
    CreateRule(new AddRule(8192L), new Condition("<", -3765L));
    CreateRule(new SubtractRule(1294L));
    CreateRule(new AddRule(51L));
    CreateRule(new SubtractRule(1880L));
    CreateRule(new AddRule(-130L));
    CreateRule(new SubtractRule(2428L));
    CreateRule(new SubtractRule(3385L), new Condition(">", 1692L));
    CreateRule(new AddRule(230L));
    CreateRule(new SubtractRule(336L));
    CreateRule(new AddRule(-315L));
    CreateRule(new SubtractRule(293L), new Condition("<", 147L));
    CreateRule(new SubtractRule(2341L), new Condition(">", 1170L));
    CreateRule(new SubtractRule(1092L));
    CreateRule(new AddRule(499L));
    CreateRule(new AddRule(-512L), new Condition(">", 932L));
    CreateRule(new SubtractRule(1353L), new Condition("<", 677L));
    CreateRule(new SubtractRule(1303L));
    CreateRule(new AddRule(324L));
    CreateRule(new AddRule(-128L), new Condition(">", 822L));
    CreateRule(new SubtractRule(797L));
    CreateRule(new AddRule(-64L), new Condition(">", 38L));
    CreateRule(new AddRule(-32L), new Condition(">", 6L));
    CreateRule(new AddRule(986L));
    CreateRule(new SubtractRule(1632L));
    CreateRule(new AddRule(360L));
    CreateRule(new SubtractRule(2015L));
    CreateRule(new AddRule(499L));
    CreateRule(new AddRule(16L), new Condition("<", 1499L));
    CreateRule(new SubtractRule(3681L));
    CreateRule(new SubtractRule(4349L), new Condition(">", 2174L));
    CreateRule(new AddRule(561L));
    CreateRule(new SubtractRule(5341L));
    CreateRule(new AddRule(4L), new Condition("<", 2610L));
    CreateRule(new AddRule(-2L), new Condition(">", 2611L));
    CreateRule(new AddRule(-627L));
    CreateRule(new SubtractRule(3657L));
    CreateRule(new AddRule(-1L), new Condition(">", 1673L));
    CreateRule(new AddRule(-449L));
    CreateRule(new SubtractRule(3250L));
  }

  private abstract class Rule(long operand)
  {
    protected long Operand => operand;
    public Condition Condition { get; set; }
    protected abstract long InverseAppliedTo(long output);
    
    public IEnumerable<long> PossibleInputsForOutput(long output)
    {
      var result = new List<long>();
      var inputWhenFalse = output;
      var inputWhenTrue = InverseAppliedTo(output);
      if (Condition is null)
      {
        result.Add(inputWhenTrue);
      }
      else
      {
        if (!Condition.Matches(inputWhenFalse))
        {
          result.Add(inputWhenFalse);
        }
        if (Condition.Matches(inputWhenTrue))
        {
          result.Add(inputWhenTrue);
        }
      }
      return result;
    }

    public IEnumerable<long> PossibleInputsForOutputs(IEnumerable<long> possibleOutputs)
    {
      var result = new List<long>();
      foreach (var possibleOutput in possibleOutputs)
      {
        var inputWhenFalse = possibleOutput;
        var inputWhenTrue = InverseAppliedTo(possibleOutput);
        if (Condition is null)
        {
          result.Add(inputWhenTrue);
        }
        else
        {
          if (!Condition.Matches(inputWhenFalse))
          {
            result.Add(inputWhenFalse);
          }
          if (Condition.Matches(inputWhenTrue))
          {
            result.Add(inputWhenTrue);
          }
        }
      }
      return result;
    }
  }
  
  private class AddRule(long operand) : Rule(operand)
  {
    protected override long InverseAppliedTo(long output)
    {
      return output - Operand;
    }
  }
  
  private class SubtractRule(long operand) : Rule(operand)
  {
    protected override long InverseAppliedTo(long output)
    {
      return Operand - output;
    }
  }
  
  private class Condition
  {
    private static readonly Dictionary<string, Func<Segment, long, IEnumerable<SplitSegment>>> SplitStrategy = new();
    
    static Condition()
    {
      SplitStrategy["<"] = SplitWhenLessThan;
      SplitStrategy[">"] = SplitWhenGreaterThan;
    }
    
    private static IEnumerable<SplitSegment> SplitWhenLessThan(Segment segmentToSplit, long operand)
    {
      var relation = segmentToSplit.Contains(operand);
      switch (relation)
      {
        case Relation.XAboveSegment:
          yield return new SplitSegment(segmentToSplit, true);
          break;
        case Relation.XBelowSegment:
          yield return new SplitSegment(segmentToSplit, false);
          break;
        case Relation.XInSegment:
          var segments = segmentToSplit.SplitAt(operand - 1);
          yield return new SplitSegment(segments[0], true);
          yield return new SplitSegment(segments[1], false);
          break;
      }
      return resultBuilder.ToArray();
    }
  
    private static IEnumerable<SplitSegment> SplitWhenGreaterThan(Segment segmentToSplit, long operand)
    {
      var resultBuilder = new List<SplitSegment>();
      var relation = segmentToSplit.Contains(operand);
      switch (relation)
      {
        case Relation.XAboveSegment:
          yield return new SplitSegment(segmentToSplit, false);
          break;
        case Relation.XBelowSegment:
          yield return new SplitSegment(segmentToSplit, true);
          break;
        case Relation.XInSegment:
          var segments = segmentToSplit.SplitAt(operand);
          yield return new SplitSegment(segments[0], false);
          yield return new SplitSegment(segments[1], true);
          break;
      }
      return resultBuilder.ToArray();
    }
    
    public long Operand { get; private set; }
    public string Optr { get; private set; }
    
    public Condition(string optr, long operand)
    {
      Operand = operand;
      Optr = optr;
    }
    
    public SplitSegment[] Split(Segment segmentToSplit)
    {
      return SplitStrategy[Optr](segmentToSplit, Operand);
    }
    
    //public bool Matches(long input)
    //{
    //  return Operations[Optr](input, Operand);
    //}
  }
  
  private class SplitSegment(Segment newSegment, bool matched)
  {
    public Segment NewSegment => newSegment;
    public bool Matched => matched;
  }

  private class Segment
  {
    public readonly long? Min;
    public readonly long? Max;
    
    private Segment(long? min, long? max)
    {
      Min = min;
      Max = max;
    }
    
    public static Segment Full => new Segment(null, null);
    
    public Relation Contains(long x)
    {
      bool minOrAbove = !Min.HasValue || x >= Min.Value;
      bool maxOrBelow = !Max.HasValue || x <= Max.Value;
      if (minOrAbove && maxOrBelow)
        return Relation.XInSegment;
      if (Min.HasValue && Min.Value > x)
        return Relation.XBelowSegment;
      if (Max.HasValue && Max.Value < x)
        return Relation.XAboveSegment;
      throw new InvalidOperationException("The three values of Relation were supposed to be exhaustive");
    }

    public long Count
    {
      get
      {
        if (!Min.HasValue || !Max.HasValue)
          throw new InvalidOperationException("Tried to get the Count of an unbounded Segment.");

        return Max.Value - Min.Value + 1;
      }
    }
    
    // Returns an array of one or two SplitSegment, telling you
    // which Segment(s) of the number line to carry forward,
    // and whether each one came from matching or not matching
    // <c>condition</c>.
    public (Segment SegA, Segment SegB) SplitAt(long maxOfLowerSegment)
    {
      return (
        new Segment(Min, maxOfLowerSegment),
        new Segment(maxOfLowerSegment + 1L, Max),
      );
    }
    
    public Segment Negated()
    {
      return new Segment(
        Max.HasValue ? -Max.Value : null,
        Min.HasValue ? -Min.Value : null
      );
    }
    
    public Segment ShiftedBy(long offset)
    {
      return new Segment(
        Min.HasValue ? Min.Value + offset : null,
        Max.HasValue ? Max.Value + offset : null;
      );
    }
  }

  private enum Relation
  {
    XInSegment,
    XAboveSegment,
    XBelowSegment
  }
  // End of new content - stuff below is defunct

  private class ResultFoundEventArgs(long result)
  {
    public long Result => result;
  }
  
  private class CombinatorialPathExplorer
  {
    private Rule[] _rulesToExplore;
    private Stack<Alternative> _unexploredAlternatives = new Stack<Alternative>();
    private int _currentPosition;
    private long _currentOutput;
    
    public CombinatorialPathExplorer(IEnumerable<Rule> rules, long finalOutput)
    {
      _rulesToExplore = rules.ToArray();
      _currentPosition = _rulesToExplore.Length;
      _currentOutput = finalOutput;
    }
    
    public event EventHandler<ResultFoundEventArgs> ResultFound;
  
    public bool MoveNext()
    {
      _currentPosition--;
      
      if (_currentPosition < 0)
      {
        if (_unexploredAlternatives.Count > 0)
        {
          MoveTo(_unexploredAlternatives.Pop());
          return true;
        }
        else
        {
          return false;
        }
      }
      
      var possibles = _rulesToExplore[_currentPosition].PossibleInputsForOutput(_currentOutput).ToArray();
      
      if (_currentPosition == 0)
      {
        foreach (var p in possibles)
        {
          ResultFound?.Invoke(this, new ResultFoundEventArgs(p));
        }
      }
      else
      {
        if (possibles.Length == 0)
        {
          if (_unexploredAlternatives.Count > 0)
          {
            MoveTo(_unexploredAlternatives.Pop());
            return true;
          }
          else
          {
            return false;
          }
        }
        
        _currentOutput = possibles[0];
        for (var i = 1; i < possibles.Length; i++)
        {
          _unexploredAlternatives.Push(new Alternative(_currentPosition, possibles[i]));
        }
      }
      return true;
    }
    
    private void MoveTo(Alternative a)
    {
      _currentPosition = a.RuleIndex;
      _currentOutput = a.Output;
    }
  }
  
  private class Alternative(int ruleIndex, long output)
  {
    public int RuleIndex => ruleIndex;
    public long Output => output;
  }
  
  private class SolutionTracker
  {
    private long _count = 0L;
    private long _min = long.MaxValue;
    private long _max = long.MinValue;
    
    public void OnResultFound(object sender, ResultFoundEventArgs e)
    {
      _count++;
      
      if (e.Result == _min)
      {
        throw new InvalidOperationException($"Result {_min} was seen more than once");
      }
      if (e.Result == _max)
      {
        throw new InvalidOperationException($"Result {_max} was seen more than once");
      }
      
      if (e.Result < _min)
      {
        _min = e.Result;
      }
      if (e.Result > _max)
      {
        _max = e.Result;
      }
      
      if (_count % 1_000_000L == 0)
        Console.WriteLine($"At {_count} range was [{_min},{_max}]");
    }
  }
}
