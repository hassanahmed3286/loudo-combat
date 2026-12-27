using System;
using System.Collections;
using LudoCombat.Core;
using UnityEngine;

namespace LudoCombat
{
    /// <summary>Four deterministic, non-gory finishers. Rules already own the outcome.</summary>
    public sealed class CombatDirector : MonoBehaviour
    {
        public bool Skip;
        private BoardView board;
        private GameController game;
        private Transform stage;
        private readonly Vector3 origin=new Vector3(35,0,0);
        private Material energy,gold,dark;

        public void Initialize(BoardView view,GameController controller)
        {
            board=view;game=controller;
            energy=board.Mat("Combat energy",BoardView.Hex("9FF6FF"),.2f);
            gold=board.Mat("Combat brass",BoardView.Hex("E9BF77"),.6f);
            dark=board.Mat("Combat platform",BoardView.Hex("21334A"),.3f);
        }
        private IEnumerator Tween(float duration,Action<float> action)
        {
            float elapsed=0;
            while(elapsed<duration){elapsed+=Time.deltaTime*(Skip?10:1);action(Mathf.Clamp01(elapsed/duration));yield return null;}
            action(1);
        }
        private GameObject Fighter(int player,Vector3 position,float rotation)
        {
            var actor=new GameObject("Combat knight");actor.transform.SetParent(stage,false);
            Instantiate(Resources.Load<GameObject>("Models/Knight"),actor.transform,false);
            actor.transform.localPosition=position;actor.transform.localRotation=Quaternion.Euler(0,rotation,0);
            board.Recolor(actor,player);return actor;
        }
        private static Transform Bone(GameObject actor,string name)
        {
            foreach(var bone in actor.GetComponentsInChildren<Transform>())if(bone.name==name)return bone;
            return actor.transform;
        }

