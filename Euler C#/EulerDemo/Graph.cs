using System;
using System.Collections.Generic;
using System.Linq;

namespace EulerDemo
{
    internal class Graph
    {
        private readonly HashSet<string> vertices = new HashSet<string>();
        private readonly List<(string u, string v)> edges = new List<(string u, string v)>();

        private readonly bool isDirected;

        public IReadOnlyCollection<string> Vertices => vertices;
        public IReadOnlyList<(string u, string v)> Edges => edges;


        public Graph(bool directed = false)
        {
            this.isDirected = directed;
        }

        public bool AddVertex(string name)
        {
            name = name.Trim();
            if (string.IsNullOrEmpty(name)) return false;
            return vertices.Add(name);
        }

        public bool RemoveVertex(string name)
        {
            if (!vertices.Remove(name))
                return false;

            edges.RemoveAll(e => e.u == name || e.v == name);
            return true;
        }

        public bool AddEdge(string u, string v)
        {
            u = u.Trim(); v = v.Trim();

            if (!vertices.Contains(u) || !vertices.Contains(v))
                return false;

            edges.Add((u, v));
            return true;
        }

        public bool RemoveEdge(string u, string v)
        {
            int index;
            if (isDirected)
            {
                index = edges.FindIndex(e => e.u == u && e.v == v);
            }
            else
            {
                index = edges.FindIndex(e => (e.u == u && e.v == v) || (e.u == v && e.v == u));
            }

            if (index != -1)
            {
                edges.RemoveAt(index);
                return true;
            }
            return false;
        }


        //Tim Duong Di, Chu Trinh Euler do thi Vo huong, tt Hierholzer
        public string FindEulerUndirected_Hierholzer()
        {
            if (edges.Count == 0)
                return "⚠️ Đồ thị rỗng — không có cạnh.";

            var g = new Dictionary<string, List<string>>();
            foreach (var v in vertices)
                g[v] = new List<string>();
            foreach (var (u, v) in edges)
            {
                g[u].Add(v);
                g[v].Add(u);
            }

            var odd = g.Where(x => x.Value.Count % 2 == 1).Select(x => x.Key).ToList();

            string start;
            string type;
            if (odd.Count == 0)
            {
                start = g.Keys.First();
                type = "chu trình Euler";
            }
            else if (odd.Count == 2)
            {
                start = odd[0];
                type = "đường Euler";
            }
            else
            {
                return "❌ Không tồn tại đường hoặc chu trình Euler (số đỉnh bậc lẻ > 2).";
            }

            var path = new List<string>();
            var stack = new Stack<string>();
            var local = g.ToDictionary(k => k.Key, v => new List<string>(v.Value));
            stack.Push(start);

            while (stack.Count > 0)
            {
                string v = stack.Peek();
                if (local[v].Count > 0)
                {
                    string u = local[v][0];
                    local[v].Remove(u);
                    local[u].Remove(v);
                    stack.Push(u);
                }
                else
                {
                    path.Add(v);
                    stack.Pop();
                }
            }

            path.Reverse();

            string result = $"✅ Tồn tại {type.ToUpper()}:\r\n" + string.Join(" → ", path);
            if (type == "chu trình Euler" && path.First() == path.Last())
                result += $"\r\n🔁 Chu trình khép kín tại đỉnh {path.First()}.";

            return result;
        }


