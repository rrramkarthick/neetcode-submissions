public class MyHashMap {

    private const int bucketSize = 1000001;

    private int?[] buckets;



    public MyHashMap() {
        buckets = new int?[bucketSize];
    }
    
    public void Put(int key, int value) {
        buckets[key] = value;
    }
    
    public int Get(int key) {
        return buckets[key] ?? -1;
    }
    
    public void Remove(int key) {
        buckets[key] = null;
    }
}

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */