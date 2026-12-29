public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;
        Dictionary<char, int> visited = new Dictionary<char, int>();

        for (var i = 0; i < s.Length; i++) {
            char currChar = s[i];

            if (visited.ContainsKey(currChar)) {
                visited[currChar] += 1;
            } else {
                visited.Add(currChar, 1);
            }
        }

        for (var i = 0; i < t.Length; i++) {
            char currChar = t[i];
            if (visited.ContainsKey(currChar)) {
                visited[currChar] -= 1;
                if (visited[currChar] <= 0)
                    visited.Remove(currChar);
            }
            else return false;
        }
        return true;
    }
}
