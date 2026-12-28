public class MyHashMap {

    private int[][] buckets;

    public MyHashMap() {
        buckets = new int[1000001][];
    }

    public void Put(int key, int value) {
        if(buckets[key] == null)
            buckets[key]= new int[1];
        buckets[key][0] = value;
    }
    
    public int Get(int key) {
        if(buckets[key] == null)
            return -1;
        return buckets[key][0];
    }
    
    public void Remove(int key) {
        if(buckets[key] != null)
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