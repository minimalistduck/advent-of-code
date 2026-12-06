public static class DaySixProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    var graph = new Graph();
    foreach (var line in lines)
    {
      var split = line.Split("-");
      var tos = split[1].Split(",");
      foreach (var n in tos)
      {
        graph.AddEdge(split[0], n);
      }
    }

    Console.WriteLine($"There are {graph.OuterNodes.Count()} edge or corner nodes");
    
    //var partOne = 0;

    //Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }

  private class Graph
  {
    private readonly Dictionary<string, HashSet<string>> _adj = new();

    //public void AddNode(string nodeName)
    //{
    //  _adj.Add(nodeName, new HashSet<string>());
    //}

    public void AddEdge(string node, string otherNode)
    {
      AddDirectedEdge(node, otherNode);
      AddDirectedEdge(otherNode, node);
    }

    private void AddDirectedEdge(string a, string b)
    {
      HashSet<string> nodeAdj;
      if (!_adj.TryGetValue(a, out nodeAdj))
      {
        nodeAdj = new HashSet<string>();
        _adj[a] = nodeAdj;
      }
      nodeAdj.Add(b);
    }

    public IEnumerable<string> OuterNodes
    {
      get
      {
        return _adj.Where(kvp => kvp.Value.Count < 4).Select(kvp => kvp.Key);
      }
    }

    public IEnumerable<string> NodesAdjacentTo(string nodeName)
    {
      return _adj[nodeName];
    }
  }
}
