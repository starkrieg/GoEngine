using System.Collections;
using GoServer.modules.board.@enum;

namespace GoServer.modules.board
{
    public class NodeBoard {

        private int[,] simpleBoard;
        private Node[,] board = new Node[5,5];
        private List<ChainOfNodes> chains = [];

        private int lastChainId = -1;

        public NodeBoard(int[,] simpleBoard) {
          this.simpleBoard = simpleBoard;
          BuildNodeBoard();
        }

        public NodeValuesEnum GetNodeValuesEnumFromInt(int input) {
            return Enum.Parse<NodeValuesEnum>(input.ToString());
        }

        public NodeValuesEnum GetValueAt(int x, int y)
        {
          return this.board[x,y].value;
        }

        public int[,] GetSimpleBoard()
        {
          //return a copy so the original remains immutable
          return (int[,]) this.simpleBoard.Clone();
        }

        private void BuildNodeBoard() {
            int boardSize = simpleBoard.GetLength(0);
            Node[,] nodeBoardState = new Node[boardSize, boardSize];

            for (int row = 0; row < boardSize; row++) {
              for (int idx = 0; idx < boardSize; idx++) {
                Node node = new Node(row, idx, GetNodeValuesEnumFromInt(simpleBoard[row, idx]));
                nodeBoardState[row, idx] = node;

                // connections on the board follow the NEWS directions
                // so only pick those from the board to connect
                Node? connNorth = (row-1 >= 0) ? nodeBoardState[row-1, idx] : null;
                Node? connEast = (idx+1 < boardSize) ? nodeBoardState[row, idx+1] : null;
                Node? connWest = (idx-1 >= 0) ? nodeBoardState[row, idx-1] : null;
                Node? connSouth = (row+1 < boardSize) ? nodeBoardState[row+1, idx] : null;
            
                // connect NEWS nodes
                if (connNorth != null && node.North == null) {
                  node.SetNorth(connNorth);
                  linkNodeChains(node, connNorth);
                }
                if (connEast != null && node.East == null) {
                  node.SetEast(connEast);
                  linkNodeChains(node, connEast);
                }
                if (connWest != null && node.West == null) {
                  node.SetWest(connWest);
                  linkNodeChains(node, connWest);
                }
                if (connSouth != null && node.South == null) {
                  node.SetSouth(connSouth);
                  linkNodeChains(node, connSouth);
                }

                // by this point, the new Node should have updated its connections and neighbor connections
                // if not added to a chain, create a new one for it
                if (node.ChainId == -1) {
                    ChainOfNodes chain = new ChainOfNodes(node, lastChainId++);
                    this.chains.Add(chain);
                }
              }
            }

            this.board = nodeBoardState;
        }

        private void linkNodeChains(Node node, Node connNode) {
          if (connNode.value == node.value) {
            if (node.ChainId == -1 && connNode.ChainId != -1) {
              ChainOfNodes chain = this.chains.Find(ch => ch.Id == connNode.ChainId);
              node.ChainId = chain.Id;
              chain.AddNode(node);
            } else if (node.ChainId != connNode.ChainId) {
              //node already has a chain
              //different than connNode
              //merge chains into node.chain and remove the connNode.chain
              int primaryChainId = node.ChainId;
              int secondaryChainId = connNode.ChainId;
              ChainOfNodes primaryChain = this.chains.Find(ch => ch.Id == primaryChainId);
              ChainOfNodes secondaryChain = this.chains.Find(ch => ch.Id == secondaryChainId);
              // set verification vars
              int secondaryChainLength = secondaryChain.NodeList.Count;
              int primaryChainLength = primaryChain.NodeList.Count;
              //
              foreach(Node nd in secondaryChain.NodeList) {
                nd.ChainId = primaryChainId;
                primaryChain.AddNode(nd);
              }
              // new chain end length should be a sum of the verification vars
              if ((secondaryChainLength + primaryChainLength) != primaryChain.NodeList.Count) {
                throw new Exception("Error in length when merging chains");
              }
              // delete secondaryChain from list
              var chainIdxToRemove = this.chains.FindIndex(c => c.Id == secondaryChainId);
              this.chains.RemoveAt(chainIdxToRemove);
            }
            // else
            // both nodes already belong to same chain
          }
        }

    }

}