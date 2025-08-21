using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionalPrograming.services
{
    internal interface IPractiseServises
    {
        /// <summary>
        /// 檢查()[]{}符號正確
        /// </summary>
        /// <param name="check">檢查字串</param>
        /// <returns></returns>
        public string CheckMark(string check);
        /// <summary>
        /// 搜尋陣列中是否有數字可配對為合
        /// </summary>
        /// <param name="nums">數字陣列</param>
        /// <param name="target">合</param>
        /// <returns></returns>
        public string TwoSum(int[] nums, int target);
        /// <summary>
        /// 找到陣列內出現最多次的字
        /// </summary>
        /// <param name="kElements">檢查陣列</param>
        /// <returns></returns>
        public string TopKElements(string[] kElements);
        /// <summary>
        /// 合併陣列後重新排序(已先排序)
        /// </summary>
        /// <param name="num1">第一個陣列</param>
        /// <param name="num2">第二個陣列</param>
        /// <returns></returns>
        public string MergeArrayDESC(int[] num1, int[]num2);
        /// <summary>
        /// 合併陣列後重新排序(未先排序)
        /// </summary>
        /// <param name="arr1">第一個陣列</param>
        /// <param name="arr2">第二個陣列</param>
        /// <returns></returns>
        public string MergeAndSort(int[] arr1, int[] arr2);
    }
}
