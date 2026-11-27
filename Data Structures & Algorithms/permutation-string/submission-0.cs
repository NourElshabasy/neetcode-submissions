public class Solution {
    public bool CheckInclusion(string s1, string s2) {
        int left = 0;
        int[] s1Count = new int[26];
        int[] s2Count = new int[26];

        if (s2.Length < s1.Length)
            return false;

        for (int i = 0; i < s1.Length; i++)
        {
            s1Count[s1[i] - 'a']++;
        }

        for (int i = 0; i < s1.Length - 1; i++)
        {
            s2Count[s2[i] - 'a']++;
        }

        for (int right = s1.Length - 1; right < s2.Length; right++)
        {
            s2Count[s2[right] - 'a']++;

            if (s1Count.SequenceEqual(s2Count))
                return true;
            
            s2Count[s2[left] - 'a']--;
            left++;
        }

        return false;
    }
}
