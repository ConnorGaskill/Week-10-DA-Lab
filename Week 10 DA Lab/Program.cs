namespace Week_10_DA_Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var graph = new Dictionary<string, List<string>>
            {
                ["A"] = new List<string> { "B", "C" },
                ["B"] = new List<string> { "D" },
                ["C"] = new List<string>(),
                ["D"] = new List<string>(),
            };

            PrintAdjacencyList(graph);

            Console.WriteLine("\nOutput test\n");
            Console.WriteLine("Expected output:\nA\nB\nD\nC");

            Console.WriteLine("Actual output");
            DFS("A", graph);
        }

        static void DFS(string vertex, Dictionary<string, List<string>> graph, HashSet<string> visited)
        {

            if (visited.Contains(vertex))
                return;

            visited.Add(vertex);

            Console.WriteLine(vertex);

            if (!graph.ContainsKey(vertex))
                throw new ArgumentException($"Vertex '{vertex}' not found in graph.");

            foreach (var neighbor in graph[vertex])
            {
                DFS(neighbor, graph, visited);
            }
        }

        // Wrapper for calling without including the visited HashSet
        static void DFS(string start, Dictionary<string, List<string>> graph)
        {
            if (graph == null)
                throw new ArgumentNullException(nameof(graph));

            DFS(start, graph, new HashSet<string>());
        }

        static void PrintAdjacencyList(Dictionary<string, List<string>> graph)
        {
            Console.WriteLine("Adjacency List:");

            foreach (var node in graph)
            {
                string vertex = node.Key;
                List<string> neighbors = node.Value;

                Console.WriteLine($"{vertex} -> {string.Join(", ", neighbors)}");
            }
        }
    }
}
