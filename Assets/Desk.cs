using System;
using UnityEngine;
using System.Linq;
public partial class River {
 Color jade=Col(0x4f9b87),redInk=Col(0xa74d33),soft=Col(0xe8f1eb);
 void Label(float x,float y,string s,int n=16,Color? c=null,bool big=false){Txt(new Rect(x,y,540,30),s,n,c??paper,false,big);}
 void Mid(float x,float y,float width,string s,int n,Color c,bool big=false){Txt(new Rect(x,y,width,34),s,n,c,true,big);}
 void Rule(float x,float y,float w){Fill(new Rect(x,y,w,1),Col(0xcfdad1));}
 string Row(int i){return Guild.Zones[i/6]+(i%6+1);}
 string Money(int v){return (v>0?"+":"")+v;}
 void DrawUI(){
 if(!ready||!showUI)return;
 if(!capturing){GUI.matrix=Matrix4x4.Scale(P(scale,scale,1));GUI.enabled=!(guide||settings||confirm||summary);}
 float w=vw,h=vh;
 if(tour)TourUI(w,h);else if(mode==0){
 float y=h*.5f-320,x=80;
 Panel(x-30,y,417,640);
 
 if(!hasSave)for(int j=0;j<4;j++)Badge(j,x+215+j*39,y+45,19,j==0);
 Label(x,y+39,"大 宋   /   东 京  商 旅",16,tea);
 if(hasSave&&Btn(x+230,y+30,126,43,"读取存档"))LoadGame();
 Label(x,y+115,"汴京行会",67,charcoal,true);
 Label(x,y+191,"田庄出货，百铺分利。宣德楼前见高下。",16,slate);
 Rule(x,y+237,356);Label(x,y+252,"对局席位",16,tea);
 for(int i=0;i<3;i++)if(Btn(x+115+i*83,y+249,75,39,(i+2)+" 人",num==i+2))num=i+2;
 Label(x,y+306,"全城交货",16,tea);
 for(int i=0;i<2;i++)if(Btn(x+115+i*124,y+305,115,39,(i==0?"常规 ":"严限 ")+Guild.Target(num,i==1)+"单",strictTarget==(i==1)))strictTarget=i==1;
 if(Btn(x,y+377,356,54,"独自入京    /    与电脑对局",true)){aiSeat=0;NewGame();}
 if(Btn(x,y+443,171,50,"同屏轮流")){aiSeat=-1;NewGame();}
 if(Btn(x+183,y+443,173,50,"局域网联机"))mode=2;
 if(Btn(x,y+509,171,45,"玩法速览"))guide=true;
 if(Btn(x+183,y+509,173,45,"影音设置"))settings=true;
 if(Btn(x,y+568,116,44,"入门试局",true))Lesson();
 if(Btn(x+123,y+568,116,44,"昼夜巡游",true))Tour();
 if(Btn(x+246,y+568,110,44,"离开"))Application.Quit();
 Plate(w-337,h-74,303,41,cloud);Mid(w-337,h-71,303,"汴河春渡    ·    六日十二时段",18,paper,true);
 }else if(mode==2)Lobby(w,h);
 else if(state.phase==0)Draft(w,h);
 else if(state.phase>=2)Auction(w,h);
 else if(walk){
 Panel(25,24,335,60);Label(42,39,"行旅    /    "+district[eye.x< -26?0:eye.x<0?1:eye.x<29?2:eye.x<51?3:4],23,tea,true);
 if(Btn(w-192,28,155,46,"返回沙盘"))Zone(zone);
 Panel(w*.5f-352,h-78,704,54);Mid(w*.5f-352,h-68,704,"沿街游览   ·   WASD 行走     右键环视     Shift 快走     Tab 回盘",17,charcoal);}
 else Market(w,h);
 if(!capturing)GUI.enabled=true;
 if(guide||settings||confirm||summary){
 Fill(new Rect(0,0,w,h),Col(0x293f45,.32f));
 if(settings)Options(w,h);
 else if(guide)Help(w,h);
 else if(summary)Book(w,h);
 else{
 bool canSave=link==null&&!lesson&&state.phase==1;
 Panel(w/2-232,h/2-101,464,canSave?280:202);Mid(w/2-200,h/2-61,400,canSave?"离开本局？":"离开本局？本阶段不支持保存",22,tea); 
 if(canSave&&Btn(w/2-197,h/2+84,395,54,hasSave?"覆盖上次存档并返回":"保存进度并返回")){SaveGame();Leave();}
 if(Btn(w/2-197,h/2+15,188,53,"继续",true))confirm=false;
 if(Btn(w/2+10,h/2+15,188,53,canSave?"不保存并返回":"返回主菜单"))Leave();}
 }
 if(Time.unscaledTime<until){Panel(w*.5f-225,142,450,47);Mid(w*.5f-225,149,450,notice,17,charcoal);}
 }
 void Draft(float w,float h){
 float x=w/2-543,y=h*.5f-253;
 Panel(x,y,1086,506);
 Badge(state.Active,x+57,y+53,27,true);Label(x+98,y+38,"入行择业",32,tea,true);
 Label(x+265,y+44,(link!=null?"你是 P"+(seat+1)+"     ":"")+"第 "+(state.Active+1)+" 席   /   "+(Local?"请从本局六种职业里选一位":"等待对方选职"),18,charcoal);
 if(Btn(x+950,y+37,100,43,"退出"))confirm=true;
 for(int i=0;i<6;i++){
 int r=state.pool[i];float a=x+37+i%3*341,b=y+109+i/3*171;
 bool taken=state.role.Contains(r);
 Plate(a,b,326,155,taken?Col(0xefe7dc):soft);Art(icon[i],a+280,b+32,24,taken?slate:tea);
 
 Label(a+19,b+13,Guild.Roles[r],25,taken?slate:tea,true);
 Label(a+19,b+52,Guild.Traits[r],15,slate);
 if(!taken&&Local){if(Btn(a+18,b+95,288,42,"以此身份入城"))Act(0,r);}
 else Label(a+19,b+98,taken?"已入席":"等待",16,slate);}
 Label(x+39,y+459,"每人 16 贯、两张车票、一张路引。所有职业都能置业、经营或替别人跑单。",16,slate);
 }
 void Details(float x,float h){
 int i=selected;var g=state;int p=g.Active;
 Label(x+177,204,"车票 "+g.coach[p]+"   路引 "+g.pass[p],15,slate);Label(x,204,Row(i)+"    "+g.Label(i),23,charcoal,true);
 Label(x,239,g.height[i]==0?"此处可置业   ·   先选定再确认":g.owner[i]==-1?"设计人  "+g.Title(g.maker[i])+"     挂牌 "+g.ask[i]+"贯":"东主  "+g.Title(g.owner[i])+"     余量 "+(g.height[i]-g.used[i])+" / "+g.height[i],16,slate);
 if(job==1&&i<6||job==1&&i>=12){
 for(int j=0;j<2;j++)if(Btn(x+155*j,289,147,42,i<6?(j==0?"稻庄":"桑园"):(j==0?"食店":"绸庄"),good==j))good=j;
 if(i>=12)for(int j=0;j<3;j++)if(Btn(x+103*j,348,96,39,"挂 "+(3+j*3)+"贯",price==3+j*3))price=3+j*3;}
 if(job==1&&i>=6&&i<12){Label(x,291,"开设船行",18,tea);Label(x,337,"别人经此运货，你也能收运费。",16,slate);}
 if(job==2)Label(x,304,g.maker[i]==p?"按挂牌价验资，自营时原款返还。":"铺款归设计人，开业后店利归你。",16,slate);
 if(job==4||job==3){
 if(i>=12){
 if(Btn(x,282,147,39,"接单",job==4))hand=job=4;
 if(Btn(x+154,282,148,39,"加层",job==3))hand=job=3;}
 if(job==4){
 if(Btn(x,332,302,38,field<0?"货源已尽":"货源   "+Row(field)+" · "+g.Title(g.owner[field])+"    换"))field=NextPlace(field,0);
 if(Btn(x,378,302,38,port<0?"运力已尽":"船行   "+Row(port)+" · "+g.Title(g.owner[port])+"    换"))port=NextPlace(port,6);
 }else{
 Label(x,334,"加一阶，时段容量 +1，最高三阶。",16,slate);
 if(i<12&&Btn(x,377,302,39,"去虹桥或坊市点选店铺接单"))Zone(2);}}
 int a=job==4?field:good,b=job==4?port:price;
 if(!g.Boat(i))road=0;
 if(g.Boat(i)){if(Btn(x,432,146,39,"车 · "+g.Fare(i,0)+"贯",road==0))road=0;if(Btn(x+155,432,147,39,"客舟 · 1贯",road==1))road=1;}
 else Label(x,438,(g.Distance(i)<2?"步行免路费":"乘车  "+g.Fare(i,0)+" 贯")+(g.Gate(i)?"     夜过城门  -1 路引":""),16,slate);
 string err=g.Error(job,i,a,b,road);
 Rule(x,489,302);
 if(err==""){
 int[] d=g.Cash(job,i,a,b,road);
 Label(x,500,"本手结算     "+Money(d[p])+" 贯",18,tea);
 for(int j=0;j<g.count;j++){
 float u=x+j%2*153;Label(u,537+j/2*31,g.Title(j)+" "+Money(d[j]),15,slate);}
 string name=job==1?(i<6?"置办田庄":i<12?"开设船行":"设计挂牌"):job==2?"签契开业":job==3?"扩建一阶":"送货成交";
 if(Local&&Btn(x,612,302,48,"确认  ·  "+name,true))Act(job,i,a,b,road);}
 else{Label(x,513,err,16,tea);Label(x,557,job==3?"可转去店铺接单，或选择歇脚。":"换个地块，或先补给再动身。",15,slate);}
 }

