
namespace LAN_Department_Hub.DSA
{
    public class DFS
    {
        public static List<int> Traverse(
            Dictionary<int, List<int>> graph,
            int startNode)
        {
            List<int> visited = new();

            if (graph == null || !graph.ContainsKey(startNode))
                return visited;

            StackDSA<int> stack = new();
            HashSet<int> visitedSet = new();

            stack.Push(startNode);

            while (!stack.IsEmpty())
            {
                int currentNode = stack.Pop();

                if (!visitedSet.Add(currentNode))
                    continue;

                visited.Add(currentNode);

                if (!graph.ContainsKey(currentNode))
                    continue;

                // Push neighbors in descending order
                // so the smallest ID is popped first.
                foreach (int neighbor in graph[currentNode]
                    .OrderByDescending(id => id))
                {
                    if (!visitedSet.Contains(neighbor))
                    {
                        stack.Push(neighbor);
                    }
                }
            }

            return visited;
        }
    }
}
