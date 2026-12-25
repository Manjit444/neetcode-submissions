public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
        var cars = new (int pos, int spd)[position.Length];
        Stack<double> timediff = new();
        for(int i=0;i<position.Length;i++){
            cars[i] = (position[i],speed[i]);
        }
        Array.Sort(cars, (a, b) => b.pos.CompareTo(a.pos));

        foreach(var (p,d) in cars){
            double time= (double)(target-p)/d;
            if(timediff.Count ==0 || timediff.Peek() <time){
                timediff.Push(time);;
            }
            
        }
        return timediff.Count;
    }
}
