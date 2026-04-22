public class Solution 
{
    public bool IsValid(string s) 
    {
        Stack<char> stack = new();
        Dictionary<char,char> bracketMap = new()
        {
            {')', '('},
            {']', '['},
            {'}', '{'}
        };

        foreach(char c in s)
        {
            if(c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            }
            else
            {
                if(stack.Count == 0 || stack.Peek() != bracketMap[c])
                {
                    return false;
                }
                stack.Pop();
            }
        }

        return stack.Count == 0;
    }
}
