public class Solution {
    public bool IsValid(string s) {
        var stack = new Stack<char>();

        var pairs = new Dictionary<char, char> {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (char c in s) {
            if (pairs.TryGetValue(c, out char opening)) {
                if (stack.Count == 0 || stack.Pop() != opening)
                    return false;
            } else {
                stack.Push(c);
            }
        }

        return stack.Count == 0;
    }
}