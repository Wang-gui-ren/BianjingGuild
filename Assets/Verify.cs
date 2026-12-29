using UnityEngine;
using System.IO;
using System.Collections;
public partial class River{
 bool capturing;Material glyph;
 void Begin(Texture tx,Color color,bool picture=false){
 if(!glyph)glyph=new Material(Resources.Load<Shader>("Ink"));
 glyph.SetFloat("_Picture",picture?1:0);glyph.mainTexture=tx;glyph.SetPass(0);GL.Begin(GL.QUADS);GL.Color(color);}
 void Pt(float x,float y,Vector2 uv){GL.TexCoord2(uv.x,uv.y);GL.Vertex3(x,y,0);}
 void InkRect(Rect r,Color c){
 Begin(Texture2D.whiteTexture,c);Pt(r.x,r.y,Vector2.zero);Pt(r.xMax,r.y,Vector2.zero);Pt(r.xMax,r.yMax,Vector2.zero);Pt(r.x,r.yMax,Vector2.zero);GL.End();}
 void InkText(Rect r,string s,int n,Color c,bool middle,bool big){
 Font f=big&&n>=22?brush:font;int size=Mathf.Max(10,Mathf.RoundToInt(n*scale));
 f.RequestCharactersInTexture(s,size,FontStyle.Normal);
 float width=0;CharacterInfo ci;
 foreach(var ch in s)if(f.GetCharacterInfo(ch,out ci,size))width+=ci.advance/scale;
 float x=middle?r.center.x-width*.5f:r.x;float y=Mathf.Round((r.center.y+n*.36f)*scale)/scale;
 Begin(f.material.mainTexture,c);
 foreach(var ch in s){if(!f.GetCharacterInfo(ch,out ci,size))continue;
 float a=Mathf.Round(x*scale)/scale+ci.minX/scale,b=Mathf.Round(x*scale)/scale+ci.maxX/scale,t=y-ci.maxY/scale,u=y-ci.minY/scale;
 Pt(a,t,ci.uvTopLeft);Pt(b,t,ci.uvTopRight);Pt(b,u,ci.uvBottomRight);Pt(a,u,ci.uvBottomLeft);x+=ci.advance/scale;}
 GL.End();}
 string output="";int frame;
 IEnumerator InspectHUD(){
 string where=Arg("-liveproof");
 yield return new WaitForSecondsRealtime(.65f);
 foreach(string key in new[]{"start","local","detail","nightui"}){
 if(key=="local"){Practice();OpenShop();Zone(2);Select(14);}
 if(key=="detail")OpenCard(1);
 if(key=="nightui"){Act(1,14,0,6);Act(2,14);Chain();OpenCard(4);yield return new WaitForSecondsRealtime(1.3f);}
 yield return new WaitForSecondsRealtime(.33f);yield return new WaitForEndOfFrame();
 var pic=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(where,key+".png"),pic.EncodeToPNG());Destroy(pic);}
 Application.Quit();}
 void TestStart(){if(Arg("-liveproof")!=""){StartCoroutine(InspectHUD());return;}testRole=Arg("-checkroom");if(!string.IsNullOrEmpty(testRole)){strictTarget=Arg("-difficulty")=="strict";num=Arg("-seats")=="4"?4:Arg("-seats")=="3"?3:2;StartNet(testRole=="host");} output=Arg("-proof");movie=Arg("-film")!="";if(movie)output=Arg("-film");
 if(output!=""){recordTarget=new RenderTexture(Screen.width,Screen.height,24);recordTarget.Create();cam.targetTexture=recordTarget;
 reader=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);StartCoroutine(movie?Film():Proof());}}
 bool greeted;string testRole="";float quit;void TestTick(){
 if(testRole=="")return;if(Playing&&!greeted){greeted=true;SendGreeting(seat);}
 if(Time.unscaledTime>96){Application.Quit();return;}
 if(mode==1&&state.phase==3){if(quit==0){Debug.Log("LAN-DONE "+JsonUtility.ToJson(state));quit=Time.unscaledTime+1+(seat==0?1:0);}if(Time.unscaledTime>quit)Application.Quit();}}
 RenderTexture recordTarget;Texture2D reader;bool movie;float timeLine;
 void Practice(){num=4;aiSeat=-1;NewGame(241);state.pool=new[]{0,1,2,3,4,5};}
 void OpenShop(){for(int i=0;i<4;i++)Run(new[]{0,i,0,0,0});Zone(2);Select(14);}
 void Chain(){Act(1,2,0);Act(1,7);Zone(2);Select(14);field=2;port=7;until=0;}
 void Fast(){int n=0;while(state.phase==1&&n++<55)Run(state.Bot());veil=false;until=0;}
 void Finish(){while(state.phase==2)Run(state.Bot());}
 void TestCamera(){
 if(!movie)return;
 float t=timeLine;
 if(t<5){cam.transform.position=P(-10+1.71f*t,12-.87f*t,-25+1.17f*t);cam.transform.LookAt(P(1,.27f+t*.4f,-3.36f+.89f*t));}
 if(t>=54){float u=(t-54)/6;cam.fieldOfView=46;cam.transform.position=P(-7+15*u,9+u*4,-23);cam.transform.LookAt(P(0,1,0));}}
  void Read(string n,bool jpg=false){
 var backup=RenderTexture.active;RenderTexture.active=recordTarget;
 if(showUI){capturing=true;GL.PushMatrix();GL.LoadPixelMatrix(0,vw,vh,0);DrawUI();GL.PopMatrix();capturing=false;}
 reader.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);reader.Apply();RenderTexture.active=backup;
 System.IO.File.WriteAllBytes(Path.Combine(output,n+(jpg?".jpg":".png")),jpg?reader.EncodeToJPG(94):reader.EncodeToPNG());}
 IEnumerator Shot(string name){
 yield return new WaitForSecondsRealtime(.4f);yield return new WaitForEndOfFrame();Read(name);}
 IEnumerator Proof(){
 yield return new WaitForSecondsRealtime(.6f);yield return Shot("title");guide=true;yield return Shot("guide");guide=false;showUI=false;yield return Shot("hero");showUI=true;
 Lesson();yield return Shot("lesson");Act(2,14);yield return new WaitForSecondsRealtime(2.8f);yield return Shot("lesson2");
 var snap=SaveString();var orig=JsonUtility.ToJson(state);Restore(snap);
 if(orig!=JsonUtility.ToJson(state)||aiSeat!=1)throw new System.Exception("Restore failed");Debug.Log("RESTORE OK");lesson=true;
 Debug.Log("LESSON "+state.turn+" "+selected+" "+port+" "+field);
 Act(4,14,2,7);aiSeat=-1;Fast();Finish();Debug.Log("LESSON-END "+state.phase+" "+state.trades+" "+state.auction);
 Practice();yield return Shot("draft");OpenShop();Zone(0);Map();yield return Shot("map");Zone(2);Select(14);yield return Shot("hand");chatting=true;yield return Shot("social");chatting=false;
 int checkCount=0;
 for(int k=0;k<4;k++){
 Zone(k);yield return new WaitForEndOfFrame();
 for(int a=k*6;a<k*6+6;a++){
 Vector2 pt=LabelPoint(a);
 if(pt.x<165||pt.x>vw-365||pt.y<148||pt.y>vh-198)throw new System.Exception("Offboard label "+a+" "+pt);
 for(int b=k*6;b<a;b++){
 Vector2 dif=LabelPoint(b)-pt;
 if(Mathf.Abs(dif.x)<124&&Mathf.Abs(dif.y)<34)throw new System.Exception("Labels too close "+a+" "+b);}
 checkCount++;}}
 Debug.Log("LABELS "+checkCount);
 Zone(2);Select(14);OpenCard(1);yield return Shot("plan");Act(1,14,0,6);OpenCard(2);yield return Shot("sale");Act(2,14);Zone(0);OpenCard(1);yield return Shot("farm");Act(1,2,0);Zone(1);OpenCard(1);yield return Shot("port");Act(1,7);Zone(2);Select(14);field=2;port=7;until=0;OpenCard(4);
 yield return new WaitForSecondsRealtime(1);yield return Shot("order");Act(4,14,2,7);summary=true;yield return Shot("book");summary=false;
 while(state.turn<8)Run(state.Bot());until=0;OpenCard(7);yield return new WaitForSecondsRealtime(1);yield return Shot("hq");
 if(!Run(new[]{7,0,0,0,0}))Debug.LogError("UPGRADE FAILED");Debug.Log("HQRANK "+state.rank[2]);
 Fast();bid=12;yield return new WaitForSecondsRealtime(1);yield return Shot("bid");if(state.phase==2)Act(6,12);Finish();yield return Shot("end");Debug.Log("PROOF "+state.trades+" "+state.auction);
 Preview();mode=1;Zone(3);yield return new WaitForSecondsRealtime(1);yield return Shot("city");showUI=false;
 Street();yield return Shot("inside");eye=P(16,2.6f,0);ax=76;ay=-9;yield return Shot("gate");Zone(0);Street();yield return Shot("village");
 Zone(2);Street();eye=P(-9,2,Town.Road(-9));yield return Shot("street");
 walk=false;pitch=24;range=33;yaw=34;focus=P(0,2,0);yield return Shot("bridge");
 pitch=35;range=14;yaw=27;focus=P(24.96f,4.41f,10.22f);yield return Shot("leaves");focus=P(25,4,-10.35f);yaw=29;range=13;yield return Shot("maple");
 range=23;pitch=36;focus=P(0,.1f,-8);yaw=21;yield return Shot("canal");yield return Shot("canal2");
 flow=0;yield return Shot("still");float before=waterT;yield return Shot("still2");if(before!=waterT)Debug.LogError("Flow changed at rest");
 flow=2;yield return Shot("fast");flow=1;Debug.Log("FLOW verified "+(waterT-before));walk=true;eye=P(39,1.77f,5.31f);ax=138;ay=2;yield return Shot("wood");eye=P(24,1.55f,1.46f);ax=78;ay=-2;yield return Shot("wall");walk=false;SetNight(true);yield return new WaitForSecondsRealtime(1.3f);yield return Shot("night");
 Preview();Tour();ChooseTime(1);yield return new WaitForSecondsRealtime(.8f);yield return Shot("dusk");showUI=true;yield return Shot("tour");showUI=false;ChooseTime(2);yield return new WaitForSecondsRealtime(1);
 for(look=0;look<6;look++){showUI=false;yield return Shot("view"+look);}
 Application.Quit();}
 IEnumerator Film(){
 Time.captureFramerate=24;showUI=false;quality=2;ApplyQuality();
 for(frame=0;frame<60*24;frame++){
 timeLine=frame/24f;
 if(frame==120){Practice();showUI=true;}
 if(frame==192){OpenShop();Zone(0);Map();}
 if(frame==264){Zone(2);Select(14);Say(1,2);}
 if(frame==336)OpenCard(1);
 if(frame==408){Act(1,14,0,6);OpenCard(2);}
 if(frame==480){Act(2,14);Zone(0);OpenCard(1);}
 if(frame==552){Act(1,2,0);Zone(1);OpenCard(1);}
 if(frame==624){Act(1,7);Zone(2);Select(14);field=2;port=7;until=0;}
 if(frame==672)OpenCard(4);
 if(frame==768){Act(4,14,2,7);summary=true;}
 if(frame==840){summary=false;while(state.turn<8)Run(state.Bot());until=0;OpenCard(7);}
 if(frame==936){Act(7);summary=true;}
 if(frame==1008){summary=false;Fast();bid=12;}
 if(frame==1152){if(state.phase==2)Act(6,12);Finish();Debug.Log("FINALFILM "+JsonUtility.ToJson(state));}
 if(frame==1296){Preview();showUI=false;}if(frame==1344)SetNight(true);
 yield return new WaitForEndOfFrame();Read(frame.ToString("D4"),true);}
 Debug.Log("MOVIE COMPLETE");Application.Quit();}
}