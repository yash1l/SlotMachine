using UnityEngine;
namespace SlotMachine.Audio {
/// <summary>Creates short UI tones at runtime so the project needs no external audio assets.</summary>
public class AudioFeedback : MonoBehaviour {
 AudioSource source;
 void Awake(){source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.volume=.22f;}
 public void PlaySpinTick(){PlayTone(480,.045f);}
 public void PlayWin(){PlayTone(880,.12f);Invoke(nameof(PlayHighNote),.13f);}
 void PlayHighNote(){PlayTone(1320,.2f);}
 void PlayTone(float frequency,float duration){int rate=22050;int count=Mathf.CeilToInt(rate*duration);var clip=AudioClip.Create("Slot tone",count,1,rate,false);var samples=new float[count];for(int i=0;i<count;i++){float envelope=1f-i/(float)count;samples[i]=Mathf.Sin(2*Mathf.PI*frequency*i/rate)*envelope*.4f;}clip.SetData(samples,0);source.PlayOneShot(clip);}
}
}
