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
            int[] freqArr = new int[26];
            foreach (var ch in strs[i]) {
                freqArr[ch - 'a']++;
            }
            string key = string.Join(",", freqArr);

            if (groupedAnagrams.ContainsKey(key)) {
                groupedAnagrams[key].Add(strs[i]);
            } else {
                groupedAnagrams.Add(key, new List<string> { strs[i] });
            }
        }

        foreach (var i in groupedAnagrams) {
            ans.Add(i.Value);
        }

        return ans;
    }
}
