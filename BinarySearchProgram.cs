using System;

class BinarySearchProgram
{
    /// <summary>
    /// 二分探索
    /// </summary>
    /// <param name="array">探索する配列</param>
    /// <param name="left">探索する範囲の左のインデックス</param>
    /// <param name="right">探索する範囲の右のインデックス</param>
    /// <param name="target">目的のデータ</param>
    /// <returns>目的のデータがあったかどうか</returns>
    public bool BinarySearch(int[] array, int left, int right, int target)
    {
        //配列の長さが0以下になったらfalseを返す
        if (left > right) return false;
        //真ん中の番号を取得する
        int mid = (left + right) / 2;
        //真ん中のデータと目的のデータが一致していたらtrueを返す
        if (array[mid] == target) return true;
        //目的のデータが真ん中のデータよりも小さいか大きいかで調べる範囲を狭めて再帰的に探索する
        if (target < array[mid])
        {
            return BinarySearch(array, left, mid - 1, target);
        }
        else
        {
            return BinarySearch(array, mid + 1, right, target);
        }
    }
}