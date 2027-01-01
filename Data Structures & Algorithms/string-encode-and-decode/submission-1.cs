public class Solution {
    public string Encode(IList<string> strs) {
        if (strs.Count == 0)
            return "";
        var sb = new StringBuilder();
        foreach (var str in strs) {
            sb.Append(str.Length);
            sb.Append("é");
            sb.Append(str);
        }
        return sb.ToString();
    }

    public List<string> Decode(string s) {
        if (s.Length == 0)
            return new List<string>();
        List<string> ans = new List<string>();

        int currIdx = 0;
        while (currIdx < s.Length) {
            int deli = s.IndexOf("é", currIdx);
            int charSize = int.Parse(s.Substring(currIdx, deli - currIdx));
            currIdx = deli + 1;
            ans.Add(s.Substring(currIdx, charSize));
            currIdx+=charSize;
        }

        return ans;
    }
}
