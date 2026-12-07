public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> dict = new Dictionary<int,int>();
        foreach(int i in nums){
            dict[i] = dict.GetValueOrDefault(i,0) + 1;
        }
        List<int[]> list = dict.Select(entry => new int[]{entry.Value,entry.Key}).ToList();
        list.Sort((a,b)=>b[0].CompareTo(a[0]));
        int[] res = new int[k];
        for(int i=0;i<k;i++){
            res[i] = list[i][1];
        }
    return res;
    }
}
