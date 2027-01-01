public class Solution {
    public int CharacterReplacement(string s, int k) {
        var freq = new Dictionary<char, int>();

        var l = 0;
        var maxFreq = 0;
        var res = 0;

        for (int r = 0; r < s.Length; r++) {
            char c = s[r];

            freq[c] = freq.GetValueOrDefault(c, 0) + 1;

            maxFreq = Math.Max(maxFreq, freq[c]);

            int length = r - l + 1;

            if (length - maxFreq > k) {
                freq[s[l]]--;
                l++;
            }

            res = Math.Max(res, r - l + 1);
        }
        
        return res;
    }
}
