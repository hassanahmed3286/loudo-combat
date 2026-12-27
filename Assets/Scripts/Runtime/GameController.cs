using System;
using System.Collections;
using System.Collections.Generic;
using LudoCombat.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LudoCombat
{
    public sealed class GameController : MonoBehaviour
    {
        public Camera GameCamera { get; private set; }
        public GameHud Hud { get; private set; }
        public bool Busy { get; private set; }
        public LudoRules Rules { get; private set; }
        public BoardView Board { get; private set; }
        public bool PassAndPlay { get; private set; }
        private CombatDirector combat;
        private AudioSource audioSource;
        private bool started,awaitingWeapon,sound=true;
        private Pawn selected;
        private readonly System.Random random=new System.Random();
        private float botTime;
        private readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();

        private void Awake()
        {
            Application.targetFrameRate=60;
            QualitySettings.antiAliasing=4;QualitySettings.shadowDistance=50;
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.61f,.67f,.76f);RenderSettings.fog=false;
            var background=new GameObject("Background camera",typeof(Camera)).GetComponent<Camera>();
            background.clearFlags=CameraClearFlags.SolidColor;background.backgroundColor=BoardView.Hex("0D1725");background.cullingMask=0;background.depth=-2;
            var cameraObject=new GameObject("Arena camera",typeof(Camera),typeof(AudioListener));
            cameraObject.tag="MainCamera";GameCamera=cameraObject.GetComponent<Camera>();
            GameCamera.clearFlags=CameraClearFlags.SolidColor;GameCamera.backgroundColor=BoardView.Hex("0D1725");
            GameCamera.depth=0;
            GameCamera.orthographic=true;GameCamera.orthographicSize=5.25f;
            GameCamera.transform.position=new Vector3(0,14,-10);GameCamera.transform.LookAt(new Vector3(0,0,0));
            GameCamera.nearClipPlane=.1f;GameCamera.farClipPlane=100;
            var lightObj=new GameObject("Warm softbox",typeof(Light));
            var light=lightObj.GetComponent<Light>();light.type=LightType.Directional;light.intensity=1.15f;light.color=new Color(1,.93f,.82f);light.shadows=LightShadows.Soft;
            lightObj.transform.rotation=Quaternion.Euler(50,-30,0);
            var fillObj=new GameObject("Cool rim",typeof(Light));var fill=fillObj.GetComponent<Light>();fill.type=LightType.Directional;fill.intensity=.45f;fill.color=new Color(.63f,.80f,1);fillObj.transform.rotation=Quaternion.Euler(25,160,0);
            if(!FindFirstObjectByType<EventSystem>())new GameObject("Input",typeof(EventSystem),typeof(StandaloneInputModule));
            audioSource=gameObject.AddComponent<AudioSource>();audioSource.playOnAwake=false;
            foreach(string name in new[]{"Roll","Hop","Impact","Blaster","Home"})clips[name]=Resources.Load<AudioClip>("Audio/"+name);
            sound=PlayerPrefs.GetInt("Sound",1)==1;
            Rules=new LudoRules();
            Board=new GameObject("Board").AddComponent<BoardView>();Board.Create(Rules);
            Hud=new GameObject("HUD").AddComponent<GameHud>();Hud.Create(this);Hud.SoundLabel(sound);
            combat=gameObject.AddComponent<CombatDirector>();combat.Initialize(Board,this);
            Refresh();
            var args=Environment.GetCommandLineArgs();
            if(Array.IndexOf(args,"--smoke-test")>=0)StartCoroutine(SmokeTest());
        }

        private void Update()
        {
            UpdateViewport();
            if(!started||Busy||awaitingWeapon||Hud.IsModal)return;
            if(Rules.Phase==TurnPhase.Won)return;
            bool human=PassAndPlay||Rules.CurrentPlayer==0;
            if(!human)
            {
                botTime-=Time.deltaTime;
                if(botTime<=0)
                {
                    botTime=.8f;
                    if(Rules.Phase==TurnPhase.Roll)Roll();
                    else if(Rules.Phase==TurnPhase.SelectPawn)ChoosePawn(Rules.ChooseBotMove(random));
                }
                return;
            }
            if(Input.GetKeyDown(KeyCode.Space)&&Rules.Phase==TurnPhase.Roll)Roll();
            if(Rules.Phase==TurnPhase.SelectPawn)
            {
                for(int i=0;i<4;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))ChoosePawn(Rules.Pawns[Rules.CurrentPlayer*4+i]);
                if(Input.GetMouseButtonDown(0)&&!EventSystem.current.IsPointerOverGameObject())
                {
                    var ray=GameCamera.ScreenPointToRay(Input.mousePosition);
                    if(Physics.Raycast(ray,out RaycastHit hit,100))
                    {
                        var view=hit.collider.GetComponent<PawnView>();if(view)ChoosePawn(view.Pawn);
                    }
                }
            }
            foreach(var view in Board.Pawns)if(view.Highlight.gameObject.activeSelf)
            {
                float pulse=1+Mathf.Sin(Time.time*5)*.09f;
                view.Highlight.localScale=new Vector3(.60f*pulse,.018f,.60f*pulse);
            }
        }

        private void UpdateViewport()
        {
            float scale=Mathf.Min(Screen.width/1600f,Screen.height/1000f);
            float x=(Screen.width-1600*scale)/2,y=(Screen.height-1000*scale)/2;
            GameCamera.rect=new Rect((x+40*scale)/Screen.width,(y+120*scale)/Screen.height,1030*scale/Screen.width,710*scale/Screen.height);
        }

        public void NewGame(bool local)
        {
            if(Busy)return;
            PassAndPlay=local;Rules=new LudoRules();
            for(int i=0;i<Board.Pawns.Count;i++)Board.Pawns[i].Pawn=Rules.Pawns[i];
            started=true;awaitingWeapon=false;selected=null;botTime=.8f;
            Hud.HideMenu();Hud.ShowWeapons(false);Refresh();
        }
        public void PauseForMenu() { if(!Busy)started=false; }
        public void ToggleSound(){sound=!sound;PlayerPrefs.SetInt("Sound",sound?1:0);Hud.SoundLabel(sound);}
        public void PlaySound(string name){if(sound&&clips.TryGetValue(name,out var clip)&&clip)audioSource.PlayOneShot(clip,.55f);}
        public void Roll(){if(!started||Busy||awaitingWeapon||Hud.IsModal||Rules.Phase!=TurnPhase.Roll)return;StartCoroutine(RollRoutine());}
        private IEnumerator RollRoutine()
        {
            Busy=true;Refresh();PlaySound("Roll");
            for(int i=0;i<10;i++){Hud.Dice(random.Next(1,7));yield return new WaitForSeconds(.045f+i*.004f);}
            Rules.Roll(random.Next(1,7));Busy=false;botTime=.8f;Refresh();
        }

        public void ChoosePawn(Pawn pawn)
        {
            if(!started||Busy||awaitingWeapon||!Rules.CanMove(pawn))return;
            selected=pawn;
            if(Rules.CaptureTargets(pawn).Count>0&&(PassAndPlay||Rules.CurrentPlayer==0))
            {
                awaitingWeapon=true;Hud.ShowWeapons(true);Board.Refresh(Rules,false);return;
            }
            StartCoroutine(MoveRoutine(pawn,(Weapon)random.Next(0,4)));
        }
        public void SelectWeapon(Weapon weapon)
        {
            if(!awaitingWeapon||selected==null)return;
            awaitingWeapon=false;Hud.ShowWeapons(false);StartCoroutine(MoveRoutine(selected,weapon));selected=null;
        }

        private IEnumerator MoveRoutine(Pawn pawn,Weapon weapon)
        {
            Busy=true;var view=Board.Find(pawn);var result=Rules.BeginMove(pawn);Refresh(false);
            int first=result.From<0?0:result.From+1;
            view.Model.localScale=view.BaseScale;
            for(int step=first;step<=result.To;step++)
            {
                Vector3 from=view.transform.position,to=BoardView.Position(pawn.Player,pawn.Index,step);
                float time=0;PlaySound("Hop");
                while(time<.16f)
                {
                    time+=Time.deltaTime;float t=Mathf.Clamp01(time/.16f);
                    view.transform.position=Vector3.Lerp(from,to,t)+Vector3.up*Mathf.Sin(t*Mathf.PI)*.25f;
                    Vector3 direction=to-from;direction.y=0;
                    if(direction.sqrMagnitude>.001f)view.Model.rotation=Quaternion.LookRotation(-direction);
                    view.Pose(Mathf.Sin(t*Mathf.PI*2));yield return null;
                }
                view.transform.position=to;
            }
            if(result.Captured.Count>0)
            {
                yield return combat.Play(pawn.Player,result.Captured[0].Player,weapon);
                foreach(var captured in result.Captured)
                {
                    var victim=Board.Find(captured);Vector3 from=victim.transform.position,to=BoardView.BasePosition(captured.Player,captured.Index);
                    for(float t=0;t<1;t+=Time.deltaTime*3){victim.transform.position=Vector3.Lerp(from,to,t)+Vector3.up*Mathf.Sin(t*Mathf.PI)*1.3f;yield return null;}
                }
            }
            if(result.ReachedHome)PlaySound("Home");
            Rules.CompleteMove();Busy=false;botTime=.8f;Refresh();
        }

        private void Refresh(bool reposition=true)
        {
            if(reposition)Board.Refresh(Rules,started&&!Busy&&!awaitingWeapon&&(PassAndPlay||Rules.CurrentPlayer==0));
            else foreach(var view in Board.Pawns)view.Highlight.gameObject.SetActive(false);
            Hud.Refresh(Rules,PassAndPlay,Busy||awaitingWeapon,started);
        }
        public void SkipCombat(){combat.Skip=true;}

        public void StartDemo()
        {
            if(Busy||awaitingWeapon)return;
            NewGame(false);
            // A real legal capture: Crimson progress 8 + roll 3 reaches Jade progress 50.
            Rules.Pawns[0].Progress=8;Rules.Pawns[4].Progress=50;
            Rules.Pawns[1].Progress=19;Rules.Pawns[8].Progress=12;Rules.Pawns[12].Progress=20;
            Rules.Roll(3);Refresh();ChoosePawn(Rules.Pawns[0]);
        }

        private IEnumerator SmokeTest()
        {
            yield return new WaitForSeconds(2);
            if(!Hud.MenuVisible||Hud.WeaponsVisible)throw new Exception("Start menu visibility regression.");
            string captures=System.IO.Path.GetFullPath("Documentation/Screenshots");
            System.IO.Directory.CreateDirectory(captures);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(captures,"menu.png"));
            yield return new WaitForSeconds(.3f);
            foreach(Weapon weapon in Enum.GetValues(typeof(Weapon)))
            {
                StartDemo();
                if(!Hud.WeaponsVisible||Hud.MenuVisible)throw new Exception("Capture selection visibility regression.");
                yield return new WaitForSeconds(.2f);
                if(weapon==Weapon.Sword)ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(captures,"weapon-selection.png"));
                SelectWeapon(weapon);
                yield return new WaitForSeconds(1.5f);
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(captures,"combat-"+weapon.ToString().ToLower()+".png"));
                yield return new WaitUntil(()=>!Busy);
                if(Rules.Pawns[4].Progress!=-1||Rules.Pawns[0].Progress!=11||Rules.Phase!=TurnPhase.Roll)throw new Exception("Capture smoke test failed: "+weapon);
                Debug.Log("SMOKE PASS: "+weapon);
            }
            Debug.Log("SMOKE TEST COMPLETE");
            NewGame(false);
            yield return new WaitForSeconds(.3f);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(captures,"board.png"));
            yield return new WaitForSeconds(.3f);
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"--quit-after-smoke")>=0)Application.Quit();
        }
    }
}
