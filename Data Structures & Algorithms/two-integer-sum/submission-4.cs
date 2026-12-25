public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var count = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++) {
            var diff = target - nums[i];
            if (count.ContainsKey(diff)) {
                return new int[] {count[diff], i};
            }
            count[nums[i]] = i;
        }

        return new int[] {0, 1};
    }
}
