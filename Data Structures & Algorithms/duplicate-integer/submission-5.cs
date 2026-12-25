public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashedSet = new HashSet<int>();

        foreach (int num in nums) {
            if (hashedSet.Contains(num)) {
                return true;
            }
            hashedSet.Add(num);
        }

        return false;
    }
}