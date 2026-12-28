public class Solution {
    public int LongestConsecutive(int[] nums) {
        var stack = new HashSet<int>(nums);
        var res = 0;

        foreach (var num in stack) {
            if (stack.Contains(num - 1)) continue;

            var cur = num;
            var length = 1;
            while (stack.Contains(cur + 1)) {
                cur++;
                length++;
            } 

            res = Math.Max(res, length);
        }

        return res;
    }
}