public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++) {
            var diff = target - nums[i];
            
            if (map.TryGetValue(diff, out int j)) {
                return new int[] {j, i};
            }

            map[nums[i]] = i;
        }

        return Array.Empty<int>();
    }
}
