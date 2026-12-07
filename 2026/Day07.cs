public static class DaySevenProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();

    SolvePartOne(lines);
  }

  private static void SolvePartOne(string[] lines)
  {
    Dictionary<string, Node> nodes = new();
    foreach (var line in lines)
    {
      var split = line.Split(" ");
      var nodeName = split[0];

      Node node;
      if (!nodes.TryGetValue(nodeName, out node))
      {
        node = new Node(nodeName);
        nodes.Add(nodeName, node);
      }
      if (split[2] == "at")
      {
        var coords = split[3].Split(",");
        var location = new Point(int.Parse(coords[0]), int.Parse(coords[1]));
        node.AddRule(new ExactLocationRule(location));
      }
      else if (split[2] == "between")
      {
        var one = split[3];
        Node nodeOne;
        if (!nodes.TryGetValue(one, out nodeOne))
        {
          nodeOne = new Node(one);
          nodes.Add(one, nodeOne);
        }
        
        var two = split[5];
        Node nodeTwo;
        if (!nodes.TryGetValue(two, out nodeTwo))
        {
          nodeTwo = new Node(two);
          nodes.Add(two, nodeTwo);
        }

        var rule = new EquidistantRule(nodeOne, node, nodeTwo);
        node.AddRule(rule);
        nodeOne.AddRule(rule);
        nodeTwo.AddRule(rule);
      }
      else if (split[3] == "from")
      {
        var coords = split[2].Split(",");
        var offset = new Point(int.Parse(coords[0]), int.Parse(coords[1]));
        Node fromNode;
        if (!nodes.TryGetValue(split[4], out fromNode))
        {
          fromNode = new Node(split[4]);
          nodes.Add(split[4], fromNode);
        }
        var rule = new OffsetRule(fromNode, node, offset);
        node.AddRule(rule);
        fromNode.AddRule(rule);
      }
      else
      {
        throw new NotSupportedException(line);
      }
    }

    // I think there is a simple-ish recursive implementation, but I have
    // a feeling we want to detect cycles
    var worklist = new Queue<string>();
    var reachable = new HashSet<string>();
    worklist.Enqueue("SHOVEL");
    reachable.Add("SHOVEL");
    while (worklist.Any())
    {
      var currNodeName = worklist.Dequeue();
      foreach (var neighbour in nodes[currNodeName].Neighbours)
      {
        var isNew = reachable.Add(neighbour.Name);
        if (isNew)
        {
          worklist.Enqueue(neighbour.Name);
        }
      }
    }

    Console.WriteLine($"{reachable.Count - 1} nodes are reachable from SHOVEL");

    worklist = new Queue<string>(reachable);
    int counter = 0;
    while (worklist.Any())
    {
      var curr = worklist.Dequeue();
      var location = nodes[curr].TryResolve();
      if (!location.HasValue)
        worklist.Enqueue(curr);
      counter++;
      if (counter % 1000 == 0)
        Console.WriteLine($"Tried resolving {counter} times");
      if (counter > 100_000)
        throw new InvalidOperationException("Looks like we're not achieving resolution");
    }
    var shovelLocation = nodes["SHOVEL"].TryResolve().Value;
    Console.WriteLine($"Shovel is at {shovelLocation}.");
    /*
    var breadcrumb = new Stack<string>();
    var reverseInfoNeeded = new Queue<string>();
    worklist.Enqueue("SHOVEL");
    while (worklist.Any())
    {
      var currLocation = worklist.Dequeue();
      string currInstr;
      if (!instr.TryGetValue(currLocation, out currInstr))
      {
        // Maybe this is listed in the values, not the keys?
        reverseInfoNeeded.Enqueue(currLocation);
        Console.WriteLine($"No instructions for {currLocation}");
        continue;
      }
      var instrParts = currInstr.Split(" ");
      if (instrParts[2] == "at")
      {
        breadcrumb.Push($"{currLocation} {currInstr}");
      }
      else if (instrParts[2] == "between")
      {
        breadcrumb.Push($"{currLocation} {currInstr}");
        var one = instrParts[3];
        var two = instrParts[5];
        Console.WriteLine($"Need info about {one} and {two}");
        worklist.Enqueue(one);
        worklist.Enqueue(two);
      }
      else if (instrParts[3] == "from")
      {
        breadcrumb.Push($"{currLocation} {currInstr}");
        Console.WriteLine($"Need info about {instrParts[4]}");
        worklist.Enqueue(instrParts[4]);
      }
      else
      {
        throw new NotSupportedException(currInstr);
      }
    }

    foreach (var crumb in breadcrumb)
    {
      Console.WriteLine(crumb);
    }
    */
    //var partOne = 0;

    //Console.WriteLine(partOne);
  }

  private static void SolvePartTwo(string[] lines)
  {
    var partTwo = 0;

    Console.WriteLine(partTwo);
  }

  private class Node(string name)
  {
    private readonly List<Rule> _related = new();
    private Point? _location = null;

    public string Name => name;
    
    public void AddRule(Rule rule)
    {
      _related.Add(rule);
    }

    public IEnumerable<Node> Neighbours
    {
      get
      {
        var result = new HashSet<Node>(_related.SelectMany(r => r.Nodes));
        result.Remove(this);
        return result;
      }
    }

    public Point? TryResolve()
    {
      if (_location.HasValue)
        return _location;
      
      foreach (var rule in _related)
      {
        var locationFromRule = rule.TryResolve(this);
        if (locationFromRule.HasValue)
        {
          _location = locationFromRule;
          break;
        }
      }
      return _location;
    }
  }

  // Represents a rule that determines the location of a node,
  // possibly in relation to other nodes
  private abstract class Rule
  {
    public abstract IEnumerable<Node> Nodes { get; }

    // It's important that the implementations don't call TryResolve on nodeToLocate!
    public abstract Point? TryResolve(Node nodeToLocate);
  }

  private class ExactLocationRule(Point location) : Rule
  {
    public override IEnumerable<Node> Nodes => Enumerable.Empty<Node>();
    public override Point? TryResolve(Node nodeToLocate) => location;
  }

  private class OffsetRule(Node fromNode, Node toNode, Point offset) : Rule
  {
    public override IEnumerable<Node> Nodes
    {
      get
      {
        yield return fromNode;
        yield return toNode;
      }
    }

    public override Point? TryResolve(Node nodeToLocate)
    {
      if (nodeToLocate == toNode)
      {
        var fromLocation = fromNode.TryResolve();
        if (fromLocation.HasValue)
        {
          var result = fromLocation.Value;
          result.Offset(offset);
          return result;
        }
      }

      if (nodeToLocate == fromNode)
      {
        var toLocation = toNode.TryResolve();
        if (toLocation.HasValue && nodeToLocate == fromNode)
        {
          return new Point(toLocation.Value.X - offset.X, toLocation.Value.Y - offset.Y);
        }
      }
      return null;
    }
  }

  private class EquidistantRule(Node startNode, Node midNode, Node endNode) : Rule
  {
    public override IEnumerable<Node> Nodes
    {
      get
      {
        yield return startNode;
        yield return midNode;
        yield return endNode;
      }
    }

    public override Point? TryResolve(Node nodeToResolve)
    {
      var otherNodes = new HashSet<Node>(Nodes);
      otherNodes.Remove(nodeToResolve);
      var locations = new Dictionary<Node,Point>();

      foreach (var otherNode in otherNodes)
      {
        var otherLocation = otherNode.TryResolve();
        if (!otherLocation.HasValue)
          return null;
        locations.Add(otherNode, otherLocation.Value);
      }

      if (nodeToResolve == startNode)
      {
        var deltaX = locations[endNode].X - locations[midNode].X;
        var deltaY = locations[endNode].Y - locations[midNode].Y;
        var start = locations[midNode];
        return new Point(start.X - deltaX, start.Y - deltaY);
      }
      else if (nodeToResolve == midNode)
      {
        var deltaX = (locations[endNode].X - locations[startNode].X) / 2;
        var deltaY = (locations[endNode].Y - locations[startNode].Y) / 2;
        var start = locations[midNode];
        return new Point(start.X + deltaX, start.Y + deltaY);
      }
      else
      {
        if (nodeToResolve != endNode)
          throw new InvalidOperationException("Should not be possible - programmer error!");
        var deltaX = locations[midNode].X - locations[startNode].X;
        var deltaY = locations[midNode].Y - locations[startNode].Y;
        var start = locations[midNode];
        return new Point(start.X + deltaX, start.Y + deltaY);
      }
    }
  }
}
