public static class DayNineProgram
{
  private static readonly string[] ExampleOne = [
    "...#..",
    "......",
    "F...F.",
    "L..7..",
    "......",
    "...#.."
  ];

  private static readonly string[] ExampleTwo = [
    "..........",
    ".|.F..|...",
    "..|....-..",
    "...L.F-..J",
    "L...#...-.",
    ".....-...|",
    "..7#L..|..",
    "|.........",
    "..||..-.-.",
    ".........."
  ];

  private static bool VerboseLogging = false;
  
  public static void Main(string[] args)
  {
    Console.WriteLine("EXAMPLES:");
    Solve(ExampleOne);
    Solve(ExampleTwo);

    //var lines = File.ReadAllLines(args[1]).ToArray();
    //Solve(lines);
  }

  private static void Solve(string[] lines)
  {
    Console.WriteLine("PART ONE:");
    var height = lines.Length;
    var width = lines[0].Length;
    var worklist = new List<Cell>();
    
    var grid = new Cell[width,height];
    for (var x = 0; x < width; x++)
    {
      for (var y = 0; y < height; y++)
      {
        var newCell = new Cell(lines[y][x]);
        if (newCell.Content == '.')
          worklist.Add(newCell);
        grid[x,y] = newCell;
      }
    }
    
    for (var y = 0; y < height; y++)
    {
      for (var x = 0; x < width - 1; x++)
        grid[x,y].SetRightCell(grid[x+1,y]);
      for (var x = 1; x < width; x++)
        grid[x,y].SetLeftCell(grid[x-1,y]);
    }
    for (var x = 0; x < width; x++)
    {
      for (var y = 0; y < height - 1; y++)
        grid[x,y].SetBottomCell(grid[x,y+1]);
      for (var y = 1; y < height; y++)
        grid[x,y].SetTopCell(grid[x,y-1]);
    }
    
    var oobCell = new Cell('#');
    for (var x = 0; x < width; x++)
    {
      grid[x,0].SetTopCell(oobCell);
      grid[x,height-1].SetBottomCell(oobCell);
    }
    for (var y = 0; y < height; y++)
    {
      grid[0,y].SetLeftCell(oobCell);
      grid[width-1,y].SetRightCell(oobCell);
    }

    // 2600440999 is too low
    var finalWorklist = SolvePartOne(worklist, width, height, grid, false);

    Console.WriteLine("PART TWO:");
    // 8791603843 is too high!
    SolvePartTwo(finalWorklist, width, height, grid);
  }

  private static List<Cell> SolvePartOne(IEnumerable<Cell> initialWorklist, int width, int height, Cell[,] grid, bool dumpFinalGrid)
  {
    var worklist = initialWorklist.ToList();
    int prevCount;
    do {
      var nextWorklist = new List<Cell>();
      prevCount = worklist.Count;
      if (VerboseLogging)
        Console.WriteLine($"In this pass, we will examine {prevCount} cells.");
      //VerboseLogging = prevCount == 19;
      foreach (var cell in worklist)
      {
        if (!cell.TryResolve())
        {
          nextWorklist.Add(cell);
        }
      }
      worklist = nextWorklist;
    } while (worklist.Count < prevCount);

    Console.WriteLine($"After all updates, there were {worklist.Count} unfilled cells.");

    var partOne = CostToPrint(width, height, grid);
    
    if (dumpFinalGrid)
      DumpGrid(width, height, grid);
    
    Console.WriteLine(partOne);

    return worklist;
  }

  private static void DumpGrid(int width, int height, Cell[,] grid)
  {
    StringBuilder gridDump = new StringBuilder();
    for (var y = 0; y < height; y++)
    {
      for (var x = 0; x < width; x++)
      {
        gridDump.Append(grid[x,y].Content);
      }
      gridDump.AppendLine();
    }
    Console.Write(gridDump);
  }

  private static long CostToPrint(int width, int height, Cell[,] grid)
  {
    var basePrintTimes = new Dictionary<char,long>();
    basePrintTimes['|'] = 2L;
    basePrintTimes['-'] = 3L;
    basePrintTimes['F'] = 5L;
    basePrintTimes['7'] = 7L;
    basePrintTimes['L'] = 11L;
    basePrintTimes['J'] = 13L;
    basePrintTimes['.'] = 0L;
    basePrintTimes['#'] = 0L;

    var result = 0L;
    for (var y = 0; y < height; y++)
    {
      for (var x = 0; x < width; x++)
      {
        result += (1L + y + x*1000L) * basePrintTimes[grid[x,y].Content];
      }
    }
    return result;
  }

