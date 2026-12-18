using System;
using System.Linq;
using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using TMPro;

[BepInPlugin("lunor.pulse.menu","Pulse","3.1.0")]
public class Pulse : BaseUnityPlugin
{
    static readonly string[][] Catalog = new string[] {
"Best Mates|BestMates|bestmates|1",
"Billy Bounce|BillyBounce|billybounce|1",
"Boogie Down|BoogieDownLoop|boogiedown|1",
"Celebrate Me|Celebrate Me|IP_Emote_Cottontail_Loop|1",
"Cupid|cupid|cupid|1",
"Dance Moves|Dance Moves|default|0",
"Disco Fever|DiscoFever|discofever|1",
"Electro Shuffle|ElectroShuffle|electroshuffle|1",
"Electro Swing|ElectroSwing|swing|1",
"Empty Out Your Pockets|Empty Out Your PocketsLoop|eoyp|1",
"Entranced|Entranced|entranced|1",
"Floss|Emote_FlossDance_CMM|floss|1",
"Freestylin'|Freestylin'|freestylin|1",
"Fresh|Emote_Fresh|fresh|1",
"Gangnam Style|gangnam|gangnam|1",
"Get Griddy|Get Griddy|Emote_Griddles_Music_Loop_01|1",
"Go Mufasa|Go Mufasa|Emote_Sandwich_Bop_Loop|1",
"Heel Click Breakdown|HEEL|heelclickbreakdown|1",
"Hula|HULA|emote_hula_01|1",
"Hype|Hype|hype|1",
"Infinite Dab|InfinidabLoop|infinitedab|1",
"Jabba Switchway|Jabba Switchway Loop|Emote_January_Bop_Loop|1",
"Jake|Jake|jake|1",
"Jubi Slide|jubislide|Emote_GoodbyeUpbeat_Loop|1",
"Laugh It Up|LaughItUp|Emote_Laugh_01|0",
"Lucid Dreams|Lucid DreamsLoop|Emote_KelpLinen_Music_Loop|1",
"Macarena|Macarena|Emote_Macaroon_Music_Loop_01|1",
"Miku|miku|miku|1",
"Moongazer|moongazer|moongazer|1",
"My World|myworld|Myworld|1",
"Never Gonna|Never Gonna Loop|Emote_NeverGonna_Loop_01|1",
"Night Out|Night Out|nightout|1",
"Orange Justice|OrangeJustice|oj|1",
"Out West|outwest|outwest|1",
"Party Hips|partyhips|partyhips|1",
"Paws & Claws|Paws&Claws|pawsclaws|1",
"Point and Strut|pointandstrut|pointandstrut|1",
"Pony Up|RideThePony|ponyup|1",
"Popular Vibe|Popular Vibe|Emote_SpeedDial_Loop|1",
"Pull Up|Pull Up|Gas_Station_Loop|1",
"Pumpernickel|pumpernickel2|Athena_Emotes_Music_PumpDance|1",
"Real Slim Shady|realslimshady|slim|1",
"Reanimated|Reanimated|reanimated|1",
"Ride the Pony|RideThePony|ridethepony|1",
"Rollie|Rollie|Emote_Twist_Daytona_Music_Loop_01|1",
"Running Man|RunningMan|Athena_Emote_Music_RunningMan|1",
"Say So|Say So|Emote_HotPink_Loop_258|1",
"Scenario|Scenario|scenario|1",
"Snoop Walk|SnoopWalk|snoopwalk|1",
"Switch Step|SwitchStep|switchstep|1",
"Take It Slow|Takeitslow|takeitslow|1",
"Take the L|TakeTheL|takethel|1",
"The Renegade|The Renegade|Emote_Just_Home_Music_Loop|1",
"The Robot|Emote_RobotDance|therobot|1",
"What You Want|WhatYouWant|whatyouwant|1",
"Windmill Floss|WindmillFloss|whirlfloss|1",
"Zany|Zany|zany|1",
"All I Want Is You|alliwantisyou|C|0",
"Griddy|griddy|C|0",
"Lucid Dreams|luciddreams|C|0",
"Empty Out Your Pockets|emptyoutyourpockets|C|0",
"Scenario|scenario|C|0",
"Caffeinated|caffeinated|C|0",
"Miss The Rage|misstherage|C|0",
"Tek It|tekit|C|0",
"California Gurls|californiagurls|C|0",
"Miku Miku Beam|mikumikubeam|C|0",
"Miku Live|mikulive|C|0",
"Vegetable Juice|vegetablejuice|C|0",
"Caramelldansen|caramelldansen|C|0",
"Social Credit|socialcredit|C|0",
"Gangnam Style|gangnamstyle|C|0",
"Never Gonna|nevergonna|C|0",
"Feel Like God|feellikegod|C|0",
"Macarena|macarena|C|0",
"Cupids Arrow|cupidsarrow|C|0",
"Paws And Claws|pawsandclaws|C|0",
"Jabba Switch Way|jabbaswitchway|C|0",
"Renegade|renegade|C|0",
"Evil Plan|evilplan|C|0",
"Smooth Moves|smoothmoves|C|0",
"Rat Dance|ratdance|C|0",
"Internet Yamero|internetyamero|C|0",
"Its Dynamite|itsdynamite|C|0",
"My World|myworld|C|0",
"Last Forever|lastforever|C|0",
"Savage|savage|C|0",
"Say So|sayso|C|0",
"Rollie|rollie|C|0",
"Out West|outwest|C|0",
"Toosie Slide|toosieslide|C|0",
"Marsh Walk|marshwalk|C|0",
"Boogie Bomb|boogiebomb|C|0",
"Popular Vibe|popularvibe|C|0",
"Best Mates|bestmates|C|0",
"Take The L|takethel|C|0",
"Orange Justice|orangejustice|C|0",
"Electro Swing|electroswing|C|0",
"Fresh|fresh|C|0",
"Crabby|crabby|C|0",
"Boogie Down|boogiedown|C|0",
"Zany|zany|C|0",
"Flapper|flapper|C|0",
"Electro Shuffle|electroshuffle|C|0",
"Dance Moves|dancemoves|C|0",
"Break Neck|breakneck|C|0",
"Breakin|breakin|C|0",
"Crack Down|crackdown|C|0",
"Groove Jam|groovejam|C|0",
"Robot|robot|C|0",
"Disco Fever|discofever|C|0",
"Boneless|boneless|C|0",
"Back Stroke|backstroke|C|0",
"Clean Groove|cleangroove|C|0",
"Blinding Lights|blindinglights|C|0",
"Distraction|distraction|C|0",
"Chicken Wing|chickenwing|C|0",
"Break Down|breakdown|C|0",
"Poki|poki|C|0",
"Pull Up|pullup|C|0",
"JumpStyle|jumpstyle|C|0",
"Billy Bounce|billybounce|C|0",
"Star Power|starpower|C|0",
"Floss|floss|C|0",
"Day Dream|daydream|C|0",
    }.Select(row => row.Split('|')).ToArray();


    const int Size = 8;
    int index, hover=-1;
    bool shown, held, pressed, tilted, vr;
    GameObject panel;
    RectTransform board, dot;
    readonly Image[] tiles = new Image[15];
    readonly TextMeshProUGUI[] labels = new TextMeshProUGUI[15];
    Action<string,string,float,bool> play;
    System.Reflection.FieldInfo timer;
    BepInEx.Configuration.ConfigEntry<bool> ghost;
    BepInEx.Configuration.ConfigEntry<int> tint, opacity, width;
    readonly string[] colors={"63FFD0","BCA1FF","FF87AB","76D9FF"};
    readonly string[] names={"MINT","LILAC","ROSE","ICE"};
    Material haze;
    Material[] original;
    SkinnedMeshRenderer skin;
    string status="";
    Color Ink(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }
    void Awake()
    {
        ghost=Config.Bind("Style","Ghost",true);
        tint=Config.Bind("Style","Color",0,"0 mint, 1 lilac, 2 rose, 3 ice");
        opacity=Config.Bind("Style","Opacity",48);
        width=Config.Bind("Style","WidthMM",360);
    }
    int Tone => Mathf.Clamp(tint.Value,0,3);
    MonoBehaviour colossal;
    System.Reflection.FieldInfo active;
    bool ColPlaying => colossal && active!=null && (bool)active.GetValue(null);
    bool Busy => ColPlaying || (timer!=null && (float)timer.GetValue(null)>Time.time);
    void Locate()
    {
        if(colossal) return;
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Colossal.Plugin")).FirstOrDefault(t=>t!=null);
        if(type==null) return;
        colossal=UnityEngine.Object.FindFirstObjectByType(type) as MonoBehaviour;
        active=type.GetField("emoting");
    }
    bool wrist=true,started,lastY,lastA;
    float readyAt;
    Camera HeadCam => GorillaTagger.Instance && GorillaTagger.Instance.mainCamera ? GorillaTagger.Instance.mainCamera.GetComponent<Camera>() : Camera.main;
    Image Box(string title,Transform parent,float x,float y,float w,float h)
    {
        var obj=new GameObject(title,typeof(RectTransform),typeof(Image));
        var img=obj.GetComponent<Image>();
        img.rectTransform.SetParent(parent,false);
        img.rectTransform.sizeDelta=new Vector2(w,h);
        img.rectTransform.anchoredPosition=new Vector2(x,y);
        img.raycastTarget=false;
        return img;
    }
    void Tile(int i,float x,float y,float w,float h,int font)
    {
        tiles[i]=Box("Slot "+i,board,x,y,w,h);
        var l=labels[i]=new GameObject("Text",typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        l.rectTransform.SetParent(tiles[i].transform,false);
        l.rectTransform.sizeDelta=new Vector2(w-18,h-4);
        l.alignment=i<8 || i==13 ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
        l.enableAutoSizing=true;
        l.fontSizeMin=13; l.fontSizeMax=font;
        l.textWrappingMode=TextWrappingModes.NoWrap;
        l.raycastTarget=false;
    }
    void Build()
    {
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("FortniteEmoteWheel.Plugin")).FirstOrDefault(t=>t!=null);
        timer=type?.GetField("emoteTime");
        var method=type?.GetMethod("Emote",new[]{typeof(string),typeof(string),typeof(float),typeof(bool)});
        if(method!=null && method.IsStatic && timer!=null)
            play=(Action<string,string,float,bool>)method.CreateDelegate(typeof(Action<string,string,float,bool>));
        Locate(); vr=XRSettings.isDeviceActive || InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid;
        panel=new GameObject("Pulse Console",typeof(RectTransform),typeof(Canvas));
        var canvas=panel.GetComponent<Canvas>();
        canvas.renderMode=vr?RenderMode.WorldSpace:RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=30000;
        var bg=Box("Deck",panel.transform,0,0,720,502);
        bg.color=Ink("0A101C");
        board=bg.rectTransform;
        for(int i=0;i<8;i++) Tile(i,i%2==0?-174:174,124-66*(i/2),338,58,25);
        Tile(8,-306,-142,74,54,26);
        Tile(9,-221,-142,74,54,26);
        Tile(10,-86,-142,178,54,21);
        Tile(11,91,-142,158,54,21);
        Tile(12,261,-142,164,54,21);
        Tile(13,-38,204,610,64,30);
        Tile(14,309,204,68,54,26);
        footer=new GameObject("Status",typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        footer.rectTransform.SetParent(board,false);
        footer.rectTransform.sizeDelta=new Vector2(686,62);
        footer.rectTransform.anchoredPosition=new Vector2(0,-210);
        footer.fontSize=18; footer.alignment=TextAlignmentOptions.Center;
        dot=Box("Pointer",board,0,0,10,10).rectTransform;
        Paint();
    }
    TextMeshProUGUI footer;
    void Paint()
    {
        int start=index/Size*Size;
        string accent=colors[Tone];
        for(int i=0;i<15;i++)
        {
            bool hot=hover==i || (hover<0 && i==index%Size);
            if(i<8 && start+i>=Catalog.Length){tiles[i].gameObject.SetActive(false);continue;}
            tiles[i].gameObject.SetActive(true);
            tiles[i].color=Ink(i==13?"0A101C":hot?accent:i<8?"19263A":"26334A");
            labels[i].color=Ink(hot?"081522":i==12?"FF9BA5":"F1F5FF");
            if(i<8) labels[i].text=$"<size=16>{(Catalog[start+i][2]=="C"?"C":"F")}{start+i+1:00}</size>   {Catalog[start+i][0]}";
        }
        labels[8].text="<"; labels[9].text=">";
        labels[10].text=ghost.Value?"GHOST  ON":"GHOST  OFF";
        labels[11].text=names[Tone];
        labels[12].text="STOP";
        labels[13].text=$"<b><color=#{accent}>PULSE</color></b>   <size=18> /   {(vr?(wrist && anchored?"WRIST":"HEAD"):"DESKTOP")}      {index/Size+1:00} OF {(Catalog.Length+Size-1)/Size:00}     +     {Catalog.Length} TRACKS</size>";
        labels[14].text="X";
        footer.text=(status!=""?status:play==null && !colossal?"Browse only   /   F = FortniteEmoteWheel    C = Colossal Emotes":"F = Fortnite    C = Colossal    /    Music may enter voice chat")
            +"\n<color=#97AACA>"+(vr?"X menu    /    Y wrist    /    Aim + A    /    Stick to browse":"Click a track   /   Arrows to browse   /   F7 to close")+"</color>";
    }
    void Restore()
    {
        if(skin && skin.sharedMaterial==haze) skin.sharedMaterials=original;
        skin=null;
        if(haze) Destroy(haze);
        haze=null;
    }
    void Style()
    {
        Restore();
        if(!ghost.Value || !VRRig.LocalRig) return;
        var shader=Shader.Find("Sprites/Default");
        if(!shader) {status="Ghost shader unavailable";return;}
        skin=VRRig.LocalRig.mainSkin;
        if(!skin) return;
        original=skin.sharedMaterials;
        var c=Ink(colors[Tone]); c.a=Mathf.Clamp(opacity.Value,15,95)/100f;
        haze=new Material(shader){color=c};
        skin.sharedMaterials=Enumerable.Repeat(haze,original.Length).ToArray();
    }
    void Select(int id)
    {
        if(id==14){Visible(false);return;}
        if(id==8 || id==9)
        {
            int pages=(Catalog.Length+Size-1)/Size;
            index=((index/Size+pages+(id==8?-1:1))%pages)*Size;
            hover=-1;
        }
        else if(id==10 || id==11)
        {
            if(id==10) ghost.Value=!ghost.Value;
            else tint.Value=(Tone+1)%4;
            if(Busy) Style();
        }
        else if(id==12)
        {
            if(ColPlaying) colossal.GetType().GetMethod("StopEmote").Invoke(colossal,null); else if(Busy) timer.SetValue(null,-9999f);
            Restore(); status="";
        }
        else if(id>=0 && id<8)
        {
            index=index/Size*Size+id;
            if(index>=Catalog.Length){index=Catalog.Length-1;return;}
            if(Busy) status="Stop the current track before switching";
            else if(VRRig.LocalRig)
            {
                var row=Catalog[index];
                try {
                    if(row[2]=="C")
                    {
                        Locate();
                        if(!colossal || active==null){status="Install Colossal Emotes to play this track";Paint();return;}
                        colossal.GetType().GetMethod("Emote",new[]{typeof(string)}).Invoke(colossal,new object[]{row[1]});
                        if(!ColPlaying){status="Colossal player not ready";Paint();return;}
                    }
                    else if(play==null){status="Install FortniteEmoteWheel to play this track";Paint();return;}
                    else play(row[1],row[2],-1f,row[3]=="1");
                    status="Playing   /   "+row[0];
                    Style();
                } catch(Exception e){Logger.LogError(e);status="Playback failed   /   Check BepInEx log";}
            }
        }
        Paint();
    }
    bool wasPlaying;
    CursorLockMode oldLock;
    bool oldVisibility;
    void Visible(bool value)
    {
        if(!vr && value!=shown){
            if(value){oldLock=Cursor.lockState;oldVisibility=Cursor.visible;}
            Cursor.lockState=value?CursorLockMode.None:oldLock;
            Cursor.visible=value || oldVisibility;
        }
        shown=value;
        if(panel) panel.SetActive(value);
    }
    Transform hand;
    VRRig owner;
    bool anchored;
    Transform Wrist()
    {
        var rig=VRRig.LocalRig;
        if(!rig) return null;
        if(owner==rig && hand) return hand;
        owner=rig;
        hand=rig.mainSkin ? rig.mainSkin.bones.FirstOrDefault(t=>t && (t.name=="hand.L" || t.name=="LeftHand")) : null;
        if(!hand) hand=rig.transform.Find("rig/hand.L");
        if(!hand && rig.leftHand.rigTarget) hand=rig.leftHand.rigTarget.transform;
        if(hand) Logger.LogInfo("Local left wrist anchor = "+hand.name);
        return hand;
    }
    bool failed;
    void LateUpdate()
    {
        try { Tick(); }
        catch(Exception e){if(!failed)Logger.LogError(e);failed=true;}
    }
    void Tick()
    {
        bool busy=Busy;
        if(wasPlaying && !busy){Restore();status="";if(panel) Paint();}
        wasPlaying=busy;
        var left=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        var right=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        left.TryGetFeatureValue(CommonUsages.primaryButton,out bool toggle);
        right.TryGetFeatureValue(CommonUsages.triggerButton,out bool trigger);
        left.TryGetFeatureValue(CommonUsages.secondaryButton,out bool y);
        right.TryGetFeatureValue(CommonUsages.primaryButton,out bool a);
        if(ControllerInputPoller.instance){
            toggle |= ControllerInputPoller.instance.leftControllerPrimaryButton;
            y |= ControllerInputPoller.instance.leftControllerSecondaryButton;
            a |= ControllerInputPoller.instance.rightControllerPrimaryButton;
        }
        bool swap=y&&!lastY;
        bool confirm=a&&!lastA;
        lastA=a; lastY=y;
        var keys=UnityInput.Current;
        bool open=toggle&&!held || keys.GetKeyDown(KeyCode.F7);
        bool click=trigger&&!pressed && !colossal;
        if(!started && HeadCam && VRRig.LocalRig){
            if(readyAt==0) readyAt=Time.unscaledTime+2;
            if(Time.unscaledTime>=readyAt) open=true;
        }
        if(swap && !shown) open=true;
        held=toggle; pressed=trigger;
        if(open)
        {
            if(!panel) Build();
            Visible(!shown);
            started=true; Wrist(); Logger.LogInfo($"Pulse shown={shown} VR={vr} tracks={Catalog.Length} camera={HeadCam}");
        }
        if(panel && !vr && XRSettings.isDeviceActive){
            bool reopen=shown;
            Visible(false);
            vr=true;
            panel.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
            panel.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            panel.transform.localScale=Vector3.one;
            Visible(reopen);
            Paint();
        }
        if(!shown || !panel) return;
        if(swap){wrist=!wrist;Paint();}
        Vector2 point=new Vector2(-9999,-9999);
        if(vr)
        {
            var cam=HeadCam;
            if(!cam) return;
            var head=InputDevices.GetDeviceAtXRNode(XRNode.Head);
            bool p=head.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 hp);
            bool q=head.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion hr);
            var anchor=Wrist();
            var rotation=q?cam.transform.rotation*Quaternion.Inverse(hr):Quaternion.identity;
            var origin=cam.transform.position-rotation*hp;
            bool tracked=wrist && anchor;
            if(anchored!=tracked){anchored=tracked;Paint();}
            if(tracked)
            {
                // Follow the rendered avatar even when an emote drives the hand.
                var towardEye=(cam.transform.position-anchor.position).normalized;
                board.position=anchor.position+towardEye*.045f;
                board.rotation=Quaternion.LookRotation(-towardEye,cam.transform.up);
                board.localScale=Vector3.one*Mathf.Clamp(width.Value,160,420)/720000f;
            }
            else
            {
                board.position=cam.transform.TransformPoint(0,-.035f,.86f);
                board.rotation=cam.transform.rotation;
                board.localScale=Vector3.one*.00105f;
            }
            panel.layer=board.gameObject.layer=0;
            if(p && q && right.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 rp) &&
               right.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion rr))
            {
                var ray=new Ray(origin+rotation*rp,rotation*rr*Vector3.forward);
                if(new Plane(board.forward,board.position).Raycast(ray,out float d))
                    point=board.InverseTransformPoint(ray.GetPoint(d));
            }
        }
        else
        {
            board.localScale=Vector3.one*Mathf.Min(1.25f,Screen.width/760f,Screen.height/540f);
            var mouse=UnityEngine.InputSystem.Mouse.current;
            if(mouse!=null)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(board,mouse.position.ReadValue(),null,out point);
                click=mouse.leftButton.wasPressedThisFrame;
            }
        }
        dot.gameObject.SetActive(board.rect.Contains(point));
        dot.anchoredPosition=point;
        int hit=-1;
        for(int i=0;i<tiles.Length;i++)
        {
            var r=tiles[i].rectTransform;
            if(i!=13 && r.gameObject.activeSelf && r.rect.Contains(point-r.anchoredPosition)) hit=i;
        }
        if(hover!=hit){hover=hit;Paint();}
        if((click || confirm) && hit>=0){Select(hit);return;}
        right.TryGetFeatureValue(CommonUsages.primary2DAxis,out Vector2 axis);
        int step=0;
        if(axis.magnitude<.35f) tilted=false;
        if(!tilted && axis.magnitude>.7f){
            tilted=true;
            step=Mathf.Abs(axis.x)>Mathf.Abs(axis.y)?Math.Sign(axis.x)*Size:-Math.Sign(axis.y);
        }
        if(keys.GetKeyDown(KeyCode.LeftArrow)) step=-Size;
        if(keys.GetKeyDown(KeyCode.RightArrow)) step=Size;
        if(keys.GetKeyDown(KeyCode.UpArrow)) step=-1;
        if(keys.GetKeyDown(KeyCode.DownArrow)) step=1;
        if(Math.Abs(step)==Size) Select(step<0?8:9);
        else if(step!=0){index=(index+step+Catalog.Length)%Catalog.Length;hover=-1;Paint();}
        if(confirm || keys.GetKeyDown(KeyCode.Return)) Select(index%Size);
    }
    void OnDestroy(){Visible(false);Restore();if(panel)Destroy(panel);}
}



