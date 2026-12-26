
namespace LAN_Department_Hub.DSA
{
    public class BFSExample
    {
        public static void TestBFS()
        {
            Dictionary<int, List<int>> graph = new()
            {
                { 1, new List<int> { 2, 3 } },
                { 2, new List<int> { 1, 4, 5 } },
                { 3, new List<int> { 1, 6 } },
                { 4, new List<int> { 2 } },
                { 5, new List<int> { 2 } },
                { 6, new List<int> { 3 } }
            };

            List<int> result = BFS.Traverse(graph, 1);

            string output = string.Join(" -> ", result);

            Console.WriteLine("BFS Traversal: " + output);
        }
    }
}
