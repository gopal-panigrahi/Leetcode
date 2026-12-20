public class Solution {
    public int RemoveDuplicates(int[] nums) {
        int pointer = 0;
        for(int i = 1; i < nums.Length; i++) {
            if(nums[pointer] != nums[i]) {
                nums[++pointer] = nums[i];
            }
        }
        return pointer + 1;
    }
}