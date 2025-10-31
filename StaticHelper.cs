using System.Text;

namespace ExtensionTask
{
    public static class StaticHelper
    {
        public static bool  IsOdd (this int number)
        {
            return number % 2 != 0;
        }
        public static bool IsEven (this int number)
        {
            return number % 2 == 0;
        }
        public static bool HasDigit (this string text) 
        {
            foreach (char c in text) {
                if (char.IsDigit(c)) {
                    return true;
                }
            }
            return false;
        }
        public static bool CheckPassword(this string password)
        {
                if (password.Length < 8)
                {
                    return false;
                }
                bool hasUpper = false;
                bool hasLower = false;
                bool hasDigit = false;
                foreach (char c in password)
                {
                    if (char.IsUpper(c)) hasUpper = true;
                    else if (char.IsLower(c)) hasLower = true;
                    else if (char.IsDigit(c)) hasDigit = true;
                }
                return hasUpper && hasLower && hasDigit;
        }
        public static string Capitalize(this string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            StringBuilder sb = new StringBuilder(text);
            sb[0] = char.ToUpper(sb[0]);
            for (int i = 1; i < sb.Length; i++)
                sb[i] = char.ToLower(sb[i]);
            return sb.ToString();
        }
        public static string CustomSubstring(this string text, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (startIndex < 0 || length < 0 || startIndex + length > text.Length)
                return "Index xətası!";

            StringBuilder sb = new StringBuilder();
            for (int i = startIndex; i < startIndex + length; i++)
                sb.Append(text[i]);

            return sb.ToString();
        }
        public static bool CustomContains(this string text, string value)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(text)) return false;

            for (int i = 0; i <= text.Length - value.Length; i++)
            {
                StringBuilder temp = new StringBuilder();
                for (int j = 0; j < value.Length; j++)
                    temp.Append(text[i + j]);

                if (temp.ToString() == value)
                    return true;
            }
            return false;
        }
    }

}
