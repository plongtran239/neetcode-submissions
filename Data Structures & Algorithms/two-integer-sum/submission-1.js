class Solution {
    /**
     * @param {number[]} nums
     * @param {number} target
     * @return {number[]}
     */
    twoSum(nums, target) {
        const map = new Map()
        map.set(nums[0], 0)

        for (let i = 1; i < nums.length; i++) {
            const value = map.get(target - nums[i])
            if (value != undefined) {
                return [value, i]
            }
            map.set(nums[i], i)
        }
    }
}
