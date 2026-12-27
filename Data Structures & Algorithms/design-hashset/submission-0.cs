public class MyHashSet {

    private bool[] arrs;

    public MyHashSet() {
        arrs = new bool[1000001];
    }
    
    public void Add(int key) {
        arrs[key] = true;
    }
    
    public void Remove(int key) {
        arrs[key] = false;
    }
    
    public bool Contains(int key) {
        return arrs[key];
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */