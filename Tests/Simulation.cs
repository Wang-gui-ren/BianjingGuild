using System;
using System.IO;
using System.Linq;

class Test {
 static void CheckTargets(){
  int[,] expected={{12,16},{18,20},{22,24}};
  for(int n=2;n<=4;n++){
   for(int mode=0;mode<2;mode++){
    int goal=expected[n-2,mode];
    if(Guild.Target(n,mode==1)!=goal)throw new Exception("Menu goal mismatch");
    foreach(int delta in new[]{-1,0,1}){
     var g=new Guild(n,1,mode==1);
     if(g.Goal!=goal)throw new Exception("New game goal mismatch");
     g.phase=1;g.turn=g.rounds*n-1;g.trades=goal+delta;
     if(!g.Do(5,0)||g.phase!=(delta<0?3:2))throw new Exception("Incorrect auction gate");
    }
   }
   foreach(int multiplier in new[]{1,4,5}){
    var saved=new Guild(n,1){quota=multiplier};
    if(saved.Goal!=n*multiplier)throw new Exception("Saved quota changed");
   }
  }
 }
 static void Main(string[] args){
  CheckTargets();
  int first=args.Length>0?int.Parse(args[0]):1;
  int runs=args.Length>1?int.Parse(args[1]):100;
  if(first<=0||runs<=0||runs>100000||first>int.MaxValue-runs)throw new ArgumentOutOfRangeException();
  using(var log=new StreamWriter("Tests/results.csv")){
   log.WriteLine("n,mode,target,seed,orders,turn,auction,sweep");
   for(int n=2;n<=4;n++)foreach(bool strict in new[]{false,true}){
    string mode=strict?"strict":"standard";
    int[] orders=new int[runs];int sweep=0,pass=0;
    for(int k=first;k<first+runs;k++){
     Guild g=new Guild(n,k,strict);int[] bid=new int[4];
     for(int t=0;t<110&&g.phase!=3;t++){
      var b=g.Bot();
      if(!(b[0]==6?g.Offer(b[1],bid):g.Do(b[0],b[1],b[2],b[3],b[4])))
       throw new Exception("illegal "+string.Join(",",b));
     }
     if(g.turn!=n*12||g.phase!=3||g.auction!=(g.trades>=g.Goal?3:0))
      throw new Exception("unexpected outcome at seed "+k);
     orders[k-first]=g.trades;
     if(g.auction==3)pass++;
     bool won=g.wins[0]>=0&&g.wins.Distinct().Count()==1;
     if(won)sweep++;
     log.WriteLine(string.Join(",",n,mode,g.Goal,k,g.trades,g.turn,g.auction,won));
    }
    Console.WriteLine("n={0} mode={1} target={2} orders={3}..{4} mean={5} pass={6}/{7} sweep={8}",
     n,mode,Guild.Target(n,strict),orders.Min(),orders.Max(),orders.Average(),pass,runs,sweep);
   }
  }
 }
}

