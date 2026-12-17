using System;
using System.Linq;
using System.IO;
class Test {
 static void Main(){
 using(var log=new StreamWriter("Tests/results.csv")){
 log.WriteLine("n,quota,seed,orders,turn,auction,sweep");
 for(int n=2;n<=4;n++)for(int quota=4;quota<=5;quota++){
 int[] orders=new int[100];int sweep=0,pass=0;
 for(int k=1;k<=100;k++){
 Guild g=new Guild(n,k);g.quota=quota;int[] bid=new int[4];
 for(int t=0;t<110&&g.phase!=3;t++){
 var b=g.Bot();if(!(b[0]==6?g.Offer(b[1],bid):g.Do(b[0],b[1],b[2],b[3],b[4])))throw new Exception("illegal "+string.Join(",",b));
 }
 if(g.turn!=n*12||g.phase!=3)throw new Exception("unfinished");
 orders[k-1]=g.trades;
 if(g.auction==3)pass++;
 bool won=g.wins[0]>=0&&g.wins.Distinct().Count()==1;
 if(won)sweep++;
 log.WriteLine(string.Join(",",n,quota,k,g.trades,g.turn,g.auction,won));
 }
 Console.WriteLine("n={0} quota={1} orders={2}..{3} mean={4} pass={5} sweep={6}",n,quota,orders.Min(),orders.Max(),orders.Average(),pass,sweep);
 }}}}

