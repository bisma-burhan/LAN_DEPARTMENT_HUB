
namespace LAN_Department_Hub.DSA
{
    public class BFS
    {
        public static List<int> Traverse(
            Dictionary<int, List<int>> graph,
            int startNode)
        {
            List<int> visited = new();

            if (graph == null || !graph.ContainsKey(startNode))
                return visited;

            QueueDSA<int> queue = new();
            HashSet<int> visitedSet = new();

            queue.Enqueue(startNode);
            visitedSet.Add(startNode);

            while (!queue.IsEmpty())
            {
                int currentNode = queue.Dequeue();
                visited.Add(currentNode);

                foreach (int neighbor in graph[currentNode])
                {
                    if (!visitedSet.Contains(neighbor))
                    {
                        visitedSet.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return visited;
        }

        // BFS LEVEL BY LEVEL
        public static List<List<int>> TraverseByLevels(
            Dictionary<int, List<int>> graph,
            int startNode)
        {
            List<List<int>> levels = new();

            if (graph == null || !graph.ContainsKey(startNode))
                return levels;

            QueueDSA<int> queue = new();
            HashSet<int> visited = new();

            queue.Enqueue(startNode);
            visited.Add(startNode);

            while (!queue.IsEmpty())
            {
                int levelCount = queue.Count;

                List<int> currentLevel = new();

                for (int i = 0; i < levelCount; i++)
                {
                    int currentNode = queue.Dequeue();
                    currentLevel.Add(currentNode);

                    foreach (int neighbor in graph[currentNode])
                    {
                        if (visited.Add(neighbor))
                        {
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                levels.Add(currentLevel);
            }

            return levels;
        }
    }
}
