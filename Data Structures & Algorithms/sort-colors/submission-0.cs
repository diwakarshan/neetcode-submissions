public class Solution {
    public void SortColors(int[] nums) {
        Dictionary<int,int> dict = new Dictionary<int,int>();
        foreach(int n in nums){
            dict[n] = dict.GetValueOrDefault(n,0) + 1;
        }
        int start = 0;
        for(int color =0;color<3;color++){
            if(dict.TryGetValue(color,out int value)){
                for(int i=start;i<start+value;i++){
                    nums[i] = color;
                }
            }
            start += value;
        }
    }
}