        public IEnumerator Play(int attacker,int defender,Weapon weapon)
        {
            Skip=false;
            var camera=game.GameCamera;
            Vector3 savedPosition=camera.transform.position;Quaternion savedRotation=camera.transform.rotation;float savedSize=camera.orthographicSize;
            stage=new GameObject("Capture theatre").transform;stage.position=origin;
            BoardView.Shape(PrimitiveType.Cylinder,"Arena rim",new Vector3(0,-.16f,0),new Vector3(8,.1f,6),gold,stage);
            BoardView.Shape(PrimitiveType.Cylinder,"Arena",new Vector3(0,-.035f,0),new Vector3(7.85f,.08f,5.85f),dark,stage);
            BoardView.Star(new Vector3(0,.055f,0),1.6f,board.Mat("Arena sigil",BoardView.Hex("314762")),stage);
            for(int i=0;i<20;i++)
            {
                float a=i*Mathf.PI*2/20;
                BoardView.Shape(PrimitiveType.Cube,"Arena stud",new Vector3(Mathf.Cos(a)*3.7f,.1f,Mathf.Sin(a)*2.7f),Vector3.one*.085f,gold,stage);
            }
            var attackerObj=Fighter(attacker,new Vector3(-2.2f,0,0),-90);
            var defenderObj=Fighter(defender,new Vector3(2.0f,0,0),90);
            var arm=Bone(attackerObj,"ArmR");
            var prop=new GameObject("Weapon grip");
            prop.transform.position=arm.position+Vector3.down*.43f+attackerObj.transform.forward*.04f;
            prop.transform.rotation=attackerObj.transform.rotation;
            // Keep the FBX correction transform under a metre-scale wrapper.
            prop.transform.SetParent(arm,true);
            Quaternion gripRest=prop.transform.localRotation;
            Instantiate(Resources.Load<GameObject>("Models/"+weapon),prop.transform,false);
            board.Recolor(prop,attacker);
            prop.transform.localRotation=gripRest*Quaternion.Euler(65,0,0);
            var destination=origin+new Vector3(0,5.8f,-9.5f);
            var look=Quaternion.LookRotation(origin+Vector3.up*.7f-destination);
            game.Hud.ShowCombat(true,weapon.ToString().ToUpper()+" CAPTURE");
            camera.transform.SetPositionAndRotation(destination,look);
            yield return Tween(.45f,t=>{camera.orthographicSize=Mathf.Lerp(4.1f,3.5f,Mathf.SmoothStep(0,1,t));});
            yield return Tween(.45f,t=>{attackerObj.transform.localScale=Vector3.one*(1+Mathf.Sin(t*Mathf.PI)*.04f);arm.localRotation=Quaternion.Euler(-t*45,0,0);});
            if(weapon==Weapon.Blaster)
            {
                yield return Tween(.35f,t=>{arm.localRotation=Quaternion.Euler(-80*t,0,0);prop.transform.localRotation=gripRest*Quaternion.Euler(80,0,0);});
                game.PlaySound("Blaster");
                var beam=BoardView.Shape(PrimitiveType.Cube,"Energy bolt",new Vector3(-1.7f,1.05f,0),new Vector3(.7f,.10f,.10f),energy,stage);
                yield return Tween(.25f,t=>{beam.transform.localPosition=Vector3.Lerp(new Vector3(-1.7f,1.05f,0),new Vector3(2,1.05f,0),t);attackerObj.transform.localPosition=new Vector3(-2.2f-Mathf.Sin(t*Mathf.PI)*.14f,0,0);});
                Destroy(beam);
            }
            else if(weapon==Weapon.Hammer)
            {
                yield return Tween(.85f,t=>{
                    attackerObj.transform.localPosition=new Vector3(Mathf.Lerp(-2.2f,1.1f,t),Mathf.Sin(t*Mathf.PI)*2,0);
                    arm.localRotation=Quaternion.Euler(-155+190*t,0,0);
                    attackerObj.transform.localRotation=Quaternion.Euler(0,-90,t<.7f?-t*25:0);
                });
            }
            else if(weapon==Weapon.Dagger)
            {
                yield return Tween(.40f,t=>{
                    attackerObj.transform.localPosition=new Vector3(Mathf.Lerp(-2.2f,2.65f,t),Mathf.Sin(t*Mathf.PI)*.22f,Mathf.Sin(t*Mathf.PI)*.7f);
                    attackerObj.transform.localRotation=Quaternion.Euler(0,-90+180*t,0);arm.localRotation=Quaternion.Euler(-80,0,45*t);
                });
                yield return Tween(.18f,t=>{arm.localRotation=Quaternion.Euler(-80+130*t,0,45-90*t);});
            }
            else
            {
                yield return Tween(.65f,t=>{attackerObj.transform.localPosition=new Vector3(Mathf.Lerp(-2.2f,.85f,t),Mathf.Sin(t*Mathf.PI*3)*.09f,0);arm.localRotation=Quaternion.Euler(-100,0,-25);});
                yield return Tween(.24f,t=>{arm.localRotation=Quaternion.Euler(-100+175*t,0,-25+70*t);});
            }
            game.PlaySound("Impact");
            var sparks=new Transform[26];var velocities=new Vector3[26];
            for(int i=0;i<sparks.Length;i++)
            {
                float angle=i*2.399f;
                sparks[i]=BoardView.Shape(PrimitiveType.Cube,"Confetti",new Vector3(2,1,0),Vector3.one*(i%3==0?.16f:.07f),i%2==0?gold:board.Mat("Team"+defender,BoardView.TeamColors[defender]),stage).transform;
                velocities[i]=new Vector3(Mathf.Cos(angle)*2.4f,2+(i%5)*.45f,Mathf.Sin(angle)*2.4f);
            }
            var shock=BoardView.Shape(PrimitiveType.Cylinder,"Impact pulse",new Vector3(1.9f,.11f,0),new Vector3(.1f,.01f,.1f),energy,stage);
            yield return Tween(.85f,t=>{
                defenderObj.transform.localPosition=new Vector3(2+t*1.6f,Mathf.Sin(t*Mathf.PI)*1.5f,t*.5f);
                defenderObj.transform.localRotation=Quaternion.Euler(0,90,t*-240);
                defenderObj.transform.localScale=Vector3.one*(1-t);
                shock.transform.localScale=new Vector3(.1f+t*3,.008f,.1f+t*3);
                shock.SetActive(t<.28f);
                for(int i=0;i<sparks.Length;i++){sparks[i].localPosition=new Vector3(2,1,0)+velocities[i]*t+Vector3.down*t*t*3;sparks[i].localScale=Vector3.one*(1-t)*.13f;sparks[i].Rotate(new Vector3(100,70,130)*Time.deltaTime);}
                camera.transform.position=destination+new Vector3(Mathf.Sin(t*80),Mathf.Cos(t*65),0)*.065f*(1-t);
            });
            yield return Tween(.5f,t=>{attackerObj.transform.localRotation=Quaternion.Slerp(attackerObj.transform.localRotation,Quaternion.identity,t);arm.localRotation=Quaternion.Euler(-140,0,0);attackerObj.transform.localPosition+=Vector3.up*Mathf.Sin(t*Mathf.PI)*Time.deltaTime*.2f;});
            camera.transform.SetPositionAndRotation(savedPosition,savedRotation);
            yield return Tween(.45f,t=>{camera.orthographicSize=Mathf.Lerp(savedSize*.9f,savedSize,Mathf.SmoothStep(0,1,t));});
            Destroy(stage.gameObject);camera.transform.SetPositionAndRotation(savedPosition,savedRotation);camera.orthographicSize=savedSize;
            game.Hud.ShowCombat(false);
        }
    }
}
