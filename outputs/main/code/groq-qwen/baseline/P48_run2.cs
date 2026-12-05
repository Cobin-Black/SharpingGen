public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return string.Empty;

        // Remove all control characters and non-printable characters
        // Keep only visible characters
        var result = new System.Text.StringBuilder(name.Length);
        foreach (char c in name)
        {
            // Allow printable ASCII characters (32-126) and common Unicode letters/digits
            if (char.IsControl(c))
                continue;
            // Allow letters, digits, spaces, and some common punctuation
            if (char.IsLetter(c) || char.IsDigit(c) || c == ' ' || c == '_' || c == '-' || c == '.' || c == '!' || c == '?' || c == '@' || c == '#' || c == '$' || c == '%' || c == '&' || c == '*' || c == '(' || c == ')' || c == '[' || c == ']' || c == '{' || c == '}' || c == '<' || c == '>' || c == '/' || c == '\\' || c == '"' || c == '\'' || c == ',' || c == ';' || c == ':' || c == '+' || c == '=' || c == '|' || c == '`' || c == '~' || c == '^')
                result.Append(c);
        }

        string trimmed = result.ToString().Trim();

        // Limit length to a reasonable maximum (e.g., 20 characters)
        if (trimmed.Length > 20)
            trimmed = trimmed.Substring(0, 20).TrimEnd();

        return trimmed;
    }
}