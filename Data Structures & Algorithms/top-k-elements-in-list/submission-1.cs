public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var count = new Dictionary<int, int>();

        foreach (var num in nums) {
            count[num] = count.GetValueOrDefault(num, 0) + 1;
        }

        var maxHeap = new PriorityQueue<int, int>(
            Comparer<int>.Create((a, b) => b - a)
        );

        foreach (var entry in count) {
            maxHeap.Enqueue(entry.Key, entry.Value);
        }

        var res = new int[k];
        for (int i = 0; i < k; i++) {
            res[i] = maxHeap.Dequeue();
        } 

        return res;
    }
}
