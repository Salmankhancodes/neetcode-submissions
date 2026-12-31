public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> freqMap = new Dictionary<int, int>();
        List<int> ans = new List<int>();
        for (var i = 0; i < nums.Length; i++) {
            if (!freqMap.ContainsKey(nums[i])) {
                freqMap.Add(nums[i], 0);
            }
            freqMap[nums[i]]++;
        }

        var sortedMap = freqMap.OrderByDescending(pair => pair.Value).ToList();
        foreach (var pair in sortedMap) {
            ans.Add(pair.Key);
        }

        return ans.Take(k).ToArray();
    }
}
