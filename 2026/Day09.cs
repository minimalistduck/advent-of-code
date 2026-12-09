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
    SolvePartOne(ExampleOne, true);
    SolvePartOne(ExampleTwo, true);

    Console.WriteLine("PART ONE:");
    var lines = File.ReadAllLines(args[1]).ToArray();
    // 2600440999 is too low
    SolvePartOne(lines, false);
  }

  private static void SolvePartOne(string[] lines, bool dumpFinalGrid)
  {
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

    int prevCount;
    do {
      var nextWorklist = new List<Cell>();
      prevCount = worklist.Count;
      Console.WriteLine($"In this pass, we will examine {prevCount} cells.");
      VerboseLogging = prevCount == 19;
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

    var basePrintTimes = new Dictionary<char,long>();
    basePrintTimes['|'] = 2L;
    basePrintTimes['-'] = 3L;
    basePrintTimes['F'] = 5L;
    basePrintTimes['7'] = 7L;
    basePrintTimes['L'] = 11L;
    basePrintTimes['J'] = 13L;
    basePrintTimes['.'] = 0L;
    basePrintTimes['#'] = 0L;

    var partOne = 0L;
    StringBuilder gridDump = new StringBuilder();
    for (var y = 0; y < height; y++)
    {
      for (var x = 0; x < width; x++)
      {
        gridDump.Append(grid[x,y].Content);
        partOne += (1L + y + x*1000L) * basePrintTimes[grid[x,y].Content];
      }
      gridDump.AppendLine();
    }

    if (dumpFinalGrid)
      Console.Write(gridDump);
    Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }

  private class Cell
  {
    private const int Directions = 4; // LTRB
    private char _content;
    private readonly Cell[] _adjacentCells = new Cell[Directions];
    private static readonly Dictionary<string,char> Fillers = new();
  
    static Cell()
    {
      // TODO: The distinction between * and ? isn't doing anything
      Fillers["**--"] = 'J';
      Fillers["*?--"] = 'J';
      Fillers["?*--"] = 'J';
      Fillers["??--"] = 'J';
      
      Fillers["*-*-"] = '-';
      Fillers["*-?-"] = '-';
      Fillers["?-*-"] = '-';
      Fillers["?-?-"] = '-';
      
      Fillers["*--*"] = '7';
      Fillers["*--?"] = '7';
      Fillers["?--*"] = '7';
      Fillers["?--?"] = '7';
      
      Fillers["-**-"] = 'L';
      Fillers["-*?-"] = 'L';
      Fillers["-?*-"] = 'L';
      Fillers["-??-"] = 'L';
      
      Fillers["-*-*"] = '|';
      Fillers["-*-?"] = '|';
      Fillers["-?-*"] = '|';
      Fillers["-?-?"] = '|';
      
      Fillers["--**"] = 'F';
      Fillers["--*?"] = 'F';
      Fillers["--?*"] = 'F';
      Fillers["--??"] = 'F';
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
    
    public bool TryResolve()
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
      var key = new string(info);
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
    
    private void UpdateContent(char newContent)
    {
      if (_content != '.')
        throw new InvalidOperationException($"Cell's content had already been set to {_content}");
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
  }
}
