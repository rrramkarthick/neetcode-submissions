public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var valuesCounts = new Dictionary<int, int>();
        
        foreach(int num in nums){
            valuesCounts[num] = valuesCounts.GetValueOrDefault(num) + 1;
        }

        var priorityQueue = new PriorityQueue<int,int>();
        foreach(var (num,count) in valuesCounts){
            priorityQueue.Enqueue(num,count);
            if(priorityQueue.Count > k){
                priorityQueue.Dequeue();
            }
        }

        var results = new int[priorityQueue.Count];
        for(int i=results.Length -1; i >=0; i--){
            results[i] = priorityQueue.Dequeue();
        }

        return results;
    }
}
