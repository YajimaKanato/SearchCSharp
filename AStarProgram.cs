using System;

class AStarProgram
{
    Dictionary<Node, AStarRecord> _record;

    public Stack<Node> AStar(Node start, Node goal)
    {
        //探索した隣接ノードを格納する優先度つきキュー
        var openList = new PriorityQueue<Node, float>();
        //探索済みノードを格納する集合
        var closedList = new HashSet<Node>();
        //ノードの情報を記録する辞書
        _record = new Dictionary<Node, AStarRecord>();

        //スタートノードに関する情報について処理
        var newG = 0f;
        var newH = Heuristic(start, goal);
        var newF = newG + newH;
        _record[start] = new AStarRecord(newG, newH, newF, null);
        openList.Enqueue(start, newF);

        while (openList.Count > 0)
        {
            //評価値が最も小さいノードを取得
            var currentNode = openList.Dequeue();
            //ゴールに到達したら終了
            if (currentNode == goal)
            {
                return BuildPath(goal);
            }
            //取得したノードを探索済みにする
            closedList.Add(currentNode);

            foreach (var node in currentNode.Neighbors)
            {
                //探索済みならスキップ
                if (closedList.Contains(node)) continue;

                //隣接頂点に対してコストを計算
                newG = _record[currentNode].G + Vector3.Distance(currentNode.Position, node.Position);
                //新しいノードかどうかを判定
                var isNew = !_record.TryGetValue(node,out var nodeRecord);
                //ノードが新しいもの、または計算した実コストがより良いものであれば更新
                if (isNew || newG < nodeRecord.G)
                {
                    newH = Heuristic(node, goal);
                    newF = newG + newH;
                    _record[node] = new AStarRecord(newG, newH, newF, currentNode);
                    //情報を更新する際に新しいノードなら新規作成、既存のものであればヒープを再構築
                    if (isNew)
                    {
                        openList.Enqueue(node, newF);
                    }
                    else
                    {
                        openList.BuildHeap();
                    }
                }
            }
        }
        return null;
    }

    /// <summary>
    /// ヒューリスティック関数
    /// 今回は２点間の距離を求める
    /// </summary>
    /// <param name="a">始点のノード</param>
    /// <param name="b">終点のノード</param>
    /// <returns>２点間の距離</returns>
    float Heuristic(Node a, Node b)
    {
        return Vector3.Distance(a.Position, b.Position);
    }

    /// <summary>
    /// ゴールからスタートまでの経路を構築する関数
    /// </summary>
    /// <param name="goal">ゴールノード</param>
    /// <returns>経路を格納したスタック</returns>
    Stack<Node> BuildPath(Node goal)
    {
        //経路を格納するスタック
        var path = new Stack<Node>();
        var currentNode = goal;
        //スタートノードの親はnullであるためそこまで辿る
        while (currentNode != null)
        {
            //自分をスタックに格納して親ノードに対して繰り返して処理する
            path.Push(currentNode);
            currentNode = _record[currentNode].Parent;
        }
        return path;
    }
}

/// <summary>
/// 簡易的優先度つきキュー
/// </summary>
/// <typeparam name="TElement">要素の型</typeparam>
/// <typeparam name="TPriority">優先度の型</typeparam>
public class PriorityQueue<TElement, TPriority> where TPriority : IComparable<TPriority>
{
    List<(TElement element, TPriority priority)> _list = new();
    public int Count => _list.Count;

    /// <summary>
    /// 要素をキューに追加する関数
    /// </summary>
    /// <param name="element">追加する要素</param>
    /// <param name="priority">要素の優先度</param>
    public void Enqueue(TElement element, TPriority priority)
    {
        _list.Add((element, priority));
        EnqueueHeapify();
    }

    /// <summary>
    /// 優先度が最も高い要素をキューから取り出す関数
    /// </summary>
    /// <returns>優先度が最も高い要素</returns>
    /// <exception cref="InvalidOperationException">キューが空の時のエラー</exception>
    public TElement Dequeue()
    {
        if (_list.Count <= 0) throw new InvalidOperationException("PriorityQueue is empty");
        //先頭と末尾の要素を入れ替える
        var index = _list.Count - 1;
        (_list[0], _list[index]) = (_list[index], _list[0]);
        //末尾の要素(最小値)を取得してリストから削除
        var element = _list[index];
        _list.RemoveAt(index);
        return element.element;
    }

