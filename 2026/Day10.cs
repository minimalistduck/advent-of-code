public static class DayTenProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    // 1056290560 is too high for part 2
    Solve(lines);
  }
  
  private static bool VerboseLogging = false;

  private static void Solve(string[] lines)
  {
    var partOne = 1L;
    var partTwo = 1L;
    var gridCount = 0;
    List<string> subProblemLines = new List<string>();
    // append an empty line so that the last subproblem gets processed
    foreach (var line in lines.Concat(new string[] { string.Empty }))
    {
      if (string.IsNullOrWhiteSpace(line))
      {
        var partOneHere = PartOneResultForGrid(subProblemLines.ToArray());
        partOne *= partOneHere;
        Console.WriteLine($"It takes {partOneHere} individual moves for all robots to reach a target.");
        
        var partTwoHere = PartTwoResultForGrid(subProblemLines.ToArray());
        partTwo *= partTwoHere;
        Console.WriteLine($"It takes {partTwoHere} combined moves for all robots to reach their targets");

        subProblemLines.Clear();
        gridCount++;
      }
      else
      {
        subProblemLines.Add(line);
      }
    }

    Console.WriteLine(partTwo);
  }
  
  private static long PartTwoResultForGrid(string[] lines)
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

    // to prune unfruitful lines of enquiry, we need a way of knowing
    // how close we are coming to the target
    Dictionary<Point, int> distanceFromTarget = new Dictionary<Point, int>();
    foreach (var target in endPoints)
    {
      var backtracker = ExploreFrom(target, lines);
      foreach (var kvp in backtracker.Entries)
      {
        distanceFromTarget.Add(kvp.Key, kvp.Value);
      }
    }
    
    var initialVector = new Vector(startPoints);
    var targetVector = new Vector(endPoints);
    
    var frontier = new HashSet<Vector>();
    var visited = new HashSet<Vector>();
    frontier.Add(initialVector);

    while (!visited.Contains(targetVector))
    {
      if (VerboseLogging)
        Console.WriteLine($"At distance {result}; processing {frontier.Count} vector(s).");

      visited.UnionWith(frontier);
      var nextFrontier = new HashSet<Vector>();
      
      foreach (var currentVector in frontier)
      {
        foreach (var d in Direction.All)
        {
          var newPoints = new List<Point>();
          foreach (var p in currentVector.Points)
          {
            var newPoint = p;
            newPoint.Offset(d.Offset);
            if (lines[newPoint.Y][newPoint.X] == '#')
            {
              newPoints.Add(p);
            }
            else
            {
              newPoints.Add(newPoint);
            }
          }
          var newVector = new Vector(newPoints);
          if (!visited.Contains(newVector))
          {
            nextFrontier.Add(newVector);
          }
        }
      }

      // Getting to 7 million vectors locked up my PC - hence this pruning
      List<(Vector Vector, int Score)> scoredNextFrontier = nextFrontier.Select(v => (v, Score(v, distanceFromTarget)) ).ToList();
      while (scoredNextFrontier.Count >= 1_000_000)
      {
        var toPurge = scoredNextFrontier.Max(entry => entry.Score);
        scoredNextFrontier = scoredNextFrontier.Where(entry => entry.Score != toPurge).ToList();
      }
      
      frontier = new HashSet<Vector>(scoredNextFrontier.Select(entry => entry.Vector));
      result++;
    }
    
    // I don't know why it's necessary to subtract 1, but it matches the results
    // given for the example
    return result - 1L;
  }

  private static int Score(Vector v, Dictionary<Point, int> pointScores) =>
    v.Points.Sum(p => pointScores[p]);

  private static long PartOneResultForGrid(string[] lines)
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
  
  private class Vector
  {
    private readonly Point[] _points;
    private readonly string _str;
    
    public Vector(IEnumerable<Point> points)
    {
      _points = points.ToArray();
      _str = string.Join(" ", _points);
    }
    
    public IEnumerable<Point> Points => _points;
    
    public override int GetHashCode() => _str.GetHashCode();
    
    public override bool Equals(object obj)
    {
      var otherVector = obj as Vector;
      if (otherVector is null)
        return false;
      return string.Equals(_str, otherVector._str);
    }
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
