public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashedSet = new (nums);

        return hashedSet.Count() != nums.Length;
    }
}