using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Toolbox.Datas
{
    public class Graph<T>
    {
        private long _numberOfNode;
        private T _actualNode;
        protected T _startingNode;
        protected List<T> _finalNode;
        public long NumberOfMove = 0;

        public Graph<T> ReductedGraph { get; private set; }
        public HashSet<T> Node { get; private set; }

        public T Actual
        {
            get => _actualNode;
        }

        public T Starting
        {
            get => _startingNode;
        }

        public List<T> Final
        {
            get => _finalNode;
        }

        public Dictionary<string, LinkedList<T>> _edges;
        public List<string> NodeLabel => _edges.Keys.ToList();

        public long Count
        {
            get => _numberOfNode;
        }

        public Graph()
        {
            Node = new HashSet<T>();
            _edges = new Dictionary<string, LinkedList<T>>();
            _finalNode = new List<T>();
            NumberOfMove = 0;
        }

        public void AddEdge(T from, T to, bool verbose = false)
        {
            Node.Add(from);
            Node.Add(to);
            if (!_edges.ContainsKey(from.ToString()))
            {
                _edges[from.ToString()] = new LinkedList<T>();
                _numberOfNode++;
            }

            if (verbose) Console.WriteLine($"node : {from.ToString()}, add child : {to.ToString()}");
            _edges[from.ToString()].AddLast(to);
        }

        public void InitStartingNode(T startingNode)
        {
            _startingNode = startingNode;
        }

        public void AddFinalNode(T finalNode)
        {
            _finalNode.Add(finalNode);
        }

        public void InitGraph(T startingNode, List<T> finalNode)
        {
            _startingNode = startingNode;
            _actualNode = startingNode;
            _finalNode = finalNode;
            NumberOfMove = 0;
        }

        public bool IsFinish()
        {
            return (_actualNode.Equals(_finalNode));
        }

        public bool Move(string instrution)
        {
            for (int i = 0; i < instrution.Length; i++)
            {
                LinkedList<T> values = new LinkedList<T>();
                _edges.TryGetValue(_actualNode.ToString(), out values);
                if (instrution[i] == 'L')
                {
                    if (values != null)
                    {
                        _actualNode = values.First.Value;
                        NumberOfMove++;
                    }
                }
                else if (instrution[i] == 'R')
                {
                    if (values != null)
                    {
                        _actualNode = values.Last.Value;
                        NumberOfMove++;
                    }
                }

                if (_finalNode.Contains(_actualNode))
                {
                    return true;
                }
            }

            return false;
        }

     
        public long BFSFromStart() => BFS(Starting);
        public long BFS(T startingNode)
        {
            var visited = new HashSet<string>();
            var queue = new Queue<T>();
            queue.Enqueue(startingNode);
            int nbPath = 0;
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (Final.Contains(current))
                {
                    nbPath++;
                    continue;
                }
                foreach (var connection in _edges[current.ToString()])
                {
                    queue.Enqueue(connection);
                }
            }

            return nbPath;
        }

        public void DepthSearchFromStart(T start)
        {
            Dictionary<string, bool> visited = new Dictionary<string, bool>();
            List<string> keys = new List<string>(_edges.Keys);
            for (int i = 0; i < keys.Count; i++)
            {
                visited.Add(keys[i], false);
            }

            DepthSearch(start, visited);
        }

        private void DepthSearch(T current, Dictionary<string, bool> visited)
        {
            visited[current.ToString()] = true;
            Console.WriteLine(" " + current.ToString());
            LinkedList<T> values = new LinkedList<T>();
            _edges.TryGetValue(current.ToString(), out values);
            foreach (T value in values)
            {
                if (visited[value.ToString()] == false)
                {
                    DepthSearch(value, visited);
                }
            }
        }

        public LinkedList<T> GetEdges(T node)
        {
            return _edges[node.ToString()];
        }

        public bool FindAllPath(ref List<HashSet<string>> paths)
        {
            Dictionary<T, HashSet<string>> memo = new Dictionary<T, HashSet<string>>();
            return FindAllPath(Starting, null, ref paths, ref memo);
        }
        public bool FindAllPath(T current, HashSet<string> currentPath, ref List<HashSet<string>> paths, ref Dictionary<T, HashSet<string>> memo)
        {
            
            if (paths == null)
            {
                paths = new List<HashSet<string>>();
            }
            if (currentPath == null)
            {
                currentPath = new HashSet<string>
                {
                    current.ToString()
                };
            }


            if (Final.Contains(current))
            {
                paths.Add(currentPath);
                return true;
            }
            if (!_edges.ContainsKey(current.ToString())) return false;
            foreach (var neighbour in _edges[current.ToString()])
            {
                HashSet<string> newCurrentPath = new HashSet<string>(currentPath);
                //if (!memo.ContainsKey(neighbour))
                //{
                    if (newCurrentPath.Add(neighbour.ToString()))
                    {
                        //memo.Add(neighbour, newCurrentPath);
                        FindAllPath(neighbour, newCurrentPath, ref paths, ref memo);
                    }
                //}
            }
            return false;
        }
        public int FindLongestPath(T current, HashSet<string> visited, bool verbose = false)
        {
            int result = 0;
            if (Final.Contains(current))
            {
                return visited.Count;
            }

            foreach (var neighbour in _edges[current.ToString()])
            {
                if (visited.Add(neighbour.ToString()))
                {
                    int longestPath = FindLongestPath(neighbour, visited, verbose);
                    if (verbose && longestPath > 0) Console.WriteLine($"Path found, lenght : {longestPath}");
                    result = Math.Max(longestPath, result);
                    visited.Remove(neighbour.ToString());
                }
            }

            return result;
        }

       

        public List<int> FindLongestPathNonRec(HashSet<string> visited, bool verbose = false)
        {
            List<int> result = new List<int>();
            Stack<T> stack = new Stack<T>();
            stack.Push(_startingNode);
            
            while (stack.Count > 0)
            {
                T pos = stack.Pop();
                if (Final.Contains(pos))
                {
                    result.Add(visited.Count);
                    visited.Remove(pos.ToString());
                    continue;
                }

                foreach (var neighbour in _edges[pos.ToString()])
                {
                    if (visited.Add(neighbour.ToString()))
                    {
                        stack.Push(neighbour);
                        visited.Remove(neighbour.ToString());
                    }
                }
            }

            return result;
        }

        public HashSet<T> GetReachableFroNode(T specifiedNode)
        {
            HashSet<T> reachableFromStart = new HashSet<T>();
            Queue<T> queue = new Queue<T>();
            queue.Enqueue(specifiedNode);

            while (queue.Count > 0)
            {
                T node = queue.Dequeue();
                if (reachableFromStart.Add(node))
                {
                    foreach (var neighbour in _edges[node.ToString()])
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }
            return reachableFromStart;
        }

        public void ReductGraph(T startingNode, List<T> targets)
        {
            // Node reachable from start
            HashSet<T> reachableFromStart = new HashSet<T>();
            Queue<T> queue = new Queue<T>();
            queue.Enqueue(startingNode);

            while (queue.Count > 0)
            {
                T node = queue.Dequeue();
                if (reachableFromStart.Add(node))
                {
                    if (!_edges.ContainsKey(node.ToString())) continue;
                    foreach (var neighbour in _edges[node.ToString()])
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }
            queue.Clear();

            //we greate inverted graph
            Graph<T> invertedGraph = new Graph<T>();
            foreach(T node in Node)
            {
                if (!_edges.ContainsKey(node.ToString())) continue;
                foreach (var neighbour in _edges[node.ToString()])
                {
                    invertedGraph.AddEdge(neighbour, node);
                }
            }

            // Can we reach target
            HashSet<T> canReachTargets = new HashSet<T>();
            
            queue = new Queue<T>();
            targets.ForEach(x=> queue.Enqueue(x));

            while (queue.Count > 0)
            {
                T node = queue.Dequeue();
                if (canReachTargets.Add(node))
                {
                    if (!invertedGraph._edges.ContainsKey(node.ToString())) continue;
                    foreach (var neighbour in invertedGraph._edges[node.ToString()])
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }

            HashSet<T> usefulNod = reachableFromStart.Union(canReachTargets).ToHashSet();

            //Create new graph
            ReductedGraph = new Graph<T>();
            foreach(T node in Node)
            {
                if (usefulNod.Contains(node))
                {
                    if (!_edges.ContainsKey(node.ToString())) continue;
                    foreach (var neighbour in _edges[node.ToString()])
                    {
                        if (usefulNod.Contains(neighbour))
                        {
                            ReductedGraph.AddEdge(node, neighbour);
                        }
                    }
                }
            }
        }

        public List<HashSet<T>> FindAllPathIterative()
        {
            ReductGraph(Starting, Final);

            List<HashSet<T>> AllPaths = new List<HashSet<T>>();
            Stack<(T, HashSet<T>)> stack = new Stack<(T, HashSet<T>)>();
            stack.Push((Starting, new HashSet<T> { Starting }));

            while (stack.Count > 0)
            {
                (T node , HashSet<T> path) = stack.Pop();
                if (Final.Contains(node))
                {
                    AllPaths.Add(path);
                    continue;
                }
                if (!ReductedGraph._edges.ContainsKey(node.ToString())) continue;
                foreach (var neighbour in ReductedGraph._edges[node.ToString()])
                {
                    if (!path.Contains(neighbour))
                    {
                        HashSet<T> newPath = new HashSet<T>(path);
                        newPath.Add(neighbour);
                        stack.Push((neighbour, newPath));
                    }
                }
                
            }

            return AllPaths;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===Graph===");
            sb.AppendLine($"Starting Node : {Starting}");
            StringBuilder sbfinal = new StringBuilder();
            sbfinal.Append($"Final node : {Final[0].ToString()}");
            for (int i = 1; i < Final.Count; i++)
            {
                sbfinal.Append($", {Final[i].ToString()}");
            }

            sbfinal.Append(".");
            sb.AppendLine(sbfinal.ToString());
            sb.AppendLine();
            foreach (KeyValuePair<string, LinkedList<T>> node in _edges)
            {
                sb.Append($"{node.Key} = (");
                sb.Append(string.Join(",", node.Value));
                sb.Append(")\n");
            }

            sb.AppendLine("===========");
            return sb.ToString();
        }
    }
}