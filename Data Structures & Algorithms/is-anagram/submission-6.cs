public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;
        
        var map = new Dictionary<char, int>();

        for (int i = 0; i < s.Length; i++) {
            char a = s[i];
            char b = t[i];
            map[a] = map.GetValueOrDefault(a) + 1;
            map[b] = map.GetValueOrDefault(b) - 1;
        }

        foreach (var value in map.Values) {
            if (value != 0) return false;
        }

        return true;
    }
}