    /// <summary>
    /// ヒープを構築する関数
    /// </summary>
    public void BuildHeap()
    {
        var n = _list.Count;
        //未ソート配列のヒープ構築
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            Heapify(i);
        }
    }

    /// <summary>
    /// 要素を追加した時のヒープ構築をする関数
    /// </summary>
    void EnqueueHeapify()
    {
        int child = _list.Count - 1;
        while (true)
        {
            //子ノードがルートに達したら終了
            if (child <= 0) break;
            //親ノードのインデックスを取得
            int parent = (child - 1) / 2;
            //親ノードの優先度の方が高い（値が小さい）ならば終了
            if (_list[parent].priority.CompareTo(_list[child].priority) < 0) break;
            //親と子を入れ替える
            (_list[parent], _list[child]) = (_list[child], _list[parent]);
            child = parent;
        }
    }

    /// <summary>
    /// 任意のデータをヒープ化する関数
    /// </summary>
    /// <param name="parent">ヒープ化するデータ</param>
    void Heapify(int parent)
    {
        int size = _list.Count;
        while (true)
        {
            //子ノードのインデックスを取得
            int childLeft = 2 * parent + 1;
            int childRight = childLeft + 1;
            //左の子が存在しなければ終了
            if (childLeft >= size) break;
            //小さい方の子を取得
            int smallerChild = childLeft;
            if (childRight < size && _list[childLeft].priority.CompareTo(_list[childRight].priority) > 0)
            {
                smallerChild = childRight;
            }

            //親ノードの優先度の方が高い（値が小さい）ならば終了
            if (_list[parent].priority.CompareTo(_list[smallerChild].priority) < 0) break;
            //親と子を入れ替える
            (_list[parent], _list[smallerChild]) = (_list[smallerChild], _list[parent]);
            parent = smallerChild;
        }
    }
}

/// <summary>ノードの情報を記録するクラス</summary>
class AStarRecord
{
    /// <summary>このノードに到達するのにかかる実コスト</summary>
    float _g;
    /// <summary>このノードからゴールまでの推定コスト</summary>
    float _h;
    /// <summary>実コストと推定コストを足した評価値</summary>
    float _f;
    /// <summary>このノードに到達する直前のノード</summary>
    Node? _parent;

    public float G => _g;
    public float H => _h;
    public float F => _f;
    public Node? Parent => _parent;

    public AStarRecord(float g, float h, float f, Node parent)
    {
        _g = g;
        _h = h;
        _f = f;
        _parent = parent;
    }
}

/// <summary>ノードクラス</summary>
class Node
{
    /// <summary>ノードの番号</summary>
    int _id;
    /// <summary>ノードの3次元座標</summary>
    Vector3 _position;
    /// <summary>隣接ノードの集合</summary>
    List<Node> _neighbors = new List<Node>();

    public Vector3 Position => _position;
    public List<Node> Neighbors => _neighbors;
    public Node(int id, Vector3 position)
    {
        _id = id;
        _position = position;
    }

    public override string ToString()
    {
        return "Node" + _id;
    }
}

/// <summary>3次元座標</summary>
struct Vector3
{
    public readonly float _x;
    public readonly float _y;
    public readonly float _z;

    public Vector3(float x, float y, float z)
    {
        _x = x;
        _y = y;
        _z = z;
    }

    /// <summary>
    /// ２点間の距離を計算する関数
    /// </summary>
    /// <param name="a">始点</param>
    /// <param name="b">終点</param>
    /// <returns>距離</returns>
    public static float Distance(Vector3 a, Vector3 b)
    {
        var dx = a._x - b._x;
        var dy = a._y - b._y;
        var dz = a._z - b._z;
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public override string ToString()
    {
        return $"({_x}, {_y}, {_z})";
    }
}