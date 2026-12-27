public class MyHashSet {

    private List<int>[] buckets = new List<int>[1000];

    private int Index(int key) => key % 1000;

    public MyHashSet() {
        
    }
    
    public void Add(int key) {
        int i = Index(key);
        if(buckets[i] == null)
            buckets[i] = new List<int>();
        if(!buckets[i].Contains(key))
            buckets[i].Add(key);
    }
    
    public void Remove(int key) {
        int i = Index(key);
        if(buckets[i] != null)
            buckets[i].Remove(key);
    }
    
    public bool Contains(int key) {
        int i = Index(key);
        if(buckets[i] != null)
            return buckets[i].Contains(key);
        return false;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */