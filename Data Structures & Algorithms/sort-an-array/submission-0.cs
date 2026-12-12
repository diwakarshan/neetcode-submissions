public class Solution {
    public int[] SortArray(int[] nums) {
        MergeSort(nums,0,nums.Length-1);
        return nums;
    }
    public void MergeSort(int[] arr, int left, int right){
        if(left>=right){
            return;
        }
        int mid = (left+right)/2;
        MergeSort(arr, left, mid);
        MergeSort(arr, mid+1, right);
        Merge(arr,left,mid,right);
    }
    public void Merge(int[] arr, int left, int mid, int right){
        int length1 = mid - left + 1;
        int length2 = right - mid;
        int[] leftArray = new int[length1];
        int[] rightArray = new int[length2];
        for(int i=0;i<length1;i++){
            leftArray[i] = arr[i+left];
        }
        for(int i=0;i<length2;i++){
            rightArray[i] = arr[mid +i +1];
        }
        int pointer1 = 0; int pointer2 = 0; int arrayPointer = left;
        while(pointer1<leftArray.Length && pointer2<rightArray.Length){
            if(leftArray[pointer1]<=rightArray[pointer2]){
                arr[arrayPointer++] = leftArray[pointer1++];
                // arrayPointer++;
                // pointer1++;
            }
            else{
                arr[arrayPointer++] = rightArray[pointer2++];
                // arrayPointer++;
                // pointer2++;
            }
        }
        while(pointer1<leftArray.Length){
            arr[arrayPointer++] = leftArray[pointer1++];
        }
        while(pointer2<rightArray.Length){
            arr[arrayPointer++] = rightArray[pointer2++];
        }
    }
}