public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int[] res = new int[nums.Length];
        int zeroCount = 0; int value = 1;
        for(int i=0;i<nums.Length;i++){
            if(nums[i] != 0){
                value = value * nums[i];
            }
            else{
                zeroCount++;
            }
        }
        if(zeroCount > 1){
            return new int[nums.Length];
        }
        for(int i=0;i<nums.Length;i++){
            if(zeroCount>0){
                if(nums[i] == 0){
                    res[i] = value;
                }
                else{
                    res[i] = 0;
                }
            }
            else{
                res[i] = value/nums[i];
            }
        }
        return res;
    }
}
