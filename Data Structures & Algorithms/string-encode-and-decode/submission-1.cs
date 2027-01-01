public class Solution {

    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();
        foreach(string s in strs){
            builder.Append(s.Length).Append('#').Append(s);
        }
        return builder.ToString();
    }

    public List<string> Decode(string s) {
        var list = new List<string>();
        int i=0;
        while(i < s.Length){
            var index = i;
            while(s[index]!='#'){
                index++;
            }
            var length = int.Parse(s.Substring(i,index-i));
            list.Add(s.Substring(index+1, length));
            i= index + 1 + length;
        }
        return list;
   }
}
