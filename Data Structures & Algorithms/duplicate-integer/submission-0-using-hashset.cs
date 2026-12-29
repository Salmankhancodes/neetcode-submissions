public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> uniqueContainer = new HashSet<int>();

        for(var i=0;i<nums.Length;i++){
            if(uniqueContainer.Contains(nums[i])) return true;
            uniqueContainer.Add(nums[i]);
        }
        return false;
    }
}
