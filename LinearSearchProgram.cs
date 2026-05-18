using System;

class LinearSearchProgram
{
    /// <summary>
    /// 線形探索
    /// </summary>
    /// <param name="array">探索する配列</param>
    /// <param name="target">調べる値</param>
    /// <returns>値が存在するか</returns>
    public bool LinearSearch(int[] array, int target)
    {
        //配列を先頭から末尾まで調べる
        for (int i = 0; i < array.Length; i++)
        {
            //調べる値が存在したらtrueを返す
            if (array[i] == target) return true;
        }
        //最後まで見つからなかったらfalseを返す
        return false;
    }
}