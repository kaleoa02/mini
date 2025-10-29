using SFML.System;

namespace BSTVisualizer.Tree
{
    public class Node
    {
        public int Value;               // Value stored in this node
        public Node? Left;              // Left child
        public Node? Right;             // Right child
        public Vector2f Position;       // Target (final) position for drawing
        public Vector2f CurrentPosition; // Current animated position (smooth transition)

        public Node(int value)
        {
            Value = value;                          // Assign node value
            Left = null;                            // No left child initially
            Right = null;                           // No right child initially
            Position = new Vector2f(0, 0);          // Default target position
            CurrentPosition = new Vector2f(0, 0);   // Start at (0,0) for animation
        }
    }
}
