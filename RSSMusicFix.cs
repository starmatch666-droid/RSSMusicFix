using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using SoundtrackEditor;
using Player = SoundtrackEditor.SoundtrackEditor;
[assembly: System.Reflection.AssemblyVersion("1.1.1.0")]

internal sealed class FlightMusic
{
    double climbStart=double.NaN, startAltitude, lastTime=double.NaN;
    double lastContact=double.NaN;
    string previous;

    public string Select(string body, bool home, bool landed, double altitude,
        double vertical, double speed, bool orbiting, double now, bool eva, double clearance)
    {
        if(now<lastTime) { previous=null; lastContact=double.NaN; }
        lastTime=now;
        // EVA footsteps briefly lose ground contact. Use terrain clearance, not datum altitude.
        if(eva && !orbiting && (body=="Moon" || body=="Mun"))
        {
            if(landed) lastContact=now;
            else if(now-lastContact<=3 ||
                (clearance>=0 && speed<10 && (clearance<=2 ||
                 (previous=="Moon surface" && clearance<=10))))
                landed=true;
        }
        else lastContact=double.NaN;
        bool locked=previous=="Moon landing" ||
            (previous!=null && previous.StartsWith("Earth Reentry "));
        if(!locked || landed || orbiting || vertical<=0) climbStart=double.NaN;
        else
        {
            if(double.IsNaN(climbStart))
            {
                climbStart=now;
                startAltitude=altitude;
            }
            if(now-climbStart>=15 && altitude-startAltitude>=500)
            {
                locked=false;
                climbStart=double.NaN;
            }
        }
        return previous=Choose(body,home,landed,altitude,vertical,speed,orbiting,locked);
    }

    string Choose(string body,bool home,bool landed,double altitude,
        double vertical,double speed,bool orbiting,bool locked)
    {
        if(body=="Moon" || body=="Mun")
        {
            if(landed) return "Moon surface";
            if(!orbiting && (locked || (altitude<20000 && vertical < -1))) return "Moon landing";
            return "Moon space";
        }
        if(!home && body!="Earth" && body!="Kerbin") return null;
        if(landed) return "Earth Surface Silence";
        if(orbiting) return "Earth Space";
        // Advance through reentry cues only on descent. A bounce cannot rewind a cue.
        if(altitude>=5000 && (locked || (altitude<140000 && vertical < -1 && speed>=1800)))
        {
            if(locked && previous=="Earth Reentry Glide") return previous;
            if(locked && previous=="Earth Reentry Peak" && altitude>=30000) return previous;
            if(altitude>=70000) return "Earth Reentry High";
            if(altitude>=30000) return "Earth Reentry Peak";
            return "Earth Reentry Glide";
        }
        if(altitude>=140000) return "Earth Space";
        return "Earth Launch & Low Altitude Silence";
    }
}

[KSPAddon(KSPAddon.Startup.Flight,false)]
public sealed class RSSMusicFix : MonoBehaviour
{
    static RSSMusicFix active;
    static bool installed;
    Vessel lastVessel;
    CelestialBody lastBody;
    FlightMusic music=new FlightMusic();
    string lastLog;
    float nextCheck;

    void Start()
    {
        if(!installed)
        {
            new Harmony("local.ksp.rssmusicfix").Patch(
                AccessTools.Method(typeof(Player),"GetValidPlaylists"),
                postfix:new HarmonyMethod(typeof(RSSMusicFix),"Filter"));
            installed=true;
        }
        active=this;
    }

    void OnDestroy(){ if(active==this) active=null; }

    Playlist Wanted(Player player)
    {
        Vessel v=FlightGlobals.ActiveVessel;
        if(!HighLogic.LoadedSceneIsFlight || !FlightGlobals.ready || !v || !v.mainBody ||
           !Player.InitialLoadingComplete || player.Playlists==null) return null;
        if(lastVessel!=v || lastBody!=v.mainBody || v.situation==Vessel.Situations.PRELAUNCH)
        {
            music=new FlightMusic();
            lastVessel=v;
            lastBody=v.mainBody;
        }
        if(v.situation==Vessel.Situations.PRELAUNCH) return null;
        string wanted=music.Select(v.mainBody.name,v.mainBody.isHomeWorld,v.LandedOrSplashed,
            v.altitude,v.verticalSpeed,v.srfSpeed,v.situation==Vessel.Situations.ORBITING,
            Planetarium.GetUniversalTime(),v.isEVA,v.isEVA ? v.radarAltitude : -1);
        if(wanted!=null)
            foreach(Playlist p in player.Playlists)
                if(p.name==wanted && p.enabled && p.tracks.Count>0) return p;
        return null;
    }

    static void Filter(Player __instance, ref List<Playlist> __result)
    {
        if(!active) return;
        Playlist p=active.Wanted(__instance);
        if(p!=null) __result=new List<Playlist>{p};
    }

    void LateUpdate()
    {
        if(Time.realtimeSinceStartup<nextCheck || Time.timeScale==0) return;
        nextCheck=Time.realtimeSinceStartup+.5f;
        Player player=Player.Instance;
        if(!player || !player.Speaker || player.PlaybackPaused) return;
        Playlist p=Wanted(player);
        if(p==null) return;
        // STE does not watch vertical speed or every change of active vessel.
        if(player.CurrentPlaylist!=p || player.ActivePlaylists==null || player.ActivePlaylists.Count!=1)
            player.UpdatePlaylist();
        if(!player.Speaker.isPlaying || !player.Speaker.clip) return;
        string line=lastBody.name+" / "+(player.CurrentPlaylist==null?"?":player.CurrentPlaylist.name)+
            " / "+player.Speaker.clip.name;
        if(line==lastLog) return;
        lastLog=line;
        Debug.Log("[RSSMusicFix] "+line+" altitude="+lastVessel.altitude.ToString("F0")+
            " vertical="+lastVessel.verticalSpeed.ToString("F1"));
    }
}
