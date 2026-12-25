public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var count = new Dictionary<int, int>();

        foreach (var num in nums) {
            count[num] = count.GetValueOrDefault(num, 0) + 1;
        }

        var buckets = new List<int>[nums.Length + 1];
        foreach (var entry in count) {
            int freq = entry.Value;
            if (buckets[freq] == null) {
                buckets[freq] = new List<int>();
            }
            buckets[freq].Add(entry.Key);
        }

        var res = new int[k];
        int index = 0;
        for (int i = buckets.Length - 1; i >= 0; i--) {
            if (buckets[i] != null) {
                foreach (int value in buckets[i]) {
                    res[index++] = value;
                    if (index == k) {
                        return res;
                    }
                }
            }
        }

        return res;
    }
}
