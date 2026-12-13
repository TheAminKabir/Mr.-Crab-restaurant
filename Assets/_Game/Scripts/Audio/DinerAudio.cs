using UnityEngine;

namespace KrustyRush
{
    public enum Cue { Click, Door, Order, Pick, Fire, Perfect, Good, Normal, Pickup, Delivery, Coin, Angry, Win, Fail, Tick }

    public sealed class DinerAudio : MonoBehaviour
    {
        const int Rate=22050;
        static AudioClip loop;
        static AudioClip[] clips;
        static AudioSource music, sound;
        public static bool Effects { get; set; }=true;
        public static bool Music { get; private set; }=true;

        void Awake()
        {
            if (!loop) Compose();
            music=gameObject.AddComponent<AudioSource>();
            sound=gameObject.AddComponent<AudioSource>();
            music.loop=true;
            music.volume=.38f;
            music.clip=loop;
            if (Music) music.Play();
        }

        public static void Play(Cue cue)
        {
            if(!Effects || !sound || clips==null || !clips[(int)cue]) return;
            sound.PlayOneShot(clips[(int)cue],.68f);
        }

        public static void SetMusic(bool on)
        {
            Music=on;
            if(!music) return;
            if(on) music.Play();
            else music.Stop();
        }

        static AudioClip Clip(string name,float[] samples)
        {
            var clip=AudioClip.Create(name,samples.Length,1,Rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        // A plucked bell voice with a short attack and a quieter two-octave overtone.
        static void Note(float[] data,float start,float length,int midi,float volume)
        {
            int offset=Mathf.RoundToInt(start*Rate);
            float step=2*Mathf.PI*440*Mathf.Pow(2,(midi-69)/12f)/Rate;
            int samples=Mathf.RoundToInt(length*Rate);
            for (int i=0;i<samples;i++)
            {
                float phase=step*i;
                float age=i/(float)samples;
                float fade=(1-age)*(1-age)*Mathf.Min(1,i/80f);
                data[(i+offset)%data.Length]+=volume*fade*(Mathf.Sin(phase)+.17f*Mathf.Sin(phase*4.01f));
            }
        }

        static void Compose()
        {
            int[][] motifs={
                new[]{83},new[]{67,76},new[]{72,76,79},new[]{86},new[]{48,55,60},
                new[]{79,83,86,91},new[]{76,83},new[]{67,72},new[]{72,84},
                new[]{72,76,79,84},new[]{88,95},new[]{59,54,47},
                new[]{60,64,67,72,76,79,84},new[]{64,60,57,52},new[]{74}
            };
            clips=new AudioClip[motifs.Length];
            for(int i=0;i<motifs.Length;i++)
            {
                var notes=motifs[i];
                float spacing=notes.Length>4 ? .105f : .07f;
                var effect=new float[Mathf.CeilToInt((notes.Length+2)*spacing*Rate)];
                for(int n=0;n<notes.Length;n++) Note(effect,n*spacing,spacing*2.7f,notes[n],.31f);
                clips[i]=Clip(((Cue)i).ToString(),effect);
            }

            const float beat=.55f;
            var song=new float[Mathf.RoundToInt(Rate*beat*64)];
            int[] bass={41,43,40,45,38,43,36,36};
            int[] melody={72,76,79,81,79,76,74,72, 71,74,76,79,76,74,71,67,
                          69,72,74,76,79,76,72,69, 67,71,74,76,74,72,67,64};
            for(int bar=0;bar<16;bar++)
            {
                float start=bar*4*beat;
                int root=bass[bar%8];
                Note(song,start,.84f,root,.30f);
                Note(song,start+2*beat,.62f,root+7,.22f);
                for(int i=0;i<4;i++)
                {
                    float t=start+(i+.60f)*beat;
                    Note(song,t,.16f,root+24,.10f);
                    Note(song,t,.15f,root+31,.055f);
                    if ((bar+i)%4!=1)
                        Note(song,start+(i+(i==3?.6f:0))*beat,.49f,melody[(bar*4+i)%32],.20f);
                }
            }
            loop=Clip("Harbor hop",song);
        }
    }
}
