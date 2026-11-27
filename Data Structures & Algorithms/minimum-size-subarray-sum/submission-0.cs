public class Solution {
    public int MinSubArrayLen(int target, int[] nums) {
        int left = 0;
        int result = nums.Length;
        bool x = false;
        int sum = 0;

        for (int right = 0; right < nums.Length; right++)
        {
            sum += nums[right];
            while(sum >= target)
            {
                x = true;
                if (right - left + 1 < result)
                {
                    result = right - left + 1;
                }
                sum -= nums[left];
                left++;
            }
        }

        if (x)
        {
            return result;
        }
        return 0;
    }
}