public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> visited = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++) {
            int curr = target - nums[i];
            if (visited.ContainsKey(curr)) {
                return [visited[curr], i];
            } else {
                if (!visited.ContainsKey(nums[i]))
                    visited.Add(nums[i], i);
            }
        }
        return null;
    }
}
