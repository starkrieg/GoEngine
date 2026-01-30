using GoServer.modules.board.@enum;

namespace GoServer.modules.board
{
    public class Node(int x, int y, NodeValuesEnum value)
    {

        public int X { get; private set; } = x;
        public int Y { get; private set; } = y;
        //default value is empty node
        public NodeValuesEnum value { get; private set; } = value;
        //all neighbor connections
        public Node? North { get; private set; } = null;
        public Node? East { get; private set; } = null;
        public Node? West { get; private set; } = null;
        public Node? South { get; private set; } = null;
        // chain id
        public int ChainId { get; set; } = -1;
        // calculated from checking neighbor connections
        public int Liberties { get; private set; } = 0;
        public int PlayerNodes { get; private set; } = 0;
        public int EnemyNodes { get; private set; } = 0;
        public int BlockedNodes { get; private set; } = 0;
        public int Score { get; private set; } = 0;
        // 0 = not an eye, 1 = player eye, 2 = enemy eye
        public int IS_AN_EYE { get; private set; } = 0;
        public int MISSING_CON_FOR_EYE_ENEMY { get; private set; } = 4;
        public int MISSING_CON_FOR_EYE_PLAYER { get; private set; } = 4;
        //
        public string log { get; private set; } = "";

        public override int GetHashCode()
        {
            int hashX = 17; // prime
            int hashY = 23; // prime
            // X and Y require different modifiers because (X,Y) != (Y,X)
            // ex (1,2) != (2,1) since its a cartesian plane
            return HashCode.Combine(X * hashX, Y * hashY);
        }

        public void SetNorth(Node scndNode) {
          this.North = scndNode;
          scndNode.South = this;
        }

        public void SetEast(Node scndNode) {
          this.East = scndNode;
          scndNode.West = this;
        }

        public void SetWest(Node scndNode) {
          this.West = scndNode;
          scndNode.East = this;
        }

        public void SetSouth(Node scndNode) {
          this.South = scndNode;
          scndNode.North = this;
        }

        public void UpdateStats() {
          Node[] nodeConnections = [this.North, this.East, this.West, this.South];
          foreach (Node n in nodeConnections) {
            if (n == null) {
              this.BlockedNodes += 1;
            }
            if (n != null) {
              switch (n.value) {
                case NodeValuesEnum.OPEN_PIECE:
                  this.Liberties += 1;
                  break;
                case NodeValuesEnum.PLAYER_BLACK_PIECE:
                  this.PlayerNodes += 1;
                  break;
                case NodeValuesEnum.PLAYER_WHITE_PIECE:
                  this.EnemyNodes += 1;
                  break;
                case NodeValuesEnum.BLOCKED_PIECE:
                  //dead nodes
                  this.BlockedNodes += 1;
                  break;
                default:
                  throw new Exception("UpdateStats unknown value: [" + n.value + "] close to [" + this.X + "," + this.Y + "]");
              }
            }
          }
        }
    }
}