  private static void SolvePartTwo(List<Cell> cells, int width, int height, Cell[,] grid)
  {
    VerboseLogging = true;
    var searcher = new Searcher(cells);
    searcher.Found += (s, e) => {
      DumpGrid(width, height, grid);
      Console.WriteLine(CostToPrint(width, height, grid));
    };
    searcher.FoundAmbiguous += (s, e) => {
      var possStr = new string(e.Possibles);
      Console.WriteLine($"Found that cell marked O could take any of {possStr}. This shouldn't be possible.");
      DumpGrid(width, height, grid);
    };
    try
    {
      searcher.Search();
    }
    catch (InvalidOperationException)
    {
      Console.WriteLine(searcher.GetSearchLog());
      throw;
    }
  }

  private class AmbiguousEventArgs(List<char> possibles)
  {
    public char[] Possibles => possibles.ToArray();
  }

  private class Searcher
  {
    private readonly Cell[] _cellsToFill;
    private Queue<char>[] _unexplored;
    private char[] _exploring;
    private int _exploringLength;
    private StringBuilder _searchLog;
    
    public Searcher(IEnumerable<Cell> unfilledCells)
    {
      _cellsToFill = unfilledCells.ToArray();
      _unexplored = new Queue<char>[_cellsToFill.Length];
      for (int i = 0; i < _cellsToFill.Length; i++)
      {
        _unexplored[i] = new Queue<char>();
      }
      _exploring = Enumerable.Repeat('.', _cellsToFill.Length).ToArray();
      _exploringLength = 0;

      _searchLog = new StringBuilder();
    }

    public event EventHandler Found;

    public event EventHandler<AmbiguousEventArgs> FoundAmbiguous;

    public bool TryMoveNext()
    {
      if (_exploringLength == _cellsToFill.Length)
        return false;
      
      var possibles = _cellsToFill[_exploringLength].GetPossibleFillers();
      if (!possibles.Any())
      {
        _searchLog.Append("nX");
        return false;
      }

      _exploring[_exploringLength] = possibles[0];
      _cellsToFill[_exploringLength].UpdateContent(possibles[0]);

      if (_unexplored[_exploringLength].Any())
      {
        throw new InvalidOperationException($"The unexplored queue at position {_exploringLength} is not empty");
      }
      
      for (int p = 1; p < possibles.Count; p++)
      {
        _unexplored[_exploringLength].Enqueue(possibles[p]);
      }

      //if (VerboseLogging)
      //{
      //  var log = new string(_exploring.Take(_exploringLength).ToArray());
      //  Console.WriteLine(log);
      //  if (_searchLog.Length > 5000)
      //    VerboseLogging = false;
      //}

      if (_exploringLength == _cellsToFill.Length)
      {
        if (possibles.Count > 1)
        {
          var oldContent = _cellsToFill[_exploringLength].Content;
          _cellsToFill[_exploringLength].UpdateContent('O');
          FoundAmbiguous.Invoke(this, new AmbiguousEventArgs(possibles));
          _cellsToFill[_exploringLength].UpdateContent(oldContent);
          //throw new InvalidOperationException("The last cell had multiple possible fillers. How can that be?");
        }
        else
        {
          Found.Invoke(this, EventArgs.Empty);
        }
      }

      if (VerboseLogging)
        _searchLog.Append("nY");
      
      _exploringLength++;
      return true;
    }

    public bool TryMoveSideways()
    {
      if (!_unexplored[_exploringLength].Any())
      {
        if (VerboseLogging)
          _searchLog.Append("sX");
        return false;
      }

      var newChar = _unexplored[_exploringLength].Dequeue();
      _exploring[_exploringLength] = newChar;
      _cellsToFill[_exploringLength].UpdateContent(newChar);

      if (VerboseLogging)
        _searchLog.Append("sY");
      return true;
    }

    public void Backtrack()
    {
      // I don't **think** we need to reset the character at _exploringLength
      _exploringLength--;

      if (TryMoveSideways())
      {
        _exploringLength++;
      }
      else
      {
        _exploring[_exploringLength] = '.';
        _cellsToFill[_exploringLength].UpdateContent('.');
        if (VerboseLogging)
          _searchLog.Append("b");
      }
    }

