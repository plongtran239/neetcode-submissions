class Solution {
    public int longestConsecutive(int[] nums) {
        Set<Integer> setNums = new HashSet<>();
        int result = 0;
        for (int num : nums) {
            setNums.add(num);
        }

        for (int num : setNums) {
            if (!setNums.contains(num - 1)) {
                int length = 1;
                while (setNums.contains(num + length)) {
                    length++;
                }
                result = Math.max(result, length);
            }
        }

        return result;
    }
}
