public static class DaySixProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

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

    SolvePartOne(graph);

    SolvePartTwo(graph);
  }

  private static void SolvePartOne(Graph graph)
  {
    var explored = new HashSet<string>(graph.OuterNodes);
    var size = explored.Count;
    var currentWorklist = new Queue<string>(graph.OuterNodes);
    var nextWorklist = new Queue<string>();
    while (currentWorklist.Count > 1)
    {
      while (currentWorklist.Any())
      {
        var a = currentWorklist.Dequeue();
        var reachable = graph.NodesAdjacentTo(a);
        foreach (var b in reachable)
        {
          if (explored.Add(b))
            nextWorklist.Enqueue(b);
        }
      }
      currentWorklist = nextWorklist;
      nextWorklist = new Queue<string>();
    }
    if (currentWorklist.Count != 1)
      throw new InvalidOperationException($"Expected to have 1 node remaining, not {currentWorklist.Count}");

    Console.WriteLine(currentWorklist.Dequeue());
    //var partOne = 0;

    //Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(Graph graph)
  {
    var corners = graph.Corners;

    foreach (var keyNode in new string[] { "1","2","3","2026" })
    {
      foreach (var cornerNode in corners)
      {
        var d = graph.ShortestDistance(cornerNode, keyNode);
        Console.WriteLine($"Shortest distance from corner {cornerNode} to {keyNode} is {d}");
      }
    }
    // I hope the above gives enough information to work out the solution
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

    public IEnumerable<string> Corners
    {
      get
      {
        var cornersInAnyOrder = _adj.Where(kvp => kvp.Value.Count == 2)
          .Select(kvp => kvp.Key).ToArray();
        var explored = new HashSet<string>();
        var curr = cornersInAnyOrder[0];
        do
        {
          do
          {
            explored.Add(curr);
            var adjacentEdgeNodes = new HashSet<string>(_adj[curr].Where(n => _adj[n].Count < 4));
            adjacentEdgeNodes.ExceptWith(explored);
            curr = adjacentEdgeNodes.FirstOrDefault();
          } while (curr is not null && _adj[curr].Count > 2);
          yield return curr ?? cornersInAnyOrder[0]; // curr null => come full circle
        } while (curr is not null);
      }
    }

    public int ShortestDistance(string a, string b)
    {
      var explored = new HashSet<string>();
      var d = 0;
      var frontier = new HashSet<string>();
      frontier.Add(a);
      do
      {
        var nextFrontier = new HashSet<string>();
        foreach (var n in frontier)
        {
          nextFrontier.UnionWith(_adj[n]);
        }
        explored.UnionWith(frontier);
        nextFrontier.ExceptWith(explored);
        frontier = nextFrontier;
        d++;
      } while (!frontier.Contains(b));
      return d;
    }
  }
}
