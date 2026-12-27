public static class DaySevenProgram
{
  public static void Main(string[] args)
  {
    var lines = File.ReadAllLines(args[1]).ToArray();
    Func<string, string> mapperFunc = MapperFunc(forPartTwo: true);

    Dictionary<string, Node> nodes = new();
    foreach (var line in lines)
    {
      var split = line.Split(" ");
      var nodeName = mapperFunc(split[0]);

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
        var one = mapperFunc(split[3]);
        Node nodeOne;
        if (!nodes.TryGetValue(one, out nodeOne))
        {
          nodeOne = new Node(one);
          nodes.Add(one, nodeOne);
        }
        
        var two = mapperFunc(split[5]);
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
        var other = mapperFunc(split[4]);
        Node fromNode;
        if (!nodes.TryGetValue(other, out fromNode))
        {
          fromNode = new Node(other);
          nodes.Add(other, fromNode);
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

    //Solve(nodes, "SHOVEL");
    Solve(nodes, "X", true);
  }

  private static Func<string, string> MapperFunc(bool forPartTwo)
  {
    var aliaser = new Dictionary<string, string>();
    if (forPartTwo)
    {
      aliaser["JVTC"]="WSMKKN";
      aliaser["JJ"]="PVR";
      aliaser["BCVDJV"]="DCN";
      aliaser["SCGDC"]="RDTN";
      aliaser["TVDBW"]="VWVF";
      aliaser["QKCF"]="DK";
      aliaser["JJ"]="WJHBF";
      aliaser["DCN"]="WCWQDV";
      aliaser["DGF"]="GHMW";
      aliaser["DK"]="NG";
      aliaser["BSKCH"]="HNM";
      aliaser["NBFWH"]="WVCN";
      aliaser["PP"]="BQV";
      aliaser["RT"]="HM";
      aliaser["PTCD"]="PQ";
      aliaser["VHQ"]="VDPQ";
      aliaser["NV"]="QDNDBB";
      aliaser["CSBB"]="STKN";
      aliaser["QJPCB"]="WHHKSS";
      aliaser["SSMV"]="RRB";
      aliaser["HRMNK"]="VS";
      aliaser["WDP"]="CPWK";
      aliaser["NWKJK"]="KNQV";
      aliaser["DFDBV"]="HQMC";
      aliaser["MJTM"]="TWM";
      aliaser["KCWCKJ"]="GJR";
      aliaser["QBR"]="SKW";
      aliaser["CRTS"]="MJNTG";
      aliaser["CG"]="VHTGF";
      aliaser["SKW"]="GPWQ";
      aliaser["TJSGPP"]="VDD";
      aliaser["PS"]="KKK";
      aliaser["TCTPF"]="QMM";
      aliaser["VDD"]="JJWVSR";
      aliaser["KSM"]="MNP";
      aliaser["JDKDCQ"]="SK";
      aliaser["SNB"]="JBMQD";
      aliaser["TCTPF"]="NMQRH";
      aliaser["BQCG"]="MMFHD";
      aliaser["TR"]="KP";
      aliaser["SPN"]="WVQJ";
      aliaser["BSSS"]="QKSKQG";
      aliaser["SK"]="WWDMFS";
      aliaser["PBT"]="HP";
      aliaser["SPN"]="KHPG";
      aliaser["WNPBWT"]="NCWNBR";
      aliaser["NHQQN"]="WVN";
      aliaser["NJTPKW"]="DCVGV";
      aliaser["VSSRH"]="WD";
      aliaser["QFMQM"]="VGRCSQ";
      aliaser["FQ"]="SBS";
      aliaser["FJTBPK"]="DMHPJG";
      aliaser["QKSKQG"]="JJKGFD";
      aliaser["PM"]="SHFCNH";
      aliaser["HJRWCF"]="GSW";
      aliaser["MQ"]="DKCVW";
      aliaser["CC"]="WQ";
      aliaser["KHPG"]="VGCQ";
      aliaser["DCVGV"]="NHTD";
      aliaser["WGQWN"]="MNGTKR";
      aliaser["HDVDT"]="TBHMW";
      aliaser["VGCQ"]="GP";
      aliaser["GDBBSB"]="FFHB";
      aliaser["KBB"]="DNDW";
      aliaser["PVP"]="GWKNQQ";
      aliaser["VHRNV"]="QQWDF";
      aliaser["JDWTCD"]="VSJTW";
      aliaser["SKW"]="GPWQ";
      aliaser["VDD"]="JJWVSR";
      aliaser["SK"]="WWDMFS";
      aliaser["KHPG"]="WVQJ";
      aliaser["QKSKQG"]="JJKGFD";
      aliaser["KHPG"]="VGCQ";
      aliaser["NMQRH"]="QMM";
      aliaser["VGCQ"]="GP";
      aliaser["DCVGV"]="NHTD";
      aliaser["DCN"]="WCWQDV";
      aliaser["DK"]="NG";
      aliaser["PVR"]="WJHBF";
    }
    return x =>
    {
      if (!aliaser.TryGetValue(x, out string result))
      {
        result = x;
      }
      if (x.Equals("SKW"))
      {
        Console.WriteLine($"{x} --> {result}");
      }
      return result;
    };
  }

  private static void Solve(Dictionary<string, Node> nodes, string target, bool verboseLogging = false)
  {
    // I think there is a simple-ish recursive implementation, but I have
    // a feeling we want to detect cycles
    var worklist = new Queue<string>();
    var reachable = new HashSet<string>();
    worklist.Enqueue(target);
    reachable.Add(target);
    while (worklist.Any())
    {
      var currNodeName = worklist.Dequeue();
      if (verboseLogging)
      {
        var rules = string.Join("; ", nodes[currNodeName].Rules);
        Console.WriteLine($"{currNodeName} - {rules}");
      }
      foreach (var neighbour in nodes[currNodeName].Neighbours)
      {
        var isNew = reachable.Add(neighbour.Name);
        if (isNew)
        {
          worklist.Enqueue(neighbour.Name);
        }
      }
    }

    Console.WriteLine($"{reachable.Count - 1} nodes are reachable from {target}");

    worklist = new Queue<string>(reachable);
    int sinceLastUpdate = 0;
    while (worklist.Any() && sinceLastUpdate != worklist.Count)
    {
      var curr = worklist.Dequeue();
      var location = nodes[curr].TryResolve();
      if (location.HasValue)
      {
        sinceLastUpdate = 0;
      }
      else
      {
        worklist.Enqueue(curr);
        sinceLastUpdate++;
      }
    }
    if (worklist.Any())
    {
      if (!nodes[target].TryResolve().HasValue)
      {
        ExtendedDiagnosis(worklist, nodes);
        throw new NotSupportedException($"This algorithm is not capable of locating {worklist.Count} of the nodes.");
      }
    }
    var targetLocation = nodes[target].TryResolve().Value;
    Console.WriteLine($"{target} is at {targetLocation}.");
  }

  private static void ExtendedDiagnosis(IEnumerable<string> remaining, Dictionary<string, Node> nodes)
  {
    var relevantRuleSet = new HashSet<Rule>();
    
    var relevantNodes = new Dictionary<string, Node>();
    foreach (var r in remaining)
    {
      var node = nodes[r];
      relevantNodes[r] = node;
      relevantRuleSet.UnionWith(node.Rules);
    }

    foreach (var topNode in relevantNodes.OrderByDescending(kvp => kvp.Value.RuleCount).Take(5))
    {
      Console.WriteLine(topNode.Value);
    }

    Console.WriteLine("Looking for pairs of rules that imply node aliases:");
    var relevantRules = relevantRuleSet.OfType<EquidistantRule>().ToArray();
    for (int i = 0; i < relevantRules.Length - 1; i++)
    {
      for (int j = i+1; j < relevantRules.Length; j++)
      {
        if (relevantRules[i].Equals(relevantRules[j]))
          continue;
        
        var iRuleNodes = relevantRules[i].Nodes.Select(n => n.Name).ToArray();
        var jRuleNodes = relevantRules[j].Nodes.Select(n => n.Name).ToArray();
        if (iRuleNodes[0] == jRuleNodes[0] && iRuleNodes[1] == jRuleNodes[1])
        {
          Console.WriteLine($"{iRuleNodes[2]}={jRuleNodes[2]}");
        }
        else if (iRuleNodes[0] == jRuleNodes[0] && iRuleNodes[2] == jRuleNodes[2])
        {
          Console.WriteLine($"{iRuleNodes[1]}={jRuleNodes[1]}");
        }
        else if (iRuleNodes[1] == jRuleNodes[1] && iRuleNodes[2] == jRuleNodes[2])
        {
          Console.WriteLine($"{iRuleNodes[0]}={jRuleNodes[0]}");
        }
        else
        {
          Array.Reverse(jRuleNodes);
          if (iRuleNodes[0] == jRuleNodes[0] && iRuleNodes[1] == jRuleNodes[1])
          {
            Console.WriteLine($"{iRuleNodes[2]}={jRuleNodes[2]}");
          }
          else if (iRuleNodes[0] == jRuleNodes[0] && iRuleNodes[2] == jRuleNodes[2])
          {
            Console.WriteLine($"{iRuleNodes[1]}={jRuleNodes[1]}");
          }
          else if (iRuleNodes[1] == jRuleNodes[1] && iRuleNodes[2] == jRuleNodes[2])
          {
            Console.WriteLine($"{iRuleNodes[0]}={jRuleNodes[0]}");
          }
        }
      }
    }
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

    public bool IsResolved => _location.HasValue;

    public IEnumerable<Rule> Rules => _related;

    public int RuleCount => _related.Count;

    public override string ToString()
    {
      var rules = string.Join("; ", _related);
      return $"{Name} - {rules}";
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

    public override string ToString() =>
      $"At {location}";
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
      if (nodeToLocate == toNode && fromNode.IsResolved)
      {
        var result = fromNode.TryResolve().Value;
        result.Offset(offset);
        return result;
      }

      if (nodeToLocate == fromNode && toNode.IsResolved)
      {
        var toLocation = toNode.TryResolve();
        return new Point(toLocation.Value.X - offset.X, toLocation.Value.Y - offset.Y);
      }
      
      return null;
    }

    public override string ToString() =>
      $"{fromNode.Name}|{offset}|{toNode.Name}";
  }

  private class EquidistantRule(Node startNode, Node midNode, Node endNode) : Rule
  {
    public Node StartNode => startNode;
    public Node MidNode => midNode;
    public Node EndNode => endNode;
    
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
      if (otherNodes.Any(n => !n.IsResolved))
        return null;

      var locations = new Dictionary<Node,Point>();
      foreach (var otherNode in otherNodes)
      {
        locations.Add(otherNode, otherNode.TryResolve().Value);
      }

      if (nodeToResolve == startNode)
      {
        var start = locations[midNode];
        var deltaX = locations[endNode].X - locations[midNode].X;
        var deltaY = locations[endNode].Y - locations[midNode].Y;
        return new Point(start.X - deltaX, start.Y - deltaY);
      }
      else if (nodeToResolve == midNode)
      {
        var start = locations[startNode];
        var deltaX = (locations[endNode].X - locations[startNode].X) / 2;
        var deltaY = (locations[endNode].Y - locations[startNode].Y) / 2;
        return new Point(start.X + deltaX, start.Y + deltaY);
      }
      else
      {
        if (nodeToResolve != endNode)
          throw new InvalidOperationException("Should not be possible - programmer error!");
        var start = locations[midNode];
        var deltaX = locations[midNode].X - locations[startNode].X;
        var deltaY = locations[midNode].Y - locations[startNode].Y;
        return new Point(start.X + deltaX, start.Y + deltaY);
      }
    }

    public override bool Equals(object obj)
    {
      var other = obj as EquidistantRule;
      if (other is null)
        return false;
      if (other.MidNode != midNode)
        return false;
      if (other.StartNode == startNode && other.EndNode == endNode)
        return true;
      if (other.StartNode == endNode && other.EndNode == startNode)
        return true;
      return false;
    }

    // TODO: We should override GetHashCode in a way that's consistent with Equals
    //public override int GetHashCode() => ToString().GetHashCode();

    public override string ToString() =>
      $"{startNode.Name}|{midNode.Name}|{endNode.Name}";
  }
}
