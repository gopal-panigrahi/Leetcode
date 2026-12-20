public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int current = 1, pointer = 0;
        for(int i = 1; i < nums.Length; i++) {
            if(nums[pointer] == nums[i]) {
                current++;
                if (current <= 2) {
                    nums[++pointer] = nums[i];
                }
            } else {
                nums[++pointer] = nums[i];
                current = 1;
            }
        }
        return pointer + 1;
    }
}