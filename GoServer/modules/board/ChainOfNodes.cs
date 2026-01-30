using System.Collections;
using GoServer.modules.board.@enum;

namespace GoServer.modules.board
{
  public class ChainOfNodes
  {

    public int Id { get; private set; }
    public List<Node> NodeList { get; private set; }
    // list of unique liberties generated from checking nodeList
    public HashSet<Node> Liberties { get; private set; }

    public ChainOfNodes(Node firstNode, int id = 0)
    {
      if (firstNode == null)
      {
        throw new Exception("Cannot create a chain with no initial node");
      }
      this.Id = id;
      firstNode.ChainId = this.Id;
      this.NodeList = [];
      this.Liberties = [];

      AddNode(firstNode);
    }

    public void AddNode(Node node)
    {
      if (node == null)
      {
        // invalid input, exception here
        throw new Exception("Cannot add an empty Node to a Chain");
      }
      this.NodeList.Add(node);
      this.UpdateLiberties();
    }

    public void AddNode(Node[] nodes)
    {
      if (nodes == null)
      {
        // invalid input, exception here
        throw new Exception("Cannot add an empty sequence of Nodes to a Chain");
      }
      foreach (Node node in nodes)
      {
        if (node == null)
        {
          // invalid input, exception here
          throw new Exception("Cannot add an empty Node to a Chain");
        }
        this.NodeList.Add(node);
      }
      //update liberties only once
      this.UpdateLiberties();
    }

    private static bool IsOpenNode(Node node)
    {
      return node != null && node.value == NodeValuesEnum.OPEN_PIECE;
    }

    public void UpdateLiberties()
    {
      this.Liberties = new HashSet<Node>();
      foreach (Node n in this.NodeList)
      {
        if (n == null)
        {
          throw new Exception("Cannot have null nodes as part of a chain!");
        }
        // if current node is open
        // then this must be a chain of open nodes
        // so also push the node list as liberty
        if (IsOpenNode(n))
        {
          this.Liberties.Add(n);
        }
        //check the P|E chain
        if (IsOpenNode(n.North))
        {
          this.Liberties.Add(n.North);
        }
        if (IsOpenNode(n.East))
        {
          this.Liberties.Add(n.East);
        }
        if (IsOpenNode(n.West))
        {
          this.Liberties.Add(n.West);
        }
        if (IsOpenNode(n.South))
        {
          this.Liberties.Add(n.South);
        }
      }
    }

  }
}