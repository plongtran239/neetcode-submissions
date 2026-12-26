using System.Text;

public class Solution {

    public string Encode(IList<string> strs) {
        var result = new StringBuilder();

        foreach (var s in strs) {
            result.Append(s.Length)
                  .Append('#')
                  .Append(s);
        }

        return result.ToString();
    }

    public List<string> Decode(string s) {
        var result = new List<string>();
        int i = 0;

        while (i < s.Length) {
            int j = i;
            while (s[j] != '#') {
                j++;
            }

            int length = int.Parse(s.Substring(i, j - i));

            j++;

            string str = s.Substring(j, length);
            result.Add(str);

            i = j + length;
        }

        return result;
    }
}