 void Book(float w,float h){
 var g=state;float x=w/2-416,y=h/2-306;Panel(x,y,832,612);
 Label(x+36,y+30,"行会账簿",31,tea,true);
 Label(x+278,y+36,"家产分 = 声望 + 现钱每满三贯 + 名下产业总阶数",16,slate);
 for(int j=0;j<g.count;j++){
 Label(x+37,y+98+j*40,"P"+(j+1)+"   "+g.Title(j),18,tea);
 Label(x+211,y+98+j*40,Stage(j)+"    "+g.money[j]+"贯     "+g.merit[j]+"望     "+g.Prestige(j)+"阶       粮 "+g.Card(j,0)+"     绢 "+g.Card(j,1)+"     工 "+g.Card(j,2),16);
 Label(x+714,y+98+j*40,g.Score(j)+" 分",18,tea);}
 Rule(x+37,y+267,758);for(int i=0;i<8;i++)Label(x+37,y+283+i*31,(i==0?"最近   ":"          ")+(g.ledger[i]??""),16,i==0?tea:slate);
 if(Btn(x+36,y+539,759,45,"回到街市",true))summary=false;}
 void Help(float w,float h){
 float x=w/2-440,y=h/2-317;Panel(x,y,880,634);
 Label(x+37,y+32,"六日开市  /  怎么玩",31,tea,true);
 int goal=mode==1?state.Goal:Guild.Target(num,strictTarget);
 Label(x+556,y+41,"本局全城交货目标  "+goal+" 单",19,tea,true);
 string[] lines={
 "每时段每人一手，轮换先手。全图选区 → 点地块 → 选手牌 → 确认。M 回全图。",
 "每人开局一本。白天花 6 贯升二本，解锁三阶，花 10 贯升三本。跑单额外赚 1 或 2 贯。",
 "白天建田、开船行或设计店铺。空铺先挂牌，任何人再花一手签契才开业。",
 "每笔生意要选同类货源、船行与店铺，各用一份余量。余量每次昼夜交替补满。",
 "田主、船主、店主、设计人和跑单人分别赚 2、2、3、1、2 贯。一人可以兼得。",
 "夜市停工，跑单多赚 1 贯，旺货再加 2。兴市给对应区域的田主、船主或店主加 1。",
 "邻区步行，远行用车票，无票付 2 贯，郊野和虹桥之间可搭客舟。夜过城门要路引。",
 "歇脚得 3 贯、一车票、一路引。末夜未达标全员输，达标开三次暗标，仅赢家付钱。",
 "家产分 = 声望 + 每满 3 贯记 1 分 + 自有产业总阶数。最高者获胜，同分共享。",
 "点头像定位同伴，点「招呼」发短句。右键旋转，空格换侧，Tab 入街。F1 隐藏界面，F2 画质。"};
 for(int j=0;j<lines.Length;j++)Label(x+40,y+96+43*j,lines[j],17,j==1||j==9?tea:charcoal);
 if(Btn(x+40,y+548,800,51,"明白了",true))guide=false;}
 void Auction(float w,float h){
 var g=state;float x=w/2-502,y=h-396;int p=g.Active;Panel(x,y,1004,371);
 if(g.phase==2){
 int j=g.auction;
 Label(x+34,y+30,"御前暗标   /   "+Guild.Books[j],30,tea,true);
 Label(x+554,y+34,"第 "+(j+1)+" / 3 契       当值 P"+(p+1)+"  "+g.Title(p),19,charcoal);
 if(Btn(x+872,y+26,98,42,"菜单"))confirm=true;
 if(veil){Mid(x,y+126,1004,"请把屏幕交给第 "+(p+1)+" 席，其他人暂时回避。",21,charcoal);
 if(Btn(x+278,y+224,448,55,"仅当值玩家查看",true))veil=false;return;}
 Label(x+34,y+93,"钱袋  "+g.money[p]+" 贯      "+new[]{"经办粮单","经办绢单","设计与加层"}[j]+"  "+g.Card(p,j)+" 次      得标  +"+g.Value(p,j)+" 望",19,charcoal);
 Label(x+34,y+135,"仅赢家付钱。同价看对应业绩，再看座次。零贯弃标，每留三贯抵一分。",16,slate);
 if(Local){
 Mid(x+34,y+200,192,bid+" 贯",30,tea,true);
 int[] ds={-5,-1,1,5};
 for(int k=0;k<4;k++)if(Btn(x+237+k*95,y+193,86,53,Money(ds[k])))bid=Mathf.Clamp(bid+ds[k],0,g.money[p]);
 if(Btn(x+619,y+193,102,53,"清零"))bid=0;
 if(Btn(x+730,y+193,237,53,bid==0?"弃标":"密封出价",true))Act(6,bid);
 }else Label(x+34,y+199,"等待当值行会封标 …",22,tea);
 Rule(x+34,y+277,934);Label(x+34,y+300,g.news,17,tea);
 if(j>0)Label(x+505,y+300,"上轮报价   "+string.Join("  ",Enumerable.Range(0,g.count).Select(k=>"P"+(k+1)+" · "+g.result[(j-1)*4+k])),16,slate);
 }else{
 bool won=g.trades>=g.Goal;int top=Enumerable.Range(0,g.count).Max(g.Score);
 Label(x+35,y+26,won?"宣德楼前   /   行会结算":"失约  /  全城未达标，众人落败",28,tea,true);
 Label(x+527,y+29,"全城交货   "+g.trades+" / "+g.Goal+" 单",18,charcoal);
 if(Btn(x+804,y+24,163,48,"返回主菜单",true))Leave();
 for(int k=0;k<g.count;k++){bool lead=won&&g.Score(k)==top;float b=y+92+k*42;
 Label(x+35,b,"P"+(k+1)+"   "+g.Title(k),20,lead?tea:charcoal);
 Label(x+245,b,g.merit[k]+" 望     +     "+g.money[k]+" 贯 ÷ 3     +     "+g.Prestige(k)+" 阶",17,slate);
 Label(x+766,b,g.Score(k)+" 分    "+(lead?"魁首":""),20,lead?tea:charcoal);}
 Rule(x+35,y+273,935);
 if(won){for(int k=0;k<3;k++)Label(x+35+k*316,y+301,Guild.Books[k]+"   "+(g.wins[k]<0?"流标":g.Title(g.wins[k])+"  "+g.prices[k]+"贯"),16,slate);}
 else Label(x+35,y+301,"下次优先增设船行，昼夜轮换会补满全部余量。",16,slate);}
 }
}
