using System;

class BFSProgram
{
    /// <summary>
    /// 幅優先探索
    /// </summary>
    /// <param name="start">スタートノード</param>
    /// <param name="goal">ゴールノード</param>
    /// <param name="n">ノード数</param>
    /// <param name="adj">隣接情報</param>
    /// <returns>何手で到達できるか</returns>
    public int BFS(int start, int goal, int n, Dictionary<int, List<int>> adj)
    {
        //スタートとゴールが同じ時
        if (start == goal) return 0;

        //訪問済みフラグ
        //全てを-1で初期化(到達していない)
        var visited = Enumerable.Repeat(-1, n).ToArray();
        //到達したノードを追加するキュー
        var queue = new Queue<int>();
        //スタートをキューに追加し、「訪問済み」にする
        queue.Enqueue(start);
        visited[start] = 0;

        //キューが空でない間繰り返す
        while (queue.Count > 0)
        {
            //キューからノードを取り出し、そこに移動
            var currentNode = queue.Dequeue();

            //隣接ノードを調べる
            foreach (var node in adj[currentNode])
            {
                //未訪問の場合キューに追加し、「訪問済み」にする
                if (visited[node] == -1)
                {
                    visited[node] = visited[currentNode] + 1;
                    //ゴールであればそのノードに到達するまでの手数を返す
                    if (node == goal) return visited[node];
                    queue.Enqueue(node);
                }
            }
        }

        return -1;
    }
}