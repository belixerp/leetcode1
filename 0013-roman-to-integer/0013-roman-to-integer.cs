public class Solution {
    private int GetValue(char hrf)
    {
        switch (hrf)
        {
            case 'I': return 1;
            case 'V': return 5;
            case 'X': return 10;
            case 'L': return 50;
            case 'C': return 100;
            case 'D': return 500;
            case 'M': return 1000;
            default: return 0;
        }
    }
    public int RomanToInt(string sayi) {
        int total = 0;

        for(int i = 0; i< sayi.Length; i++)
        {
            int currentVal = GetValue(sayi[i]);
            
            if (i < sayi.Length - 1 && currentVal < GetValue(sayi[i + 1])) 
            {
                total -= currentVal;
            }
            else
            {
                total += currentVal;
            }
        }
        return total;
    }
}