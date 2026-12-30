public class Solution {
    public string sortString(string str) {
        char[] charArr = str.ToCharArray();
        Array.Sort(charArr);
        string sortedString = new String(charArr);

        return sortedString;
    }

    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groupedAnagrams = new Dictionary<string, List<string>>();
        List<List<string>> ans = new List<List<string>>();

        for (var i = 0; i < strs.Length; i++) {
            string currentSortedKey = sortString(strs[i]);
            if (groupedAnagrams.ContainsKey(currentSortedKey)) {
                groupedAnagrams[currentSortedKey].Add(strs[i]);
            } else {
                groupedAnagrams.Add(currentSortedKey, new List<string> { strs[i] });
            }
        }

        foreach (var i in groupedAnagrams) {
            ans.Add(i.Value);
        }

        return ans;
    }
}
