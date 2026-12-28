public class Solution {
    public bool IsValid(string s) {
        var dictionary = new Dictionary<char, char>();
        dictionary[']'] = '[';
        dictionary['}'] = '{';
        dictionary[')'] = '(';
        var stack = new Stack<char>();
        foreach(char c in s){
            if("{([".Contains(c))
                stack.Push(c);
            if("})]".Contains(c))
                if(stack.Count == 0 || stack.Pop() != dictionary[c])
                    return false;
        }
        if(stack.Count > 0)
            return false;
        return true;

    }
}
