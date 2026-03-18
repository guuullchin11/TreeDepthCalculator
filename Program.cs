using System;
using System.Collections.Generic;

namespace TreeDepthCalculator
{
    /// <summary>
    /// Represents a node in the hierarchical tree.
    /// Each node has a value and a list of child nodes.
    /// </summary>
    public class Node
    {
        public int Value { get; set; }
        public List<Node> Children { get; set; }

        /// <summary>
        /// Constructor to create a new node with a given value.
        /// </summary>
        /// <param name="value">The integer value of the node.</param>
        public Node(int value)
        {
            Value = value;
            Children = new List<Node>();
        }
    }

    /// <summary>
    /// Manages the tree structure and provides operations like adding nodes,
    /// displaying the tree, and calculating maximum depth (recursive + iterative).
    /// </summary>
    public class Tree
    {
        private Node? root;

        /// <summary>
        /// Creates a new tree with the specified root value.
        /// </summary>
        /// <param name="rootValue">Value for the root node.</param>
        public Tree(int rootValue)
        {
            root = new Node(rootValue);
        }

        /// <summary>
        /// Adds a new child node under the specified parent.
        /// Searches for the parent using recursion (depth-first search).
        /// Handles the case where parent is not found gracefully.
        /// </summary>
        /// <param name="parentValue">Value of the parent node.</param>
        /// <param name="childValue">Value for the new child node.</param>
        public void AddNode(int parentValue, int childValue)
        {
            if (root == null)
            {
                Console.WriteLine("Tree has no root yet. Please create the tree first.");
                return;
            }

            Node? parent = FindNode(root, parentValue);
            if (parent != null)
            {
                parent.Children.Add(new Node(childValue));
                Console.WriteLine($"Node {childValue} successfully added as child of {parentValue}.");
            }
            else
            {
                Console.WriteLine($"Parent node with value {parentValue} not found. Node not added.");
            }
        }

        /// <summary>
        /// Helper method to recursively find a node by its value.
        /// Time complexity: O(N) in worst case (visits each node).
        /// </summary>
        /// <param name="current">Current node being searched.</param>
        /// <param name="value">Value to find.</param>
        /// <returns>The node if found, otherwise null.</returns>
        private Node? FindNode(Node? current, int value)
        {
            if (current == null) return null;
            if (current.Value == value) return current;

            foreach (var child in current.Children)
            {
                Node? found = FindNode(child, value);
                if (found != null) return found;
            }
            return null;
        }

        /// <summary>
        /// Displays the entire tree structure in a readable indented format.
        /// Uses recursion to traverse the tree.
        /// </summary>
        public void DisplayTree()
        {
            if (root == null)
            {
                Console.WriteLine("The tree is empty.");
                return;
            }

            Console.WriteLine("Tree Structure:");
            PrintTree(root, "");
        }

        /// <summary>
        /// Recursive helper to print the tree with indentation.
        /// </summary>
        /// <param name="node">Current node to print.</param>
        /// <param name="indent">Current indentation string.</param>
        private void PrintTree(Node node, string indent)
        {
            Console.WriteLine($"{indent}{node.Value}");
            foreach (var child in node.Children)
            {
                PrintTree(child, indent + "  |-- ");
            }
        }

        /// <summary>
        /// Calculates the maximum depth (height) of the tree using RECURSION.
        /// Depth of a single-node tree = 1.
        /// Time Complexity: O(N) - visits every node exactly once.
        /// Space Complexity: O(H) where H is the height of the tree (call stack).
        /// </summary>
        /// <returns>Maximum depth of the tree.</returns>
        public int CalculateMaxDepthRecursive()
        {
            return MaxDepthRecursive(root);
        }

        private int MaxDepthRecursive(Node? node)
        {
            if (node == null) return 0;

            int maxChildDepth = 0;
            foreach (var child in node.Children)
            {
                maxChildDepth = Math.Max(maxChildDepth, MaxDepthRecursive(child));
            }
            return 1 + maxChildDepth;
        }

        /// <summary>
        /// Calculates the maximum depth using ITERATION (BFS with Queue and level tracking).
        /// Alternative to recursion - avoids stack overflow on very deep trees.
        /// Time Complexity: O(N) - visits every node exactly once.
        /// Space Complexity: O(W) where W is the maximum width (level size).
        /// </summary>
        /// <returns>Maximum depth of the tree.</returns>
        public int CalculateMaxDepthIterative()
        {
            if (root == null) return 0;

            int depth = 0;
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;
                depth++;

                for (int i = 0; i < levelSize; i++)
                {
                    Node current = queue.Dequeue();
                    foreach (var child in current.Children)
                    {
                        queue.Enqueue(child);
                    }
                }
            }
            return depth;
        }
    }

    /// <summary>
    /// Main program class with the interactive menu system.
    /// Handles all user input gracefully with validation.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Hierarchical Tree Depth Calculator ===");
            Console.WriteLine("This app builds a tree dynamically and calculates its max depth.\n");

            // Get root value with validation
            int rootValue = ReadInteger("Enter the root node value: ");
            Tree tree = new Tree(rootValue);

            bool running = true;
            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        AddNodeInteractive(tree);
                        break;
                    case "2":
                        tree.DisplayTree();
                        break;
                    case "3":
                        CalculateAndDisplayDepth(tree);
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("Thank you for using the Tree Depth Calculator. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please enter a number between 1 and 4.");
                        break;
                }

                Console.WriteLine(); // Empty line for readability
            }
        }

        /// <summary>
        /// Displays the main menu.
        /// </summary>
        private static void ShowMenu()
        {
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1. Add node");
            Console.WriteLine("2. Display tree");
            Console.WriteLine("3. Calculate max depth (Recursive + Iterative)");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");
        }

        /// <summary>
        /// Handles interactive node addition with validated input.
        /// </summary>
        private static void AddNodeInteractive(Tree tree)
        {
            int parentValue = ReadInteger("Enter parent node value: ");
            int childValue = ReadInteger("Enter new child node value: ");
            tree.AddNode(parentValue, childValue);
        }

        /// <summary>
        /// Calculates depth using both methods and shows results + time complexity note.
        /// </summary>
        private static void CalculateAndDisplayDepth(Tree tree)
        {
            Console.WriteLine("\nCalculating maximum depth...");

            int recursiveDepth = tree.CalculateMaxDepthRecursive();
            int iterativeDepth = tree.CalculateMaxDepthIterative();

            Console.WriteLine($"Maximum Depth (Recursive): {recursiveDepth}");
            Console.WriteLine($"Maximum Depth (Iterative): {iterativeDepth}");
            Console.WriteLine("\nTime Complexity Explanation:");
            Console.WriteLine("- Both algorithms: O(N) time (N = number of nodes)");
            Console.WriteLine("- Recursive: O(H) space (H = height of tree)");
            Console.WriteLine("- Iterative (BFS): O(W) space (W = max width of tree)");
            Console.WriteLine("Note: Results are identical - recursion is simpler, iteration is safer for very deep trees.");
        }

        /// <summary>
        /// Helper method to read a valid integer from console with graceful error handling.
        /// Loops until valid input is provided.
        /// </summary>
        /// <param name="prompt">Message to show to the user.</param>
        /// <returns>Validated integer input.</returns>
        private static int ReadInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid input! Please enter a valid integer.");
            }
        }
    }
}