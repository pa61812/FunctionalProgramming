using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionalPrograming.services
{
    public class PractiseServises : IPractiseServises
    {
        public string CheckMark(string check)
        {
            string result = "";
            // 使用 Stack 保存開括號及其在原始字串中的位置
            Stack<(char bracket, int index)> stack = new Stack<(char, int)>();
            // 定義每一種關閉括號對應的開括號
            Dictionary<char, char> bracketMap = new Dictionary<char, char> {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
            };
            // 逐字元檢查整個輸入字串
            for (int i = 0; i < check.Length; i++)
            {
                char c = check[i];
                // 如果是開括號 (左邊的)，就推進 stack 並記錄它的位置
                if (bracketMap.ContainsValue(c)) // 開括號
                {
                    stack.Push((c, i));
                }
                // 如果是關閉括號 (右邊的)，開始比對
                else if (bracketMap.ContainsKey(c)) // 關括號
                {
                    // 如果 stack 是空的，代表前面沒有對應的開括號，錯誤
                    if (stack.Count == 0)
                    {
                        result = $"錯誤：在位置 {i} 找到關閉括號 '{c}'，但沒有對應的開括號。";
                        return result;
                    }
                    // 從 stack 中刪除上一個開括號
                    var (openBracket, openIndex) = stack.Pop();
                    // 檢查是否與當前關括號配對
                    if (openBracket != bracketMap[c])
                    {
                        result = $"錯誤：在位置 {i} 找到關閉括號 '{c}'，但對應開括號是 '{openBracket}' (位置 {openIndex})。";
                        return result;
                    }
                }
                // 非括號字元忽略
            }

            if (stack.Count > 0)
            {
                var (leftoverBracket, leftoverIndex) = stack.Peek();
                result = $"錯誤：開括號 '{leftoverBracket}' (位置 {leftoverIndex}) 沒有被關閉。";
                return result;
            }

            result = "括號正確配對。";
            return result;
        }

        public string TwoSum(int[] nums, int target)
        {
            //記錄已遍歷的數字及其索引
            Dictionary<int, int> map = new Dictionary<int, int>();
            //陣列搜尋
            for (int i = 0; i < nums.Length; i++)
            {
                //目標數字-目前數字=差
                int complement = target - nums[i];
                //是否已經看過目標數字所缺的那一半
                if (map.ContainsKey(complement))
                {
                    var first = "第" + (map[complement] + 1) + "數字:" + nums[map[complement]] + "\n";
                    var second = "第" + (i + 1) + "數字:" + nums[i];
                    var result = first + second;
                    return result;
                }

                // 避免覆蓋先前儲存的索引，保留第一個出現的數字的位子
                if (!map.ContainsKey(nums[i]))
                {
                    map[nums[i]] = i;
                }
            }

            return "No two sum solution";
        }

        public string TopKElements(string[] kElements)
        {
            //設定次數紀錄表
            Dictionary<string, int> kMaps = new Dictionary<string, int>();

            foreach (string kElement in kElements)
            {
                if (!kMaps.ContainsKey(kElement))
                {
                    kMaps[kElement] = 0;
                }              
                kMaps[kElement]++;
            }

            // 步驟 2：用 LINQ 根據頻率排序，然後取出前 K 個 Key（數字）
            var kMap = kMaps
                .OrderByDescending(x => x.Value) // 依頻率降序
                .Take(1)                         // 取前 1 個
                .Select(x => x.Key)              // 只取文字
                .ToArray();                      // 轉成陣列
            var result = kMap.ToList().FirstOrDefault();
            return result+"出現"+ kMaps[result] + "次為最多次";
        }

        public string MergeArrayDESC(int[] num1, int[] num2)
        {
            //第一陣列
            int i = 0;
            //第二陣列
            int j = 0;
            List<int> results = new List<int>();

            // 用雙指標方式比大小，較小的就加入 result
            while (i < num1.Length && j < num2.Length)
            {
                if (num1[i] <= num2[j])
                {
                    results.Add(num1[i]);
                    i++;
                }
                else
                {
                    results.Add(num2[j]);
                    j++;
                }
            }

            // 若 num1 有剩下元素，全部加進來
            while (i < num1.Length)
            {
                results.Add(num1[i]);
                i++;
            }

            // 若 num2 有剩下元素，全部加進來
            while (j < num2.Length)
            {
                results.Add(num2[j]);
                j++;
            }
            string result = string.Join(",", results); ;
            string array1 = string.Join(",", num1); ;
            string array2 = string.Join(",", num2); ;

            return array1 +"跟"+ array2 +"組合後排序變成" +result;
        }

        public string MergeAndSort(int[] arr1, int[] arr2)
        {
            // 合併兩個陣列，然後排序
            var results= arr1
                .Concat(arr2)      // 合併
                .OrderBy(x => x)   // 排序
                .ToArray();        // 轉回陣列
            string result = string.Join(",", results); 
            string array1 = string.Join(",", arr1); 
            string array2 = string.Join(",", arr2); 
            
            return array1 + "跟" + array2 + "組合後排序變成" + result;
        }
    }
}
