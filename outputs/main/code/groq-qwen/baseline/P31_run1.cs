public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (message == null || bannedWords == null || bannedWords.Count == 0)
            return message ?? "";

        // Split the message into words while preserving structure
        // We need to handle punctuation and case-insensitive matching
        
        // Approach: Use regex to replace banned words with asterisks of same length
        // For each banned word, create a pattern that matches the word as a whole word
        // (bounded by word boundaries or non-alphanumeric characters)
        
        string result = message;
        
        foreach (var bannedWord in bannedWords)
        {
            if (string.IsNullOrEmpty(bannedWord))
                continue;
                
            // Create a regex pattern that matches the banned word as a whole word
            // Word boundaries: the word should not be part of a larger word
            // We use \b for word boundaries, but we need to be careful with case insensitivity
            
            string pattern = @"\b" + System.Text.RegularExpressions.Regex.Escape(bannedWord) + @"\b";
            
            // Replace with asterisks of the same length
            string replacement = new string('*', bannedWord.Length);
            
            result = System.Text.RegularExpressions.Regex.Replace(result, pattern, replacement, 
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
        
        return result;
    }
}