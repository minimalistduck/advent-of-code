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
    var searcher = new CombinatorialPathExplorer(cells);
    searcher.FullPathFound += (s, e) => {
      DumpGrid(width, height, grid);
      Console.WriteLine(CostToPrint(width, height, grid));
    };
    searcher.WentFurther += (s, e) => { DumpGrid(width, height, grid); };
    try
    {
      while (searcher.MoveNext())
      {}
    }
    catch (Exception)
    {
      DumpGrid(width, height, grid);
      throw;
    }
  }

  private class Cell
  {
    private const int Directions = 4; // LTRB
    private char _content;
    private readonly Cell[] _adjacentCells = new Cell[Directions];
    private static readonly Dictionary<string,char> Fillers = new();
    private static readonly Dictionary<char,int[]> ConnectedDirections = new();
    private static readonly int[] OppositeDirection = [2,3,0,1];
  
    static Cell()
    {
      Fillers["**--"] = 'J';
      Fillers["*-*-"] = '-';
      Fillers["*--*"] = '7';
      Fillers["-**-"] = 'L';
      Fillers["-*-*"] = '|';
      Fillers["--**"] = 'F';
      foreach (var kvp in Fillers)
      {
        List<int> dirs = new List<int>(2);
        for (int d = 0; d < Directions; d++)
          if (kvp.Key[d] == '*')
            dirs.Add(d);
        ConnectedDirections.Add(kvp.Value, dirs.ToArray());
      }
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

    public List<char> GetPossibleFillers(bool includeEvenIfCreatesCycle)
    {
      var result = new List<char>(4);

      if (VerboseLogging)
      {
        Console.WriteLine($" {_adjacentCells[1].Content}");
        Console.WriteLine($"{_adjacentCells[0].Content}O{_adjacentCells[2].Content}");
        Console.WriteLine($" {_adjacentCells[3].Content}");
      }
      
      var info = GetDirectionInfo();
      if (info.Count(c => c == '-') >= 3)
        return result;

      foreach (var kvp in Fillers)
      {
        if (VerboseLogging)
          Console.WriteLine($"Does {kvp.Value} fit, and would it create a cycle?");
        if (CanAccept(info, kvp.Key)) // logs info
        {
          if (includeEvenIfCreatesCycle || !CreatesCycle(kvp.Value))
          {
            result.Add(kvp.Value);
          }
        }
      }
      return result;
    }

    private bool CreatesCycle(char possibleFiller)
    {
      var anyExitSide = ConnectedDirections[possibleFiller][0];
      var cell = _adjacentCells[anyExitSide];

      var entrySide = OppositeDirection[anyExitSide];
      // Repeatedly pass through cells until either we've reached an end ...
      while (cell.Content != '.') 
      {
        var next = cell.PassThrough(entrySide);
        // ... or we've come full cycle
        if (next.Cell == this)
        {
          if (VerboseLogging)
            Console.WriteLine("Cycle detected");
          return true;
        }

        cell = next.Cell;
        entrySide = OppositeDirection[next.ExitSide];

        if (VerboseLogging)
          Console.WriteLine($"Entered {cell.Content} from direction {entrySide}");
      }
      
      return false;
    }

    private static bool CanAccept(char[] pattern, string exact)
    {
      if (VerboseLogging)
      {
        var pStr = new string(pattern);
        Console.Write($"Does '{exact}' match '{pStr}' ? ");
      }

      var starCountInPattern = pattern.Count(c => c=='*');
      if (starCountInPattern > 2)
      {
        if (VerboseLogging)
          Console.WriteLine("No matches are possible");
        return false;
      }

      for (int d = 0; d < Directions; d++)
      {
        if (exact[d] == '*' && pattern[d] == '-')
        {
          if (VerboseLogging)
            Console.WriteLine("Not a match");
          return false;
        }
        if (starCountInPattern == 2 && pattern[d] == '*' && exact[d] != '*')
        {
          if (VerboseLogging)
            Console.WriteLine("No - exact match needed");
          return false;
        }
      }
      if (VerboseLogging)
        Console.WriteLine("Yes");
      return true;
    }

    // Returns the cell that we exit to, if we enter from entrySide, and our exit side
    private (Cell Cell, int ExitSide) PassThrough(int entrySide)
    {
      if (!ConnectedDirections.ContainsKey(_content))
        throw new InvalidOperationException($"Can only pass through a cell that connects other cells. This one has '{_content}' as its content.");

      var exitDirections = new HashSet<int>(ConnectedDirections[_content]);
      if (!exitDirections.Remove(entrySide))
      {
        var exits = string.Join(",", exitDirections);
        Console.WriteLine($"PROBLEM: entered {_content} on side {entrySide} but the exit directions are {exits}");
      }
      var exitSide = exitDirections.Single();
      return (_adjacentCells[exitSide], exitSide);
    }
  }
  
  private class CombinatorialPathExplorer
  {
    private Cell[] _cellsToExplore;
    private Stack<Alternative> _unexploredAlternatives = new Stack<Alternative>();
    private int _currentPosition;
    
    public CombinatorialPathExplorer(IEnumerable<Cell> cells)
    {
      _cellsToExplore = cells.ToArray();
      _currentPosition = -1;
    }
    
    public event EventHandler FullPathFound;

    public event EventHandler WentFurther;
  
    public bool MoveNext()
    {
      if (GoFurtherIfPossible())
      {
        WentFurther.Invoke(this, EventArgs.Empty);
        return true;
      }
      if (_unexploredAlternatives.Count == 0)
      {
        return false;
      }
      MoveTo(_unexploredAlternatives.Pop());
      return true;
    }
    
    private bool GoFurtherIfPossible()
    {
      var potentialNextPosition = _currentPosition + 1;
      if (potentialNextPosition >= _cellsToExplore.Length)
      {
        FullPathFound.Invoke(this, EventArgs.Empty);
        return false;
      }

      var allowLoop = potentialNextPosition == _cellsToExplore.Length - 1;
      var possibles = _cellsToExplore[potentialNextPosition].GetPossibleFillers(allowLoop);
      if (possibles.Count == 0)
        return false;
        
      _cellsToExplore[potentialNextPosition].UpdateContent(possibles[0]);
      for (var a = 1; a < possibles.Count; a++)
      {
        _unexploredAlternatives.Push(new Alternative(potentialNextPosition, possibles[a]));
      }
  
      _currentPosition = potentialNextPosition;
      return true;
    }
    
    private void MoveTo(Alternative a)
    {
      for (int toClear = _currentPosition; toClear > a.Position; toClear--)
      {
        _cellsToExplore[toClear].UpdateContent('.'); 
      }
      _cellsToExplore[a.Position].UpdateContent(a.CharToTry);
  
      _currentPosition = a.Position;
    }
  }
  
  private class Alternative(int position, char charToTry)
  {
    public int Position => position;
    public char CharToTry => charToTry;
  }
}
