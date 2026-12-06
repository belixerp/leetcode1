public class Solution {
    public int LengthOfLastWord(string s) {
        int Length = 0;
        int sayac = s.Length - 1;

        while(sayac >= 0 && s[sayac] == ' ') 
        {
            sayac--;
        }
        while (sayac >= 0 && s[sayac] != ' ') {
            Length++;
            sayac--;
        }
        return Length;
    }
}