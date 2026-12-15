using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace UnityEngine {
 public class MonoBehaviour {
  public static T[] FindObjectsOfType<T>() => new T[5];
  public T GetComponent<T>() where T:new()=>new T();
  public static void Destroy(object v){}
 }
 public class GameObject {public bool active; public void SetActive(bool a)=>active=a;}
 public class RangeAttribute:Attribute{public RangeAttribute(int x,int y){}}
 public class SerializeField:Attribute{}
 public class HeaderAttribute:Attribute{public HeaderAttribute(string s){}}
 public class TooltipAttribute:Attribute{public TooltipAttribute(string s){}}
 public static class Cursor{public static CursorLockMode lockState;public static bool visible;}
 public enum CursorLockMode{Locked,None}
 public static class Debug{public static void LogWarning(string s)=>throw new Exception(s);}
 public static class PlayerPrefs{ public static Dictionary<string,int> data=new Dictionary<string,int>();
  public static int saves=0;
  public static int GetInt(string key,int fallback)=>data.ContainsKey(key)?data[key]:fallback;
  public static void SetInt(string key,int v)=>data[key]=v;
  public static void Save()=>saves++;
 }
 public static class Time{public static float timeScale,deltaTime,time;}
 public static class Application{public static void Quit(){}}
 public class Collider{public T GetComponentInParent<T>() where T:new()=>new T();}
 public class Transform {public Vector3 localScale;public void Rotate(float x,float y,float z,Space space){} public T[] GetComponentsInChildren<T>()=>new T[0];}
 public struct Vector3 {public static Vector3 operator*(Vector3 v,float f)=>v;}
 public struct Color {public Color(float a,float b,float c){} public static Color operator*(Color v,float f)=>v;}
 public class Mathf{public static float Sin(float v)=>v;}
 public class Renderer{public Transform transform=new Transform();public Material sharedMaterial;}
 public class Material{public Color color; public Material(Material m){} public void EnableKeyword(string s){} public bool HasProperty(string s)=>false;public void SetColor(string s,Color c){}}
 public class Light{public Color color; public float intensity;}
 public enum Space{Self}
}
namespace UnityEngine.Events {public delegate void UnityAction();}
namespace UnityEngine.SceneManagement {public static class SceneManager{public static string loaded;public static void LoadScene(string name)=>loaded=name;}}
namespace UnityEngine.UI {
 public class Button{
 public bool interactable=true;
 public Button onClick=>this;
 private event UnityEngine.Events.UnityAction fn;
 public void Click(){if(interactable)fn();}
 public void AddListener(UnityEngine.Events.UnityAction f)=>fn+=f;
 }
 public class Text {public string text;}
}
public class PlayerController{}
public class GameInput {public static bool PausePressed;}
public class UIManager {public static UIManager Instance;public void ShowNotification(string s,float t){}}
public class CrystalCollectible{}
public class Test {
 static int n;
 static void Assert(bool a){n++;if(!a)throw new Exception("Failed "+n);}
 static void Call(object obj,string name,params object[] args)=>obj.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(obj,args);
 static MenuController Menu(){
  var m=new MenuController{mainPanel=new GameObject(),howToPlayPanel=new GameObject(),selectionPanel=new GameObject(),
  selectButton=new Button(),selectionBack=new Button(),levelButtons=new[]{new Button(),new Button(),new Button()},levelStatus=new[]{new Text(),new Text(),new Text()},
  startButton=new Button(),howToPlayButton=new Button(),exitButton=new Button(),backButton=new Button()};
  Call(m,"Awake");Call(m,"Start");return m;
 }
 public static void Main(){
  var m=Menu();
  Assert(m.mainPanel.active && !m.selectionPanel.active && !m.howToPlayPanel.active);
  m.selectButton.Click();Assert(m.selectionPanel.active && !m.mainPanel.active);
  Assert(!m.levelButtons[1].interactable && !m.levelButtons[2].interactable);
  m.levelButtons[2].Click();Assert(SceneManager.loaded==null);
  m.selectionBack.Click();m.howToPlayButton.Click();Assert(m.howToPlayPanel.active && !m.mainPanel.active);
  m.backButton.Click();Assert(m.mainPanel.active);m.startButton.Click();
  Adventure.Complete(2);Assert(PlayerPrefs.saves==0);
  for(int i=0;i<3;i++){
   Assert(SceneManager.loaded==Adventure.Scenes[i]);
   var g=new GameManager{level=i};Call(g,"Awake");Call(g,"Start");
   var crystals=new CrystalManager();Call(crystals,"Awake");Call(crystals,"Start");
   var portal=new PortalController{portalSurface=new Renderer(),ringRoot=new Transform(),portalLight=new Light()};
   Call(portal,"Awake");Call(portal,"OnEnable");
   var pause=new PauseMenu{resumeButton=new Button(),restartButton=new Button(),mainMenuButton=new Button()};Call(pause,"Start");
   GameInput.PausePressed=true;Call(pause,"Update");Assert(g.State==GameState.Paused && Time.timeScale==0 && Cursor.visible);
   pause.resumeButton.Click();Assert(g.State==GameState.Playing && Time.timeScale==1 && !Cursor.visible);
   pause.mainMenuButton.Click();Assert(SceneManager.loaded=="MainMenu");
   pause.restartButton.Click();Assert(SceneManager.loaded==Adventure.Scenes[i]);
   for(int k=0;k<4;k++) crystals.CollectCrystal();
   Assert(!portal.IsUnlocked);Call(portal,"OnTriggerStay",new Collider());g.WinGame();Assert(g.State==GameState.Playing);
   crystals.CollectCrystal();crystals.CollectCrystal();Assert(portal.IsUnlocked && crystals.CollectedCount==5);
   Call(portal,"OnTriggerStay",new Collider());Assert(g.State==GameState.Won && Time.timeScale==0 && Adventure.Completed(i));
   g.NextLevel();Assert(SceneManager.loaded==Adventure.Scenes[Math.Min(2,i+1)]);
   Assert(PlayerPrefs.saves==i+1);
   Call(portal,"OnDisable");Call(crystals,"OnDestroy");Call(g,"OnDestroy");
   m=Menu();Assert(m.levelStatus[i].text.Contains("COMPLETED"));
   if(i<2){Assert(m.levelButtons[i+1].interactable);m.levelButtons[i+1].Click();}
  }
  Adventure.Complete(0);Assert(Adventure.Completed(2) && Adventure.Completed(1));
  Console.WriteLine(n+" game flow assertions passed using simulated Unity services");
 }
}
