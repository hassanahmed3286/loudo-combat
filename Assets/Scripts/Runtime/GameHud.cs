using System;
using LudoCombat.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LudoCombat
{
    public sealed class GameHud : MonoBehaviour
    {
        private readonly Color ink=BoardView.Hex("0D1725"), panel=BoardView.Hex("152236"), muted=BoardView.Hex("8EA2BA"), white=BoardView.Hex("EFF4F8"), gold=BoardView.Hex("E7C181");
        private Font font;
        private Transform root,sidebar;
        private GameObject menu,weaponPanel,rulesPanel,victoryPanel;
        private Text turnLabel,statusLabel,modeLabel,roundLabel,diceNumber,rollText,captureText,victoryText;
        private readonly Text[] playerLabels=new Text[4],homeLabels=new Text[4];
        private readonly Image[] playerBorders=new Image[4];
        private readonly GameObject[] dicePips=new GameObject[7];
        private Button rollButton,newButton,demoButton,skipButton;
        private GameController game;
        private Sprite roundSprite;
        public bool IsModal { get { return rulesPanel&&rulesPanel.activeSelf; } }
        public bool MenuVisible { get { return menu&&menu.activeSelf; } }
        public bool WeaponsVisible { get { return weaponPanel&&weaponPanel.activeSelf; } }

        public void Create(GameController controller)
        {
            game=controller;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            roundSprite=RoundedSprite();
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,1000);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            var frame=new GameObject("Centered design frame",typeof(RectTransform));frame.transform.SetParent(transform,false);
            var frameRect=frame.GetComponent<RectTransform>();frameRect.anchorMin=frameRect.anchorMax=frameRect.pivot=new Vector2(.5f,.5f);frameRect.sizeDelta=new Vector2(1600,1000);root=frame.transform;
            Label(root,"L U D O",58,35,260,48,34,white,FontStyle.Bold);
            Label(root,"C O M B A T",58,79,320,35,22,gold,FontStyle.Bold);
            Label(root,"THE CLASSIC BOARD.  A NEW BATTLE.",386,57,500,27,14,muted);
            modeLabel=Label(root,"LOCAL ARENA  /  FOUR KINGDOMS",386,83,550,24,12,gold);
            Button(root,"SOUND ON",1270,51,145,43,()=>{game.ToggleSound();},panel,white,13).name="Sound toggle";
            Button(root,"?  RULES",1430,51,120,43,()=>rulesPanel.SetActive(true),panel,white,13);
            Panel(root,"Header rule",58,128,1484,1,BoardView.Hex("2A3B50"),false);
            Label(root,"01  /  THE ARENA",60,151,350,28,13,gold,FontStyle.Bold);
            roundLabel=Label(root,"READY TO PLAY",740,151,300,28,13,muted,FontStyle.Normal,TextAnchor.MiddleRight);
            Panel(root,"Legend",60,900,990,1,BoardView.Hex("2A3B50"),false);
            Label(root,"★  SAFE SQUARE",65,917,240,30,13,gold);
            Label(root,"6  TO DEPLOY",320,917,220,30,13,muted);
            Label(root,"4  PAWNS TO WIN",550,917,250,30,13,muted);
            Label(root,"CLICK A GLOWING PAWN TO MOVE",65,953,700,22,12,muted);
            sidebar=Panel(root,"Command panel",1100,157,442,797,panel).transform;
            Label(sidebar,"YOUR COMMAND",28,24,350,25,12,gold,FontStyle.Bold);
            turnLabel=Label(sidebar,"CRIMSON'S TURN",28,55,390,44,27,white,FontStyle.Bold);
            statusLabel=Label(sidebar,"Roll a six to deploy your first knight.",28,103,385,58,16,muted);
            for(int p=0;p<4;p++)
            {
                var row=Panel(sidebar,"Player "+p,25,174+p*62,392,53,ink);
                playerBorders[p]=Panel(row.transform,"Active marker",0,8,4,37,BoardView.TeamColors[p],false).GetComponent<Image>();
                Panel(row.transform,"Team badge",16,16,18,18,BoardView.TeamColors[p]);
                playerLabels[p]=Label(row.transform,BoardView.TeamNames[p],48,8,225,35,15,white,FontStyle.Bold);
                homeLabels[p]=Label(row.transform,"0 / 4",290,8,83,35,15,muted,FontStyle.Bold,TextAnchor.MiddleRight);
            }
            var dice=Panel(sidebar,"Dice well",25,445,392,122,ink);
            var face=Panel(dice.transform,"Dice face",18,17,88,88,white);
            diceNumber=Label(face.transform,"?",0,0,88,88,54,ink,FontStyle.Bold,TextAnchor.MiddleCenter);
            int[] pipX={20,56,20,38,56,20,56},pipY={20,20,38,38,38,56,56};
            for(int i=0;i<7;i++){dicePips[i]=Panel(face.transform,"Dice pip",pipX[i],pipY[i],12,12,ink);dicePips[i].SetActive(false);}
            Label(dice.transform,"YOUR ROLL",125,21,220,25,12,gold,FontStyle.Bold);
            rollText=Label(dice.transform,"Make your move.",125,51,240,48,18,white);
            rollButton=Button(sidebar,"ROLL THE DICE",25,589,392,64,game.Roll,gold,ink,19);
            captureText=Label(sidebar,"Land on a rival. Choose a weapon.\nMake your capture count.",28,672,385,54,14,muted);
            newButton=Button(sidebar,"NEW GAME",25,741,190,35,ShowMenu,ink,muted,12);
            demoButton=Button(sidebar,"COMBAT DEMO",227,741,190,35,()=>game.StartDemo(),ink,gold,12);
            BuildMenu();BuildWeaponPanel();BuildRules();BuildVictory();
            skipButton=Button(root,"SKIP ANIMATION  ›",770,834,265,48,()=>game.SkipCombat(),panel,gold,14);
            skipButton.gameObject.SetActive(false);
        }

        private void BuildMenu()
        {
            menu=Panel(root,"Start menu",1100,157,442,797,panel);
            Label(menu.transform,"WELCOME TO THE ARENA",30,30,380,30,12,gold,FontStyle.Bold);
            Label(menu.transform,"A little strategy.\nA lot of rivalry.",30,86,382,130,34,white,FontStyle.Bold);
            Label(menu.transform,"The Ludo you know, with knights that\nbattle for every capture. Roll, race,\nand send your rivals packing.",30,245,380,110,19,muted);
            Label(menu.transform,"CHOOSE YOUR TABLE",30,392,380,25,12,gold,FontStyle.Bold);
            Button(menu.transform,"PLAY SOLO     →",30,439,382,70,()=>{menu.SetActive(false);game.NewGame(false);},gold,ink,20);
            Label(menu.transform,"You as Crimson · three tactical bots",38,515,370,30,13,muted);
            Button(menu.transform,"PASS & PLAY     →",30,569,382,64,()=>{menu.SetActive(false);game.NewGame(true);},BoardView.Hex("263951"),white,18);
            Label(menu.transform,"Four players · one screen",38,639,370,30,13,muted);
            Button(menu.transform,"PREVIEW A CAPTURE",30,706,382,48,()=>{menu.SetActive(false);game.StartDemo();},ink,gold,14);
        }

        private void BuildWeaponPanel()
        {
            weaponPanel=Panel(root,"Weapon selection",1100,157,442,797,panel);
            Label(weaponPanel.transform,"CAPTURE INCOMING",30,28,380,26,12,gold,FontStyle.Bold);
            Label(weaponPanel.transform,"Choose your\nfinishing move.",30,78,380,115,31,white,FontStyle.Bold);
            Label(weaponPanel.transform,"The capture is yours. Add some style.",30,211,380,50,16,muted);
            string[] names={"01    SWORD","02    DAGGER","03    BLASTER","04    HAMMER"};
            string[] details={"A sweeping, heroic strike","A swift dash behind your rival","A playful burst of energy","An airborne ground smash"};
            for(int i=0;i<4;i++)
            {
                int chosen=i;
                var button=Button(weaponPanel.transform,names[i],30,292+i*110,382,65,()=>game.SelectWeapon((Weapon)chosen),i==0?gold:BoardView.Hex("263951"),i==0?ink:white,18);
                Label(weaponPanel.transform,details[i],40,359+i*110,365,28,13,muted);
            }
            weaponPanel.SetActive(false);
        }

        private void BuildRules()
        {
            rulesPanel=Panel(root,"Rules overlay",0,0,1600,1000,new Color(.02f,.05f,.09f,.94f),false);
            var card=Panel(rulesPanel.transform,"Rules card",380,135,840,730,panel);
            Label(card.transform,"THE RULES OF THE ARENA",45,35,750,55,29,white,FontStyle.Bold);
            Label(card.transform,
                "01   Roll a six to deploy a pawn from base.\n\n"+
                "02   Move clockwise. Stars and starting squares are safe.\n\n"+
                "03   Land on a rival to capture it. Choose a weapon; the\n        animation sends that pawn back to its base.\n\n"+
                "04   Two allied pawns block rivals on an unsafe square.\n        Rivals cannot land on or pass that blockade.\n\n"+
                "05   A six, capture, or arrival home earns another roll.\n        A third consecutive six forfeits that roll.\n\n"+
                "06   Reach home with an exact roll. Get all four home to win.",
                45,118,750,478,20,muted);
            Button(card.transform,"BACK TO THE ARENA",45,634,750,55,()=>rulesPanel.SetActive(false),gold,ink,17);
            rulesPanel.SetActive(false);
        }

        private void BuildVictory()
        {
            victoryPanel=Panel(root,"Victory overlay",300,290,740,370,panel);
            Label(victoryPanel.transform,"THE ARENA HAS A CHAMPION",30,30,680,30,14,gold,FontStyle.Bold,TextAnchor.MiddleCenter);
            victoryText=Label(victoryPanel.transform,"CRIMSON WINS",30,90,680,80,43,white,FontStyle.Bold,TextAnchor.MiddleCenter);
            Label(victoryPanel.transform,"Four knights home. One kingdom standing tall.",30,183,680,42,18,muted,FontStyle.Normal,TextAnchor.MiddleCenter);
            Button(victoryPanel.transform,"PLAY AGAIN",180,270,380,58,()=>{victoryPanel.SetActive(false);ShowMenu();},gold,ink,19);
            victoryPanel.SetActive(false);
        }

        public void ShowMenu() { if(game.Busy)return;game.PauseForMenu();menu.SetActive(true); }
        public void HideMenu() { menu.SetActive(false);victoryPanel.SetActive(false); }
        public void ShowWeapons(bool value) { weaponPanel.SetActive(value); }
        public void ShowCombat(bool active, string title="")
        {
            skipButton.gameObject.SetActive(active);
            if(active){turnLabel.text=title;statusLabel.text="A battle for the board.";captureText.text="A rival returns to base.\nThe attacker earns another roll.";}
        }
        public void SoundLabel(bool enabled)
        {
            var target=root.Find("Sound toggle");if(target)target.GetComponentInChildren<Text>().text=enabled?"SOUND ON":"SOUND OFF";
        }
        public void Dice(int value)
        {
            diceNumber.text=value==0?"?":"";
            for(int i=0;i<7;i++)
            {
                bool active=value==6&&i!=3||value>=4&&(i==0||i==1||i==5||i==6)||value>=2&&value<=3&&(i==0||i==6)||value%2==1&&i==3;
                dicePips[i].SetActive(active);
            }
        }
        public void SetStatus(string message) { statusLabel.text=message; }
        public void SetControls(bool enabled) { rollButton.interactable=enabled;newButton.interactable=!game.Busy;demoButton.interactable=!game.Busy; }
        public void Refresh(LudoRules rules,bool passAndPlay,bool busy,bool started)
        {
            captureText.text="Land on a rival. Choose a weapon.\nMake your capture count.";
            turnLabel.text=BoardView.TeamNames[rules.CurrentPlayer]+"'S TURN";
            turnLabel.color=BoardView.TeamColors[rules.CurrentPlayer];
            statusLabel.text=rules.Notice;
            modeLabel.text=passAndPlay?"PASS & PLAY  /  FOUR LOCAL PLAYERS":"SOLO ARENA  /  YOU VS THREE BOTS";
            roundLabel.text="TURN "+rules.TurnNumber.ToString("00")+"   /   "+(passAndPlay||rules.CurrentPlayer==0?"YOUR MOVE":"BOT THINKING");
            Dice(rules.Dice);
            rollText.text=rules.Phase==TurnPhase.SelectPawn?"Choose a pawn.":rules.Dice==6?"A six. Go again!":"Make your move.";
            for(int p=0;p<4;p++)
            {
                playerLabels[p].text=BoardView.TeamNames[p]+(passAndPlay?"   P"+(p+1):p==0?"   YOU":"   BOT");
                playerBorders[p].color=p==rules.CurrentPlayer?BoardView.TeamColors[p]:BoardView.Hex("263951");
                homeLabels[p].text=rules.HomeCount(p)+" / 4";
            }
            SetControls(started&&!busy&&(passAndPlay||rules.CurrentPlayer==0)&&rules.Phase==TurnPhase.Roll);
            if(rules.Phase==TurnPhase.Won){victoryText.text=BoardView.TeamNames[rules.Winner]+" WINS";victoryPanel.SetActive(true);}
        }

        private GameObject Panel(Transform parent,string name,float x,float y,float w,float h,Color color,bool rounded=true)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image));obj.transform.SetParent(parent,false);
            SetRect(obj.GetComponent<RectTransform>(),x,y,w,h);
            var image=obj.GetComponent<Image>();image.color=color;
            if(rounded){image.sprite=roundSprite;image.type=Image.Type.Sliced;}
            return obj;
        }
        private Text Label(Transform parent,string value,float x,float y,float w,float h,int size,Color color,FontStyle style=FontStyle.Normal,TextAnchor align=TextAnchor.UpperLeft)
        {
            var obj=new GameObject("Text",typeof(RectTransform),typeof(Text));obj.transform.SetParent(parent,false);
            SetRect(obj.GetComponent<RectTransform>(),x,y,w,h);
            var text=obj.GetComponent<Text>();text.font=font;text.text=value;text.fontSize=size;text.color=color;text.fontStyle=style;text.alignment=align;
            text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Truncate;text.raycastTarget=false;
            return text;
        }
        private Button Button(Transform parent,string title,float x,float y,float w,float h,Action action,Color background,Color foreground,int size)
        {
            var obj=Panel(parent,title,x,y,w,h,background);var button=obj.AddComponent<Button>();button.targetGraphic=obj.GetComponent<Image>();
            var colors=button.colors;colors.highlightedColor=new Color(1.1f,1.1f,1.1f);colors.pressedColor=new Color(.8f,.8f,.8f);colors.disabledColor=new Color(.4f,.4f,.4f,.65f);button.colors=colors;
            Label(obj.transform,title,8,0,w-16,h,size,foreground,FontStyle.Bold,TextAnchor.MiddleCenter);
            button.onClick.AddListener(()=>action());return button;
        }
        private static void SetRect(RectTransform rect,float x,float y,float w,float h)
        {
            rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(x,-y);rect.sizeDelta=new Vector2(w,h);
        }
        private static Sprite RoundedSprite()
        {
            const int size=64;const float radius=12;
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);texture.name="Original rounded panel";
            var colors=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float dx=Mathf.Max(radius-x,x-(size-1-radius));float dy=Mathf.Max(radius-y,y-(size-1-radius));
                float distance=new Vector2(Mathf.Max(0,dx),Mathf.Max(0,dy)).magnitude;
                colors[y*size+x]=new Color(1,1,1,Mathf.Clamp01(radius-distance));
            }
            texture.SetPixels(colors);texture.Apply();
            return Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));
        }
    }
}
