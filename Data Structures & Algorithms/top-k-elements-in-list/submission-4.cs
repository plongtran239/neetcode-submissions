public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var freq = new Dictionary<int, int>();
        var heap = new PriorityQueue<int, int>();

        foreach (int num in nums) {
            freq[num] = freq.GetValueOrDefault(num, 0) + 1;
        }

        foreach (var item in freq) {
            if (heap.Count < k) {
                heap.Enqueue(item.Key, item.Value);
            } 
            else if (heap.Peek() is int minNum &&
                     freq[minNum] < item.Value) {
                heap.Dequeue();
                heap.Enqueue(item.Key, item.Value);
            }
        }

        return heap.UnorderedItems
            .Select(x => x.Element)
            .ToArray();
    }
}