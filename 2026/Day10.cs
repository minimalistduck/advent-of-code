public static class DayTenProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    var partOne = 0L;
    List<string> subProblemLines = new List<string>();
    // append an empty line so that the last subproblem gets processed
    foreach (var line in lines.Concat(new string[] { string.Empty }))
    {
      if (string.IsNullOrWhiteSpace(line))
      {
        partOne *= ResultForGrid(subProblemLines.ToArray());
        subProblemLines.Clear();
      }
      else
      {
        subProblemLines.Add(line);
      }
    }

    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }

  private static long ResultForGrid(string[] lines)
  {
    var result = 0L;
    var width = lines[0].Length;
    var height = lines.Length;

    // We're exploiting the observation that end points appear in an
    // order that matches their start points
    var startPoints = new List<Point>();
    var endPoints = new List<Point>();
    for (int y = 0; y < height; y++)
    {
      for (int x = 0; x < width; x++)
      {
        if (lines[y][x] == '@')
        {
          startPoints.Add(new Point(x,y));
        }
        else if (lines[y][x] == 'S')
        {
          endPoints.Add(new Point(x,y));
        }
      }
    }

    for (int i = 0; i < startPoints.Count; i++)
    {
      var forwardTracker = ExploreFrom(startPoints[i], lines);
      result += forwardTracker.DistanceTo(endPoints[i]).Value;
    }

    return result;
  }
  
  public static ResultTracker ExploreFrom(Point position, string[] lines)
  {
    var result = new ResultTracker();    
    result.ConsiderResult(position);
    var worklist = new Point[] { position };
    while (worklist.Length > 0)
    {
      result.NextDistance();
      foreach (var prevPosition in worklist)
      {
        foreach (var d in Direction.All)
        {
          var adjacent = prevPosition;
          adjacent.Offset(d.Offset);
          if (lines[adjacent.Y][adjacent.X] != '#')
          {
            result.ConsiderResult(adjacent);
          }
        }
      }
      worklist = result.Frontier().ToArray();
    }
    return result;
  }
}

public class ResultTracker
{
  private readonly Dictionary<Point, int> _shortest = new Dictionary<Point, int>();
  private int _distance = 0;
    
  public void NextDistance()
  {
    _distance++;
  }
  
  public int Distance => _distance;
    
  public void ConsiderResult(Point position)
  {
    if (!_shortest.ContainsKey(position))
    {
      _shortest.Add(position, _distance);
    }
  }
    
  public IEnumerable<Point> Frontier() =>
    _shortest.Where(kvp => kvp.Value == _distance).Select(kvp => kvp.Key);
    
  public int? DistanceTo(Point endPosition)
  {
    if (!_shortest.TryGetValue(endPosition, out var result))
    {
      return null;
    }
    return result;
  }
  
  public IEnumerable<KeyValuePair<Point, int>> Entries => _shortest;
}

// copied from 2024 Day 20
public class Direction
{
  public readonly Point Offset;
  public readonly char Symbol;
    
  private Direction(int x, int y, char symbol)
  {
    Offset = new Point(x, y);
    Symbol = symbol;
  }
    
  public static readonly Direction North = new Direction(0,-1,'^');
  public static readonly Direction East = new Direction(1,0,'>');
  public static readonly Direction South = new Direction(0,1,'v');
  public static readonly Direction West = new Direction(-1,0,'<');
    
  public static Direction[] All = new Direction[] {
    North, East, South, West
  };
    
  public override string ToString() => Symbol.ToString();
}
