using System;
using System.Linq;
using System.Collections.Generic;
[Serializable]public class Guild{
 public static string[] Roles={"营造师","行商","庄主","船主","车马行","绫锦匠","酒楼掌柜","夜市牙人","木作匠","驿使"};
 public static string[] Traits={"设计铺子少花 2，分润多 1","买他人铺返 2，店利多 1","置田少花 2，货款多 2","建埠少花 2，运费多 1","乘车免费，其他人乘车得 1","自己经办绢单多得 3","自己经办粮单多得 3","夜间经办订单多得 3","加层少花 2，完工得额外 1 望","夜行免验，长途经办多得 2"};
 public static string[] Zones={"郊野","河埠","虹桥","坊市","宫前"};
 public static string[] Books={"赈粮仓契","内廷绫锦","御街修造"};
 public int count,seed,seq,phase,turn,auction,trades,rounds=12;
 public int[] rank=new int[4]; public int[] role=Init(4,-1),money=Init(4,16),merit=new int[4],pos=Init(4,1),coach=Init(4,2),pass=Init(4,1),orders=new int[4],gain=new int[4],pool,demand,festival;
 public int[] owner=Init(24,-1),maker=Init(24,-1),kind=new int[24],height=new int[24],ask=new int[24],used=new int[24],wins=Init(3,-1),prices=new int[3],result=Init(12,-1),history=new int[12];
 public string news="四方入城，先选一门行当。";
 public string[] ledger=new string[8];
 public int route,travel,moveTo=-1;
 static int[] Init(int n,int x){return Enumerable.Repeat(x,n).ToArray();}
 public Guild(int n,int random,bool strict=false){
 quota=Target(n,strict);
 count=n;seed=random;var r=new Random(seed);pool=Enumerable.Range(0,10).OrderBy(x=>r.Next()).Take(6).ToArray();
 demand=Enumerable.Range(0,12).Select(i=>r.Next(2)).ToArray();festival=Enumerable.Range(0,12).Select(i=>r.Next(4)).ToArray();
 foreach(int i in new[]{0,1,6,12,19}){owner[i]=-2;height[i]=1;kind[i]=i%2;}
 }
 public int Active=>phase==0?seq:phase==1?(turn%count+turn/count)%count:phase==2?(seq-count-count*rounds)%count:0;
 public int Round=>Math.Min(rounds-1,turn/count);
 public bool Night=>phase==1&&Round%2==1;
 // Freeze the table-wide target so saved games and LAN peers share the same goal.
 public int quota;
 public static int Target(int seats,bool strict){
 switch(seats){
 case 2:return strict?16:12;
 case 3:return strict?20:18;
 case 4:return strict?24:22;
 default:throw new ArgumentOutOfRangeException(nameof(seats));
 }}
 // Saves created before the quota rebalance stored a per-seat multiplier.
 public int Goal=>quota==1||quota==4||quota==5?count*quota:quota;
 public int Prestige(int p){int total=0;for(int i=0;i<24;i++)if(owner[i]==p)total+=height[i];return total;}
 public int Score(int p)=>merit[p]+money[p]/3+Prestige(p);
 public string Title(int p)=>p==-2?"官营":p<0?"待售":role[p]<0?("席位 "+(p+1)):Roles[role[p]];
 public string Label(int i)=>height[i]==0?"空地":i<6?(kind[i]==0?"稻庄":"桑园"):i<12?"船行":kind[i]==0?"食店":"绸庄";
 public bool InUse(int i)=>height[i]>0&&owner[i]!=-1&&used[i]<height[i];
 public int Card(int p,int j)=>history[j*4+p];
 public int Value(int p,int j)=>8+Math.Min(4,Card(p,j));
 public bool Gate(int i)=>Night&&((pos[Active]==3)!=(i/6==3))&&role[Active]!=9;
 public int Distance(int i)=>Math.Abs(pos[Active]-i/6);
 public bool Boat(int i)=>Distance(i)>1&&pos[Active]!=3&&i/6!=3;
 public int Fare(int i,int road){
 if(Distance(i)<2)return 0;
 if(road==1&&Boat(i))return 1;
 return role[Active]==4||coach[Active]>0?0:2;
 }
 public int Cost(int op,int i){
 if(op==7)return rank[Active]==0?6:10;int p=role[Active];if(op==2)return ask[i];if(op==3)return p==8?2:4;
 if(op!=1)return 0;
 return i<6?(p==2?2:4):i<12?(p==3?2:4):p==0?1:3;}
 public string Error(int op,int i,int a=0,int b=0,int road=0){
 if(phase==0)return op==0&&pool.Contains(i)&&!role.Contains(i)?"":"此职业不可选";
 if(phase!=1)return "等待竞标";if(op==5)return "";
 if(op==7)return rank[Active]>=2?"行会已满级":Night?"夜间停工，天明再升本":money[Active]<Cost(7,0)?"现钱不足，可先歇脚":"";
 if(i<0||i>=24||op<1||op>4||road<0||road>1)return "请选择地块";
 if((op==1||op==3)&&Night)return "夜间停工，天明再建";
 if(Gate(i)&&pass[Active]==0)return "夜间城门已闭，歇脚补路引";
 if(road==1&&!Boat(i))return "此行不通水路";
 if(op==1&&(height[i]>0||a<0||a>1||i>=12&&b!=3&&b!=6&&b!=9))return "先选空地和挂牌价";
 if(op==2&&(i<12||height[i]==0||owner[i]!=-1))return "未挂牌";
 if(op==3&&(owner[i]!=Active||height[i]>=3))return "仅可加建自家产业，最多三阶";
 if(op==3&&height[i]==2&&rank[Active]==0)return "升到二本后可建第三阶";
 if(op==4){
 if(i<12||!InUse(i))return "门店未开或本时段已满";
 if(a<0||a>=6||!InUse(a)||kind[a]!=kind[i])return "需要有余量的同类货源";
 if(b<6||b>=12||!InUse(b))return "需要有余量的船行";}
 if(money[Active]<Cost(op,i)+Fare(i,road))return "现钱不足，可先歇脚";
 return "";}
 public int[] Payout(int i,int f,int port){
 int[] d=new int[4];int a=owner[f],b=owner[port],c=owner[i],e=maker[i],p=Active;
 if(a>=0)d[a]+=2+(role[a]==2?2:0)+(festival[Round]==0?1:0);
 if(b>=0)d[b]+=2+(role[b]==3?1:0)+(festival[Round]==1?1:0);
 if(c>=0)d[c]+=3+(role[c]==1?1:0)+(festival[Round]==i/6?1:0);
 if(e>=0)d[e]+=role[e]==0?2:1;
 d[p]+=2+rank[p]+(Night?1:0)+(demand[Round]==kind[i]?2:0)+(role[p]==5&&kind[i]==1||role[p]==6&&kind[i]==0||role[p]==7&&Night?3:role[p]==9&&Distance(i)>=2?2:0);
 return d;}
 public int[] Cash(int op,int i,int a=0,int b=0,int road=0){
 int p=Active;int[] d=op==4?Payout(i,a,b):new int[4];
 if(op==7){d[p]=-Cost(7,0);return d;}
 if(op==5){d[p]=3;return d;}
 d[p]-=Cost(op,i)+Fare(i,road);
 if(op==2){d[maker[i]]+=ask[i];if(role[p]==1&&maker[i]!=p)d[p]+=2;}
 if(Distance(i)>1&&road==0){int car=Array.IndexOf(role,4);if(car>=0&&car!=p)d[car]++;}
 if(road==1){int k=Array.FindIndex(owner,6,6,x=>x>=0);if(k>=0)d[owner[k]]++;}
 return d;}
 public void Log(string m){news=m;for(int i=7;i>0;i--)ledger[i]=ledger[i-1];ledger[0]=m;}
 public bool Do(int op,int i,int a=0,int b=0,int road=0){
 if(Error(op,i,a,b,road)!="")return false;
 int p=Active;
 if(phase==0){role[p]=i;seq++;if(seq==count){phase=1;Log("开市  ·  各家本金 16 贯");}return true;}
 gain=Cash(op,i,a,b,road);for(int j=0;j<count;j++)money[j]+=gain[j];
 travel=0;moveTo=-1;
 if(op!=5&&op!=7){
 moveTo=i;
 if(Distance(i)>1){travel=road==1?2:1;if(travel==1&&role[p]!=4&&coach[p]>0)coach[p]--;}
 if(Gate(i))pass[p]--;pos[p]=i/6;}
 string text=Title(p)+"  ";
 if(op==1){
 height[i]=1;kind[i]=a;
 if(i>=12){maker[i]=p;ask[i]=b;merit[p]++;history[8+p]++;}
 else owner[i]=p;
 text+=i>=12?"设计"+Label(i)+"，挂牌"+b+"贯":"置办"+Label(i);}
 if(op==2){owner[i]=p;int q=maker[i];if(q!=p){merit[q]++;merit[p]++;}text+=q==p?"自营"+Label(i):"付 "+ask[i]+" 贯购入"+Title(q)+"的"+Label(i);}
 if(op==3){height[i]++;history[8+p]++;merit[p]+=role[p]==8?3:2;text+=Label(i)+"扩到"+height[i]+"阶";}
 if(op==4){
 used[i]++;used[a]++;used[b]++;trades++;orders[p]++;history[kind[i]*4+p]++;merit[p]++;text+=Label(a)+" → "+Label(b)+" → "+Label(i)+"   成交";
 }
 if(op==7){rank[p]++;merit[p]+=rank[p];text+=rank[p]==1?"升至二本，跑单多 1 贯":"升至三本，跑单多 2 贯";}
 if(op==5){pass[p]++;coach[p]++;text+="歇脚补给，钱 +3";}
 Log(text);seq++;turn++;if(turn%count==0)Array.Clear(used,0,24);
 if(turn==count*rounds){phase=trades>=Goal?2:3;Log(phase==2?"全城供给达标，移步宣德楼":"供给不足，全城失约");}
 return true;}
 public bool Offer(int price,int[] secret){
 if(phase!=2||price<0||price>money[Active])return false;
 secret[Active]=price;seq++;
 if(Active==0){
 int best=-1;
 for(int k=0;k<count;k++){
 result[auction*4+k]=secret[k];
 if(secret[k]>0&&(best<0||secret[k]>secret[best]||secret[k]==secret[best]&&Card(k,auction)>Card(best,auction)))best=k;}
 wins[auction]=best;string text=Books[auction];
 if(best>=0){prices[auction]=secret[best];money[best]-=secret[best];merit[best]+=Value(best,auction);text+="  "+Title(best)+"以"+secret[best]+"贯得标";}
 else text+="  流标";
 Log(text);auction++;if(auction==3)phase=3;
 for(int k=0;k<4;k++)secret[k]=-1;}
 return true;}
 public int[] Bot(){
 int p=Active;var r=new Random(seed+seq*271);
 if(phase==0)return new[]{0,pool.First(x=>!role.Contains(x)),0,0,0};
 if(phase==2)return new[]{6,Math.Min(money[p],Math.Max(0,Value(p,auction)*2-9+r.Next(-3,5))),0,0,0};
 double best=1.8;int[] act={5,0,0,0,0};
 for(int i=0;i<24;i++){
 int op=height[i]==0?1:owner[i]==-1?2:3;
 int a=r.Next(2),b=3+r.Next(2)*3;
 if(Error(op,i,a,b)==""){
 double v=op==1?(i<6?(role[p]==2?11:6):i<12?(role[p]==3?11:6):role[p]==0?11:6):op==2?(role[p]==1?12:7):role[p]==8?8:4;
 v+=r.NextDouble()*3-Round*.43;
 if(op==1&&i>=12&&maker.Count(x=>x==p)>1)v-=4;
 if(owner.Count(x=>x==p)>=3&&op!=3)v-=3;
 if(v>best){best=v;act=new[]{op,i,a,b,0};}}
 if(i<12||!InUse(i))continue;
 for(int j=0;j<6;j++)for(int k=6;k<12;k++)if(Error(4,i,j,k)==""){
 int[] d=Cash(4,i,j,k);double v=d[p]+1.5+r.NextDouble()*1.2+(Night?2:0)+(trades<Goal&&Round>=8?5:0);
 if(v>best){best=v;act=new[]{4,i,j,k,0};}}
 }
 if(rounds>=10&&Round>=2&&Round<=6&&Error(7,0)==""&&money[p]>=Cost(7,0)+6&&(rank[p]==0?orders[p]>=1:orders[p]>=3)&&best<9&&((p+seed+Round/2)%3!=0))return new[]{7,0,0,0,0};
 return act;}
}

