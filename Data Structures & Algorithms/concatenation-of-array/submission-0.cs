public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int n = nums.Length;
        int[] res = new int[2*n];
        int index = 0;
        for(int i=0;i<2;i++){
            for(int j=0;j<n;j++){
                res[index++]=nums[j];
            }
        }
        return res;
    }
}