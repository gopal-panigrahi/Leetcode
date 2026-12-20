public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int k = 0, pointer = 0;
        for(int i = 0; i < nums.Length; i++) {
            if (nums[i] == val) {
                k++;
            } else {
                nums[pointer++] = nums[i];
            }
        }
        return pointer;
    }
}