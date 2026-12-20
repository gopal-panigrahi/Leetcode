public class Solution {
    public int MajorityElement(int[] nums) {
        int current = 0, votes = 1;
        for(int i = 1; i < nums.Length; i++) {
            if(nums[i] == nums[current]) {
                votes++;
            } else {
                votes--;
                if(votes == 0) {
                    current = i;
                    votes = 1;
                }
            }
            Console.WriteLine(nums[i] + "," + nums[current]);
        }
        return nums[current];
    }
}