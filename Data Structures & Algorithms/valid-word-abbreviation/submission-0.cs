public class Solution {
    public bool ValidWordAbbreviation(string word, string abbr) {
        int i = 0, j = 0;

        while(i < word.Length && j < abbr.Length)
        {
            char w_c = word[i];
            char a_c = abbr[j];

            if(char.IsDigit(a_c))
            {
                if(a_c == '0')
                {
                    return false;
                }

                int curr = 0;

                while(j < abbr.Length && char.IsDigit(abbr[j]))
                {
                    curr = curr * 10 + (abbr[j] - '0');
                    j++;
                }

                i = i + curr;
            }
            else
            {
                if(w_c != a_c)
                {
                    return false;
                }
                i++;
                j++;
            }
        }
        return  i == word.Length && j == abbr.Length;
    }
}