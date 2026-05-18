using System;

class DFSProgram
{
    /// <summary>
    /// 深さ優先探索
    /// </summary>
    /// <param name="start">スタートノード</param>
    /// <param name="goal">ゴールノード</param>
    /// <param name="n">ノード数</param>
    /// <param name="adj">隣接情報</param>
    /// <returns>ゴールに到達したかどうか</returns>
    public bool DFS(int start, int goal, int n, Dictionary<int, List<int>> adj)
    {
        //スタートとゴールが同じ時
        if (start == goal) return true;

        //訪問済みフラグ
        var visited = new bool[n];
        //到達したノードを追加するスタック
        var stack = new Stack<int>();
        //スタートをスタックに追加し、「訪問済み」にする
        stack.Push(start);
        visited[start] = true;

        //スタックが空でない間繰り返す
        while (stack.Count > 0)
        {
            //スタックからノードを取り出し、そこに移動
            var currentNode = stack.Pop();

            //隣接ノードを調べる
            foreach (var node in adj[currentNode])
            {
                //ゴールであればtrueを返す
                if (node == goal) return true;
                //未訪問の場合スタックに追加し、「訪問済み」にする
                if (!visited[node])
                {
                    stack.Push(node);
                    visited[node] = true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 深さ優先探索
    /// </summary>
    /// <param name="stack">到達したノードを登録するスタック、スタートを追加しておく</param>
    /// <param name="visited">訪問済みフラグを管理する配列、スタートは「訪問済み」にしておく</param>
    /// <param name="adj">隣接情報</param>
    /// <param name="goal">ゴールノード</param>
    /// <returns>ゴールに到達したかどうか</returns>
    public bool DFS(Stack<int> stack, bool[] visited, Dictionary<int, List<int>> adj, int goal)
    {
        //スタックが空ならfalseを返す
        if(stack == null || stack.Count == 0) return false;
        //スタックからノードを取り出し、そこに移動
        var currentNode = stack.Pop();

        //隣接ノードを調べる
        foreach (var node in adj[currentNode])
        {
            //ゴールであればtrueを返す
            if (node == goal) return true;
            //未訪問の場合スタックに追加し、「訪問済み」にする
            if (!visited[node])
            {
                stack.Push(node);
                visited[node] = true;
            }
        }

        //再帰呼び出し
        return DFS(stack, visited, adj, goal);
    }
}