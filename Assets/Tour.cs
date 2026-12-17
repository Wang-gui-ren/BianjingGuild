using UnityEngine;
public partial class River{
 bool tour,cycle;int look=1,lightIndex=0;
 float loopClock,dayTarget;
 string[] views={"田庄远眺","汴河春渡","桥市行人","城门内外","御街灯影","宣德楼"};
 string[] hours={"清昼","暮色","上灯","流转"};
 void Tour(){tour=true;mode=3;look=1;cycle=false;ChooseTime(3);showUI=true;}
 void ChooseTime(int j){lightIndex=j;cycle=j==3;loopClock=0;if(!cycle)dayTarget=j*.5f;}
 void Back(){mode=0;tour=false;showUI=true;SetNight(false);}
 void TourCam(){
 float t=Time.time;float a=Mathf.Sin(t*.18f);
 if(cycle){loopClock+=Time.deltaTime;dayTarget=.5f-.5f*Mathf.Cos(loopClock*.4f);}
 Vector3 spot=P(-3.8f+a*1.32f,8.93f,-20.68f),aim=P(0,1.7f,0);
 cam.fieldOfView=44;
 if(look==0){spot=P(-55+a*1.7f,15,-16);aim=P(-38,1,2);}
 if(look==2){spot=P(-8.6f+a*1.4f,2.36f,0);aim=P(5,3,0);cam.fieldOfView=68;}
 if(look==3){spot=P(14+a*1.5f,4.31f,-.15f);aim=P(30,5.36f,4.1f);cam.fieldOfView=62;}
 if(look==4){spot=P(51.6f+a,2.14f,5);aim=P(78,4.91f,5);cam.fieldOfView=64;}
 if(look==5){spot=P(56+a*2.65f,10,13+a*3.7f);aim=P(78,6,5);cam.fieldOfView=56;}
 cam.transform.position=spot;cam.transform.LookAt(aim);}
 void TourUI(float w,float h){
 Panel(25,22,342,69);Label(45,42,views[look],28,tea,true);Label(225,42,"F1  隐藏界面",16,slate);
 Panel(w-648,22,620,69);
 for(int j=0;j<4;j++)if(Btn(w-636+j*100,34,93,45,hours[j],j==lightIndex))ChooseTime(j);
 if(Btn(w-233,34,90,45,"画质"))settings=true;
 if(Btn(w-137,34,96,45,"返回"))Back();
 float x=w/2-453;Panel(x,h-94,906,70);
 for(int j=0;j<6;j++)if(Btn(x+12+j*148,h-81,141,45,views[j],j==look))look=j;}
}
