using System;
using System.Collections.Generic;

namespace AdventOfCode
{
    public class SubPathfinder : IProblemSolver
    {
        public static Dictionary<string, Node> nodes = new Dictionary<string, Node>();
        private int maxOcc;
        public SubPathfinder(string[] input, int maxOccSmallCaves = 1)
        {
            maxOcc = maxOccSmallCaves;
            SetUpNodes(input);
            int i = 0;
        }

        public void SetUpNodes(string[] input)
        {
            for (int i = 0; i < input.Length; i++) {
                string[] names = input[i].Split('-');
                Node a, b;
                //create or retrieve first
                if (nodes.ContainsKey(names[0])) {
                    a = nodes[names[0]];
                } else {
                    a = new Node(names[0]);
                    nodes.Add(names[0], a);
                }
                
                //create or retieve second
                if (nodes.ContainsKey(names[1])) {
                    b = nodes[names[1]];
                } else {
                    b = new Node(names[1]);
                    nodes.Add(names[1], b);
                }
                
                a.Connect(b);
                b.Connect(a);
            }
        }

        private List<string> paths = new List<string>();
        public string Execute()
        {
            int c = GetPaths(nodes["start"]);
            for (int i = 0; i < paths.Count; i++) {
                Console.WriteLine(paths[i]);
            }
            
            return $"found {c} paths";
        }

        public int GetPaths(Node n, int nPaths = 0, string traversed = "", bool hasDouble = false)
        {
            traversed += $" {n.name},";
            int occ;
            bool doubledChild;
            for (int i = 0; i < n.connected.Count; i++) {
                doubledChild = false;
                if (n.connected[i].name == "start") {
                    continue;
                }
                
                if (!n.connected[i].bigCave) {
                    if ((hasDouble || maxOcc == 1) && traversed.Contains($" {n.connected[i].name},")) {
                        continue;
                    }
                    else {
                        occ = traversed.Length - traversed.Replace($" {n.connected[i].name},", $" {n.connected[i].name.Substring(1)},").Length;
                        if (occ >= maxOcc - 1) {
                            doubledChild = true;
                        }
                    }
                }

                if (n.connected[i].name == "end") {
                    paths.Add(traversed);
                    return nPaths + 1;
                }

                nPaths = GetPaths(n.connected[i], nPaths, traversed, hasDouble || doubledChild);
            }

            return nPaths;
        }

        public class Node
        {
            public string name;
            public bool bigCave;
            public List<Node> connected;

            public Node(string name)
            {
                if (string.IsNullOrWhiteSpace(name)) {
                    Console.WriteLine("Error in node name");
                }
                
                this.name = name;
                connected = new List<Node>();
                bigCave = char.IsUpper(name[0]);
            }

            public void Connect(Node n)
            {
                if (connected.Count > 0 && connected[connected.Count - 1].name == "end") {
                    connected.RemoveAt(connected.Count - 1);
                    connected.Add(n);
                    connected.Add(nodes["end"]);
                }
                else {
                    connected.Add(n);
                }
            }
            
            public bool ConnectedTo(Node n)
            {
                return ConnectedTo(n.name);
            }

            public bool ConnectedTo(string name)
            {
                for (int i = 0; i < connected.Count; i++) {
                    if (connected[i].name == name)
                        return true;
                }

                return false;
            }
            
            public override string ToString()
            {
                return name;
            }
        }
    }
}