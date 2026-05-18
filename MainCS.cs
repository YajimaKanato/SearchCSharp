using System;

class MainCS
{
    public static void Main(string[] args)
    {
        // LinearSearchProgram searchProgram = new LinearSearchProgram();
        // int[] array = { 1, 4, 6, 2, 7, 9, 5, 3, 8, 0 };
        // Console.WriteLine(searchProgram.LinearSearch(array, 14) ? "Yes" : "No");

        // BinarySearchProgram searchProgram = new BinarySearchProgram();
        // int[] array = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        // Console.WriteLine(searchProgram.BinarySearch(array, 0, array.Length - 1, 10) ? "Yes" : "No");

        // DFSProgram dfsProgram = new DFSProgram();
        // var graph = new Dictionary<int, List<int>>
        // {
        //     { 0, new List<int>{ 1, 2 } },
        //     { 1, new List<int>{ 0, 3, 4 } },
        //     { 2, new List<int>{ 0, 5 } },
        //     { 3, new List<int>{ 1, 6, 7 } },
        //     { 4, new List<int>{ 1, 8 } },
        //     { 5, new List<int>{ 2, 9 } },
        //     { 6, new List<int>{ 3 } },
        //     { 7, new List<int>{ 3 } },
        //     { 8, new List<int>{ 4 } },
        //     { 9, new List<int>{ 5 } },
        // };

        // // Console.WriteLine(dfsProgram.DFS(0, 10, 10, graph) ? "Yes" : "No");
        // var stack = new Stack<int>();
        // var visited = new bool[10];
        // stack.Push(8);
        // visited[8 - 1] = true;
        // Console.WriteLine(dfsProgram.DFS(stack, visited, graph, 1) ? "Yes" : "No");

        // BFSProgram bfsProgram = new BFSProgram();
        // var graph = new Dictionary<int, List<int>>
        // {
        //     { 0, new List<int>{ 1, 2 } },
        //     { 1, new List<int>{ 0, 3, 4 } },
        //     { 2, new List<int>{ 0, 5 } },
        //     { 3, new List<int>{ 1, 6, 7 } },
        //     { 4, new List<int>{ 1, 8 } },
        //     { 5, new List<int>{ 2, 9 } },
        //     { 6, new List<int>{ 3 } },
        //     { 7, new List<int>{ 3 } },
        //     { 8, new List<int>{ 4 } },
        //     { 9, new List<int>{ 5 } },
        // };
        // Console.WriteLine(bfsProgram.BFS(0, 6, 10, graph));
        // グラフの構築

        // DijkstraProgram dijkstraProgram= new DijkstraProgram();
        // var graph = new Dictionary<int, List<(int, int)>>()
        // {
        //     { 0, new List<(int, int)> { (1, 10), (2, 1) } },
        //     { 1, new List<(int, int)> { (3, 1) } },
        //     { 2, new List<(int, int)> { (1, 1) } },
        //     { 3, new List<(int, int)> { } },
        // };

        // int start = 0;
        // //ダイクストラ法実行
        // Dictionary<int, (int dist, int preNum)> result = dijkstraProgram.Dijkstra(start, graph);

        // //最小コスト確認
        // foreach (var kv in result)
        // {
        //     Console.WriteLine($"0 -> {kv.Key} : {kv.Value.dist}");
        // }

        // //最短経路復元
        // int goal = 3;
        // if (result[goal].dist == int.MaxValue)
        // {
        //     Console.WriteLine("到達不可能");
        // }
        // else
        // {
        //     var route = new Stack<int>();
        //     route.Push(goal);
        //     int currentNode = route.Peek();
        //     while (result[currentNode].preNum != -1)
        //     {
        //         currentNode = result[currentNode].preNum;
        //         route.Push(currentNode);
        //     }
        //     Console.WriteLine(string.Join("->", route)); 
        // }

        AStarProgram aStarProgram = new AStarProgram();
        var nodes = new Node[10];

        nodes[0] = new Node(0, new Vector3(0, 2, 0));
        nodes[1] = new Node(1, new Vector3(1, 2, 0));
        nodes[2] = new Node(2, new Vector3(2, 2, 0));

        nodes[3] = new Node(3, new Vector3(0, 1, 0));
        nodes[4] = new Node(4, new Vector3(1, 1, 0));
        nodes[5] = new Node(5, new Vector3(2, 1, 0));
        nodes[6] = new Node(6, new Vector3(3, 1, 0));

        nodes[7] = new Node(7, new Vector3(1, 0, 0));
        nodes[8] = new Node(8, new Vector3(2, 0, 0));
        nodes[9] = new Node(9, new Vector3(3, 0, 0));

        void Connect(Node a, Node b)
        {
            a.Neighbors.Add(b);
            b.Neighbors.Add(a);
        }

        // 上段
        Connect(nodes[0], nodes[1]);
        Connect(nodes[1], nodes[2]);

        // 中段
        Connect(nodes[0], nodes[3]);
        Connect(nodes[1], nodes[4]);
        Connect(nodes[2], nodes[5]);
        // Connect(nodes[5], nodes[6]);

        Connect(nodes[3], nodes[4]);
        Connect(nodes[4], nodes[5]);

        // 下段
        Connect(nodes[4], nodes[7]);
        Connect(nodes[7], nodes[8]);
        Connect(nodes[8], nodes[9]);
        Connect(nodes[6], nodes[9]);

        var path = aStarProgram.AStar(nodes[0], nodes[9]);
        if (path == null)
        {
            Console.WriteLine("経路なし");
        }
        else
        {
            Console.WriteLine(string.Join("->", path));
        }
    }
}