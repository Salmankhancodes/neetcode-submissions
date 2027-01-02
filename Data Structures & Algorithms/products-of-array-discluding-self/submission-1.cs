public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        List<int> left = new List<int>();
        List<int> right = new List<int>();

        int currProd = 1;
        left.Add(1);
        for (int i = 1; i < nums.Length; i++) {
            int newCurr = nums[i - 1] * currProd;
            left.Add(newCurr);
            currProd = newCurr;
        }
        currProd = 1;
        right.Insert(0, currProd);
        for (int i = nums.Length - 2; i >= 0; i--) {
            int newCurr = nums[i + 1] * currProd;
            right.Insert(0, newCurr);
            currProd = newCurr;
        }
        List<int> ans = new List<int>();
        for (int i = 0; i < nums.Length; i++) {
            ans.Add(left[i]*right[i]);
        }

        return ans.ToArray();
    }
}
