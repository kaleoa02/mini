using SFML.Graphics;
using SFML.System;

namespace BSTVisualizer.Tree
{
    public class BST
    {
        public Node? Root;                 // Root node of the BST
        private Node? lastInsertedNode;    // Keeps track of the last inserted node (for glow effect)
        private float glowTime = 0.0f;     // Timer for glow animation on inserted node

        public BST() => Root = null;       // Constructor initializes empty tree

        // Insert a new value into the BST
        public void Insert(int value)
        {
            Root = InsertRecursive(Root, value, out Node inserted); // Insert recursively
            lastInsertedNode = inserted;                            // Remember last inserted
            glowTime = 0.5f;                                        // Set glow time
        }

        // Recursive insert helper
        private Node InsertRecursive(Node? current, int value, out Node inserted)
        {
            if (current == null) // If tree/subtree is empty → create new node
            {
                inserted = new Node(value);
                return inserted;
            }

            if (value < current.Value) // Go left
                current.Left = InsertRecursive(current.Left, value, out inserted);
            else if (value > current.Value) // Go right
                current.Right = InsertRecursive(current.Right, value, out inserted);
            else
            {
                // Duplicate value → do nothing
                inserted = current;
                return current;
            }

            return current;
        }

        // Find minimum value in the BST
        public int? FindMin() => Root == null ? null : FindMinNode(Root).Value;
        private Node FindMinNode(Node node) => node.Left == null ? node : FindMinNode(node.Left);

        // Find maximum value in the BST
        public int? FindMax() => Root == null ? null : FindMaxNode(Root).Value;
        private Node FindMaxNode(Node node) => node.Right == null ? node : FindMaxNode(node.Right);

        // PreOrder Traversal (Root → Left → Right)
        public void PreOrderTraversal(Node? node, System.Action<int> visit)
        {
            if (node == null) return;
            visit(node.Value);
            PreOrderTraversal(node.Left, visit);
            PreOrderTraversal(node.Right, visit);
        }

        // InOrder Traversal (Left → Root → Right)
        public void InOrderTraversal(Node? node, System.Action<int> visit)
        {
            if (node == null) return;
            InOrderTraversal(node.Left, visit);
            visit(node.Value);
            InOrderTraversal(node.Right, visit);
        }

        // PostOrder Traversal (Left → Right → Root)
        public void PostOrderTraversal(Node? node, System.Action<int> visit)
        {
            if (node == null) return;
            PostOrderTraversal(node.Left, visit);
            PostOrderTraversal(node.Right, visit);
            visit(node.Value);
        }

        // Count total nodes in BST
        internal int CountNodes() => CountNodesRecursive(Root);
        private int CountNodesRecursive(Node? node) =>
            node == null ? 0 : 1 + CountNodesRecursive(node.Left) + CountNodesRecursive(node.Right);

        // Draw the entire BST
        public void Draw(RenderWindow window, Font font)
        {
            if (Root == null) return;

            float startX = window.Size.X / 2f;  // Start from horizontal center
            float startY = 50f;                 // Start near top

            int? minValue = FindMin();          // Highlight min node (green)
            int? maxValue = FindMax();          // Highlight max node (red)

            float treeWidth = CalculateTreeWidth(Root); // Estimate width for positioning
            DrawNode(window, Root, startX, startY, treeWidth * 20f, font, minValue, maxValue);

            // Update glow timer
            glowTime = Math.Max(0, glowTime - 0.016f);
            if (glowTime == 0) lastInsertedNode = null;
        }

        // Calculate "width" of tree (used for spacing nodes)
        private float CalculateTreeWidth(Node node)
        {
            float leftWidth = node.Left != null ? CalculateTreeWidth(node.Left) : 0;
            float rightWidth = node.Right != null ? CalculateTreeWidth(node.Right) : 0;
            return 1 + leftWidth + rightWidth;
        }

        // Draw an individual node (and its edges + children)
        private void DrawNode(RenderWindow window, Node node, float x, float y, float offsetX,
                              Font font, int? minValue, int? maxValue)
        {
            node.Position = new Vector2f(x, y); // Target position

            // Smooth transition animation for node position
            float speed = 0.1f;
            node.CurrentPosition.X += (node.Position.X - node.CurrentPosition.X) * speed;
            node.CurrentPosition.Y += (node.Position.Y - node.CurrentPosition.Y) * speed;

            // Draw left subtree + edge
            if (node.Left != null)
            {
                DrawEdge(window, node.CurrentPosition, node.Left.CurrentPosition,
                         node.Left == lastInsertedNode ? glowTime : 0);
                DrawNode(window, node.Left, x - offsetX * 0.6f, y + 80f, offsetX * 0.6f,
                         font, minValue, maxValue);
            }

            // Draw right subtree + edge
            if (node.Right != null)
            {
                DrawEdge(window, node.CurrentPosition, node.Right.CurrentPosition,
                         node.Right == lastInsertedNode ? glowTime : 0);
                DrawNode(window, node.Right, x + offsetX * 0.6f, y + 80f, offsetX * 0.6f,
                         font, minValue, maxValue);
            }

            // Node color rules:
            // Cyan = normal
            // Green = minimum value
            // Red   = maximum value
            // Yellow glow = recently inserted node
            Color circleColor = Color.Cyan;
            if (minValue.HasValue && node.Value == minValue.Value) circleColor = Color.Green;
            if (maxValue.HasValue && node.Value == maxValue.Value) circleColor = Color.Red;
            if (node == lastInsertedNode && glowTime > 0) circleColor = new Color(255, 255, 0);

            // Draw node circle
            CircleShape circle = new CircleShape(20f)
            {
                FillColor = circleColor,
                Position = new Vector2f(node.CurrentPosition.X - 20f, node.CurrentPosition.Y - 20f)
            };
            window.Draw(circle);

            // Draw node value (text label)
            Text text = new Text(node.Value.ToString(), font, 16)
            {
                FillColor = Color.Black,
                Position = new Vector2f(node.CurrentPosition.X - 10f, node.CurrentPosition.Y - 12f)
            };
            window.Draw(text);
        }

        // Draws an edge (line) between two nodes
        private void DrawEdge(RenderWindow window, Vector2f start, Vector2f end, float glow)
        {
            Color edgeColor = glow > 0 ? Color.Yellow : Color.White; // Glow effect if last inserted
            Vertex[] line = new Vertex[]
            {
                new Vertex(start, edgeColor),
                new Vertex(end, edgeColor)
            };
            window.Draw(line, PrimitiveType.Lines);
        }
    }
}
