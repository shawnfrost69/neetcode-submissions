public class Solution {
    public bool IsPalindrome(string s) {
          int i = 0;
        int j = s.Length -1;

        while(i < j)
        {
            char c1 = ToLowerCase(s[i]);
            char c2 = ToLowerCase(s[j]);

            if(!isAlphaNumeric(c1))
            {
                i++;
            }
            else if(!isAlphaNumeric(c2))
            {
                j--;
            }
            else if(c1 != c2)
            {
                return false;
            }
            else
            {
                i++;
                j--;
            }
        }
            return true;
        }
    
        
        private char ToLowerCase(char c)
        {
            int num = c - 'A';

            if(num >= 0 && num < 26)
            {
                return(char)(num + 'a');
            }
            return c;
        }

        private bool isAlphaNumeric(char c)
        {
            int charL = c - 'a';
            int num = c - '0';
            
            if(charL >= 0 && charL < 26 || num >= 0 && num <= 9)
            {
                return true;
            }
            return false;
    }
}
