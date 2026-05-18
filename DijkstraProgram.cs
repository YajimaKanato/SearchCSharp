using System;

class DijkstraProgram
{
    /// <summary>
    /// ダイクストラ法
    /// </summary>
    /// <param name="start">スタートノード</param>
    /// <param name="graph">グラフ情報</param>
    /// <returns>スタートからの距離と前のノード番号</returns>
    public Dictionary<int, (int, int)> Dijkstra(int start, Dictionary<int, List<(int to, int cost)>> graph)
    {
        //スタートからの距離と前のノード番号
        var nodeData = new Dictionary<int, (int dist, int preNum)>();
        //スタートから各ノードの距離を無限大で初期化
        //ノード番号は存在しない-1で初期化
        foreach (var v in graph.Keys)
        {
            nodeData[v] = (int.MaxValue, -1);
        }
        //スタートの距離は0
        //スタートの前の番号は存在しないため-1を登録
        nodeData[start] = (0, -1);

        //優先度つきキューを使ってコストが最小のものを取り出せるようにする
        var queue = new PriorityQueue<(int, int), int>();
        //ノードと現在のコストをペアで登録し、現在のコストを比較要素にする
        queue.Enqueue((start, nodeData[start].dist), nodeData[start].dist);

        while (queue.Count > 0)
        {
            //現在のノードとそのノードのスタートからの登録時の距離を取得
            var (currentNode, d) = queue.Dequeue();
            int currentDist = nodeData[currentNode].dist;
            //すでに最小値が決まっている時
            if (currentDist < d) continue;
            //隣接ノードを調べる
            foreach (var (to, cost) in graph[currentNode])
            {
                //現在の場所から隣接ノードに行くためのコスト
                int newDist = currentDist + cost;
                //計算したコストがより良いものであれば更新
                if (newDist < nodeData[to].dist)
                {
                    nodeData[to] = (newDist, currentNode);
                    queue.Enqueue((to, nodeData[to].dist), nodeData[to].dist);
                }
            }
        }

        return nodeData;
    }
}