public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var freq = new Dictionary<int, int>();
        foreach (int n in nums) {
            freq[n] = freq.GetValueOrDefault(n, 0) + 1;
        }

        var buckets = new List<int>[nums.Length + 1];
        foreach (var item in freq) {
            var frequency = item.Value;
            if (buckets[frequency] is null) {
                buckets[frequency] = new List<int>();
            }
            buckets[frequency].Add(item.Key);
        }

        var result = new List<int>();
        for (int i = buckets.Length - 1; i >= 0; i--) {
            if (buckets[i] == null) continue;

            foreach (int num in buckets[i]) {
                result.Add(num);

                if (result.Count == k) {
                    return result.ToArray();
                }
            }
        }

        return result.ToArray();
    }
}
