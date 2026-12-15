using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;

public static partial class CrystalEscapeBuilder
{
    private static void BuildSelection(Transform canvas,MenuController menu)
    {
        var panel=MakePanel("Worlds",canvas,new Color(0.035f,0.026f,0.11f,0.97f));
        menu.selectionPanel=panel;
        menu.levelButtons=new Button[3];
        menu.levelStatus=new Text[3];
        Vector2 centre=Vector2.one*0.5f;
        MakeText(panel.transform,"Title","LEVEL SELECTION",72,Hex("BCF9FF"),TextAnchor.MiddleCenter,
            centre,new Vector2(0,395),new Vector2(1400,115));
        for (int i=0;i<3;i++)
        {
            var button=MakeButton(panel.transform,"World"+i,"",new Vector2(550*(i-1),10));
            menu.levelButtons[i]=button;
            RectTransform card=button.GetComponent<RectTransform>();
            card.sizeDelta=new Vector2(510,560);
            button.image.color=Hex("302658");
            var frame=new GameObject("Illustration",typeof(RectTransform),typeof(RawImage));
            frame.transform.SetParent(card,false);
            var art=frame.GetComponent<RawImage>();
            art.texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/World"+i+".png");
            art.raycastTarget=false;
            art.rectTransform.sizeDelta=new Vector2(480,300);
            art.rectTransform.anchoredPosition=new Vector2(0,115);
            Color tint=Hex(new[]{"9FD8FF","89F8BD","FFBB85"}[i]);
            MakeText(card,"Difficulty","0"+(i+1)+"    /    "+Adventure.Difficulty[i],24,tint,TextAnchor.MiddleCenter,
                centre,new Vector2(0,-82),new Vector2(495,40));
            MakeText(card,"World name",Adventure.Names[i],40,Color.white,TextAnchor.MiddleCenter,
                centre,new Vector2(0,-139),new Vector2(495,63));
            menu.levelStatus[i]=MakeText(card,"State","",27,tint,TextAnchor.MiddleCenter,
                centre,new Vector2(0,-226),new Vector2(495,50));
        }
        menu.selectionBack=MakeButton(panel.transform,"Back","Back",new Vector2(0,-396));
        panel.SetActive(false);
    }

    [MenuItem("Crystal Escape/Verify Generated Scenes")]
    public static void ValidateFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var setup=EditorSceneManager.GetSceneManagerSetup();
        try { VerifyScenes(); }
        finally { EditorSceneManager.RestoreSceneManagerSetup(setup); }
    }

    private static void VerifyScenes()
    {
        var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).ToArray();
        if (scenes.Length!=4) throw new System.InvalidOperationException("Expected MainMenu and three levels.");
        for(int i=-1;i<=Adventure.Final;i++)
        {
            string path=i<0?MenuScenePath:ScenePath(i);
            void Require(bool ok,string detail)
            {
                if (!ok) throw new System.InvalidOperationException(path+" / "+detail);
            }
            Require(scenes[i+1].path==path,"Incorrect build order");
            Scene scene=EditorSceneManager.OpenScene(path);
            T[] All<T>() where T: Component => scene.GetRootGameObjects()
                .SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
            foreach(var t in All<Transform>())
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing script on "+t.name);
            Require(All<MenuInput>().Length==1 && All<EventSystem>().Length==1 && All<BaseInputModule>().Length==1,"Event system");
            Require(All<Camera>().Length==1 && All<GraphicRaycaster>().Length==1,"Camera or UI raycaster");
            foreach(var renderer in All<MeshRenderer>())
                Require(renderer.sharedMaterial!=null && renderer.GetComponent<MeshFilter>().sharedMesh!=null,renderer.name);
            if(i<0)
            {
                var menu=All<MenuController>().Single();
                Require(menu.startButton && menu.selectButton && menu.backButton && menu.howToPlayButton &&
                    menu.exitButton && menu.selectionBack && menu.mainPanel && menu.selectionPanel && menu.howToPlayPanel,"Navigation");
                Require(menu.levelButtons.Length==3 && menu.levelButtons.All(b=>b) && menu.levelStatus.All(t=>t),"Selection");
                Require(All<RawImage>().Count(img=>img.texture)==3,"Art");
                continue;
            }
            var plan=AdventureMap.Get(i);
            var player=All<PlayerController>().Single();
            var gate=All<PortalController>().Single();
            var spirit=All<GhostGuardian>().Single();
            var ui=All<UIManager>().Single();
            var pause=All<PauseMenu>().Single();
            Require(All<GameManager>().Single().level==i && All<CameraController>().Single().target==player.transform,"Level / camera");
            Require(All<CrystalCollectible>().Length==5 && All<CrystalManager>().Single().RequiredCrystals==5,"Crystals");
            Require(gate.ringRoot && gate.portalSurface && gate.portalLight && gate.GetComponent<BoxCollider>().isTrigger,"Portal");
            Require(spirit.player==player && spirit.route.Length==plan.route.Length && spirit.fabric.All(r=>r) &&
                spirit.cloak && spirit.calm && spirit.returning && spirit.alert,"Guardian");
            Require(All<RidePlatform>().Length==plan.decks.Count(d=>d.travel>0||d.crumble>0)
                && All<RidePlatform>().All(r=>r.deck && r.trim && r.warning && r.GetComponent<BoxCollider>()),"Platforms");
            Require(All<TempleTrap>().Length==plan.traps.Length && All<TempleTrap>().All(t=>t.player && t.effect && (t.period>0 || t.grate)),"Hazards");
            Require(All<TrailMarker>().Length==plan.markers.Length && All<TrailMarker>().All(t=>t.player),"Trail");
            Require(ui.player && ui.crystals.Length==5 && ui.crystals.All(c=>c) && pause.resumeButton && pause.restartButton && pause.mainMenuButton && ui.toast && ui.audioFeedback &&
                ui.winPanel && ui.pausePanel && ui.hudPanel && ui.winRestartButton && ui.winMainMenuButton &&
                ui.notificationText && ui.objectiveText && ui.crystalCounterText && ui.portalStatusText &&
                (ui.nextButton!=null)==(i<Adventure.Final),"HUD and navigation");
        }
        Debug.Log("Crystal Escape verified all four generated scenes.");
    }
}