    public string SnapshotOfState()
    {
      var result = new StringBuilder();
      result.AppendLine(new string(_exploring));
      result.Append(new string(' ', _exploringLength-1));
      result.AppendLine("^");

      var queues = _unexplored.Select(q => q.ToArray()).ToArray();
      for (var i = 0; i < 6; i++)
      {
        for (var q = 0; q < queues.Length; q++)
        {
          result.Append((queues[q].Length > i) ? queues[q][i] : ' ');
        }
        result.AppendLine();
      }
      return result.ToString();
    }

    public void Search()
    {
      var stepCounter = 0L;
      do
      {
        stepCounter++;
        if (!TryMoveNext())
        {
          Backtrack();
        }

        if (VerboseLogging && stepCounter % 1000L == 0)
        {
          Console.WriteLine(SnapshotOfState());
        }
      } while (_exploringLength != 0);
    }

    public string GetSearchLog()
    {
      return _searchLog.ToString();
    }
  }

  private class Cell
  {
    private const int Directions = 4; // LTRB
    private char _content;
    private readonly Cell[] _adjacentCells = new Cell[Directions];
    private static readonly Dictionary<string,char> Fillers = new();
  
    static Cell()
    {
      Fillers["**--"] = 'J';
      Fillers["*-*-"] = '-';
      Fillers["*--*"] = '7';
      Fillers["-**-"] = 'L';
      Fillers["-*-*"] = '|';
      Fillers["--**"] = 'F';
    }
    
    public Cell(char content)
    {
      _content = content;
    }
    
    public char Content => _content;
    
    private static readonly string[] IncomingFromDirection = new string[] {
      "F-L", // left
      "|7F", // top
      "7-J", // right
      "|JL", // bottom
    };
    
    private static readonly string[] BlockersInDirection = new string[] {
      "#|J7", // left
      "#-JL", // top
      "#|FL", // right
      "#-7F", // bottom
    };

    private char[] GetDirectionInfo()
    {
      char[] info = new char[Directions];
      for (int d = 0; d < Directions; d++)
      {
        if (IncomingFromDirection[d].Contains(_adjacentCells[d].Content))
        {
          info[d] = '*';
        }
        else if (BlockersInDirection[d].Contains(_adjacentCells[d].Content))
        {
          info[d] = '-';
        }
        else
        {
          info[d] = '?';
        }
      }
      return info;
    }
    
    public bool TryResolve()
    {
      var info = GetDirectionInfo();
      var key = new string(info);
      // if the in and out are certain, we know the ?'s are -'s
      if (info.Count(c => c == '*') == 2)
        key = key.Replace("?", "-");
      // if two exits are blocked, we know any ? is *
      if (info.Count(c => c == '-') == 2)
        key = key.Replace("?", "*");
      char newContent;
      if (!Fillers.TryGetValue(key, out newContent))
      {
        if (VerboseLogging)
          Console.WriteLine($"Didn't find {key}");
        return false;
      }
      if (VerboseLogging)
        Console.WriteLine($"Based on {key}, updating to {newContent}");
      UpdateContent(newContent);
      return true;
    }
    
    public void UpdateContent(char newContent)
    {
      _content = newContent;
    }
  
    public void SetLeftCell(Cell other)
    {
      _adjacentCells[0] = other;
    }
    
    public void SetTopCell(Cell other)
    {
      _adjacentCells[1] = other;
    }
    
    public void SetRightCell(Cell other)
    {
      _adjacentCells[2] = other;
    }
  
    public void SetBottomCell(Cell other)
    {
      _adjacentCells[3] = other;
    }

    public List<char> GetPossibleFillers()
    {
      var result = new List<char>(4);
      
      var info = GetDirectionInfo();
      if (info.Count(c => c == '-') >= 3)
        return result;

      foreach (var kvp in Fillers)
      {
        if (CanAccept(info, kvp.Key))
        {
          result.Add(kvp.Value);
        }
      }
      return result;
    }

    private static bool CanAccept(char[] pattern, string exact)
    {
      for (int d = 0; d < Directions; d++)
      {
        if (exact[d] == '*' && pattern[d] == '-')
          return false;
      }
      return true;
    }
  }
}
