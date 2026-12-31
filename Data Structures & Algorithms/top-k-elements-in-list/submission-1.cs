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

        PriorityQueue<int, int> pq = new PriorityQueue<int,int>();
        
        foreach(var pair in freqMap){
            pq.Enqueue(pair.Key, pair.Value);
            if(pq.Count > k){
                pq.Dequeue();
            }
        }

        while(pq.Count > 0){
            ans.Add(pq.Dequeue());
        }
        return ans.ToArray();
    }
}