        //BFS đếm số đỉnh có thể tới từ đỉnh start
        private int CountReachableVertices(string start, List<(string, string)> currentEdges)
        {
            var adj = new Dictionary<string, List<string>>();
            foreach (var v in vertices) adj[v] = new List<string>();
            foreach (var (u, v) in currentEdges)
            {
                //tạo đồ thị vô hướng check liên thông yếu
                adj[u].Add(v);
                adj[v].Add(u);
            }

            if (!adj.ContainsKey(start)) return 0;

            var visited = new HashSet<string>();
            var stack = new Stack<string>();

            stack.Push(start);
            visited.Add(start);

            while (stack.Count > 0)
            {
                var v = stack.Pop();
                foreach (var neighbor in adj[v])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        stack.Push(neighbor);
                    }
                }
            }
            return visited.Count;
        }


        //check cạnh cầu
        private bool IsBridge(string u, string v, List<(string, string)> currentEdges)
        {

            //đếm tổng số đỉnh có thể tới
            int countBefore = CountReachableVertices(u, currentEdges);

            //xoá cạnh và đếm lại
            var edgesAfterRemove = new List<(string, string)>(currentEdges);
            edgesAfterRemove.Remove((u, v));
            int countAfter = CountReachableVertices(u, edgesAfterRemove);

            return countBefore > countAfter;
        }


        //tt Fleury - đồ thị CÓ HƯỚNG
        private string FindEulerDirected_Fleury()
        {
            if (edges.Count == 0)
                return "⚠️ Đồ thị rỗng — không có cạnh.";

            //check LIÊN THÔNG YẾU: cho đồ thị CÓ HƯỚNG thành VÔ HƯỚNG và nó liên thông -> LIÊN THÔNG YẾU
            var activeVertices = new HashSet<string>();
            foreach (var (edgeU, edgeV) in edges) { activeVertices.Add(edgeU); activeVertices.Add(edgeV); }

            if (CountReachableVertices(activeVertices.First(), this.edges) != activeVertices.Count)
            {
                return "❌ Đồ thị không liên thông (yếu), không có đường đi/chu trình Euler.";
            }

            //check bậc vào, bậc ra
            var inDegrees = vertices.ToDictionary(v => v, v => 0);
            var outDegrees = vertices.ToDictionary(v => v, v => 0);
            foreach (var (edgeU, edgeV) in edges)
            {
                outDegrees[edgeU]++;
                inDegrees[edgeV]++;
            }

            string startNode = null;
            string type = "";
            int startNodesCount = 0;
            int endNodesCount = 0;

            foreach (var v in activeVertices)
            {
                if (outDegrees[v] - inDegrees[v] == 1)
                {
                    startNodesCount++;
                    startNode = v;
                }
                else if (inDegrees[v] - outDegrees[v] == 1)
                {
                    endNodesCount++;
                }
                else if (inDegrees[v] != outDegrees[v])
                {
                    return "❌ Không tồn tại đường đi/chu trình Euler.";
                }
            }

            if (startNodesCount == 1 && endNodesCount == 1)
            {
                type = "đường đi Euler";
            }
            else if (startNodesCount == 0 && endNodesCount == 0)
            {
                type = "chu trình Euler";
                startNode = activeVertices.First();
            }
            else
            {
                return $"❌ Không tồn tại đường/chu trình Euler (có {startNodesCount} điểm bắt đầu và {endNodesCount} điểm kết thúc).";
            }

            //tt Fleury
            var path = new List<string> { startNode };
            var remainingEdges = new List<(string, string)>(this.edges);
            string u = startNode;

            while (remainingEdges.Count > 0)
            {
                string nextVertex = null;
                (string, string) chosenEdge = default;

                var outgoingEdges = remainingEdges.Where(e => e.Item1 == u).ToList();
                if (outgoingEdges.Count == 0)
                {
                    break;
                }

                if (outgoingEdges.Count == 1)
                {
                    chosenEdge = outgoingEdges[0];
                    nextVertex = chosenEdge.Item2;
                }
                else
                {
                    foreach (var edge in outgoingEdges)
                    {
                        if (!IsBridge(edge.Item1, edge.Item2, remainingEdges))
                        {
                            chosenEdge = edge;
                            nextVertex = edge.Item2;
                            break;
                        }
                    }

                    if (nextVertex == null)
                    {
                        chosenEdge = outgoingEdges[0];
                        nextVertex = chosenEdge.Item2;
                    }
                }

                path.Add(nextVertex);
                remainingEdges.Remove(chosenEdge);
                u = nextVertex;
            }

            if (remainingEdges.Count > 0)
            {
                return "❌ Đồ thị có thể không liên thông mạnh.";
            }

            return $"✅ Tồn tại {type.ToUpper()} \r\n" + string.Join(" → ", path);
        }

        public string FindEuler()
        {
            if (isDirected)
            {
                return FindEulerDirected_Fleury();
            }
            else
            {
                return FindEulerUndirected_Hierholzer();
            }
        }
    }
}