using UnityEngine;
public partial class River{
 const string slot="Guild.save.1";
 bool hasSave,songOn=true,cuesOn=true;
 AudioSource music,cues;
 AudioClip[] bells=new AudioClip[4];
 void SoundStart(){
 hasSave=PlayerPrefs.HasKey(slot);
 songOn=PlayerPrefs.GetInt("song",1)!=0;cuesOn=PlayerPrefs.GetInt("cues",1)!=0;
 cam.gameObject.AddComponent<AudioListener>();
 if(bench||movie||testRole!=""||output!="")return;
 music=cam.gameObject.AddComponent<AudioSource>();
 music.loop=true;music.clip=Resources.Load<AudioClip>("Quay");
 music.volume=songOn?.26f:0;if(music.clip)music.Play();
 cues=cam.gameObject.AddComponent<AudioSource>();cues.volume=.2f;
 for(int j=0;j<4;j++){
 int hz=new[]{659,494,740,988}[j];
 var data=new float[14336];
 for(int k=0;k<data.Length;k++){
 float t=k/22050f,p=t*Mathf.PI*2*hz;
 data[k]=(.65f*Mathf.Sin(p)+.22f*Mathf.Sin(2.008f*p)+.09f*Mathf.Sin(3.013f*p))*Mathf.Min(1,t*154)*Mathf.Exp(-t*8);}
 bells[j]=AudioClip.Create("磬"+j,data.Length,1,22050,false);bells[j].SetData(data,0);}}
 void Chime(int phase,int round){
 if(!cues||!cuesOn||!Application.isFocused)return;
 if(phase!=state.phase)cues.PlayOneShot(bells[3]);
 else if(round!=state.Round)cues.PlayOneShot(bells[state.Night?1:2]);
 else if(Local)cues.PlayOneShot(bells[0],.54f);}
 [System.Serializable]class LocalSave{public int ai,place,lot;public Guild game;}
 string SaveString(){return JsonUtility.ToJson(new LocalSave{ai=aiSeat,place=zone,lot=selected,game=state});}
 void SaveGame(){PlayerPrefs.SetString(slot,SaveString());PlayerPrefs.Save();hasSave=true;}
 void LoadGame(){try{Restore(PlayerPrefs.GetString(slot));Notify("已恢复本地进度");}catch{Leave();Notify("此存档无法读取");}}
 void Restore(string str){
 var data=JsonUtility.FromJson<LocalSave>(str);
 if(data.game.phase!=1||data.game.count<2||data.game.count>4||data.place<0||data.place>4)throw new System.Exception();
 state=data.game;if(state.rank==null||state.rank.Length!=4)state.rank=new int[4];aiSeat=data.ai;lesson=false;mode=1;bid=0;veil=summary=confirm=guide=walk=false;showUI=true;
 for(int i=0;i<4;i++)secret[i]=-1;
 Sync();Zone(data.place);if(data.lot>=0&&data.lot<24)Select(data.lot);
 SetNight(state.Night);autoAt=Time.unscaledTime+1.2f;}
}
