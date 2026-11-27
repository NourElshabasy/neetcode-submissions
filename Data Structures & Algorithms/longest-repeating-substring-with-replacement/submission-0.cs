public class Solution {
    public int CharacterReplacement(string s, int k) {
        var count = new Dictionary<char, int>(26);
        int left = 0;
        int result = 0;

        for (char c = 'A'; c <= 'Z'; c++)
        {
            count[c] = 0;
        }

        for(int right = 0; right < s.Length; right++)
        {
            count[s[right]]++; 

            while ((right - left + 1) - count.Values.Max() > k)
            {
                count[s[left]]--;
                left++;
            }
            result = Math.Max(result, (right - left + 1));
        }

        return result;


    }
}
