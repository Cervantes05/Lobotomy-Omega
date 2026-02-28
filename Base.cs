using BlackPassage;
using Sections;
using Actor;
using AnnouncerArea;
using GameStatusUI;
using Harmony;
using LobotomyBaseMod;
using Item;
using MonoStageSet;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using Tools;
using HP;
using UnityEngine;
using UnityEngine.UI;
using static System.Collections.Specialized.BitVector32;
using System.Security.Policy;
using SefiraPanelExpand;
using UnityEngine.EventSystems;
using static DummyAttackAnimator;
using UnityEngine.Events;
using Spine;
using static UnityEngine.UI.Scrollbar;
using Customizing;
using static UnityEngine.UI.CanvasScaler;
using UnityEngine.XR;
using static CreatureGenerate.CreatureGenerateData;
using TechnoTree;
using static SupportArea.SupporterData;
using SupportArea;
using static NoteEffect;
using static ContinueLoadingScene;
using WorkerSprite;
using ExtraDataSaveTool;
using GlobalBullet;
using BulletExtra;

namespace SefiraPanelExpand
{
    public class SefiraExpandPanelBase : MonoBehaviour
    {
        public Text SefiraName;
        public Button closeButton;
    }
    
    public class SefiraExpandPanel: SefiraPanel
    {

        public void ExpandInit(GameObject expendButton, GameObject stateButton)
        {
            this.statepanelopen = false;
            this.expendopen = false;
            this.expendButton = expendButton.GetComponent<Button>();
            this.stateButton = stateButton.GetComponent<Button>();
            this.expendButton.onClick.AddListener(delegate ()
            {
                this.OnClickExpandButton();
            });

            this.stateButton.onClick.AddListener(delegate ()
            {
                this.OnClickStateUIButton();
            });
            this.SupportButton = base.gameObject.transform.Find("MainPanel").Find("ExpandArea").Find("StateArea").Find("StateAreaBlack").Find("Button").GetComponent<Button>();
            this.SupportButton.onClick.AddListener(delegate ()
            {
                this.OnClickSupportButton();
            });
            this.panelanim = base.gameObject.AddComponent<PanelAnimScript>();
            this.statepanelanim = base.gameObject.transform.Find("MainPanel").gameObject.AddComponent<StatePanelAnimScript>();
            this.panelanim.script = this;
            this.statepanelanim.script = this;
            this.panelanim.animator = this.panelanim.gameObject.GetComponent<Animator>();
            this.statepanelanim.animator = this.statepanelanim.gameObject.GetComponent<Animator>();
        }
        public Button SupportButton;
        public Button expendButton;
        public bool expendopen;

        public Button stateButton;
        public bool statepanelopen;
        public void OnClickExpandButton()
        {
            if (!this.statepanelopen)
            {
                this.panelanim.OnOpenPanel();
            }

        }
        public void OnClickSupportButton()
        {
            SupportUI.curUI.SetSefira(this.Sefira.sefiraEnum);
            SupportUI.curUI.gameObject.SetActive(true);
        }
        public void OnClickStateUIButton()
        {
            if (!this.statepanelopen)
            {
                this.statepanelanim.OnOpenPanel();
            }
            else
            {
                this.statepanelanim.OnClosePanel();
            }

        }
        public void OnOpenStateEnd()
        {
            this.statepanelopen = true;
        }
        public void OnOpenPanelEnd()
        {
            this.expendopen = true;
        }
        public void OnCloseStateEnd()
        {
            this.statepanelopen = false;
        }
        public void OnClosePanelEnd()
        {
            this.expendopen = false;
        }
        public PanelAnimScript panelanim;

        public StatePanelAnimScript statepanelanim;
       
        public class PanelAnimScript : MonoBehaviour
        {
            public void OnOpenPanel()
            {
                this.animator.SetBool("ExpendOpen", true);
                this.animator.SetBool("changeExpend", true);
            }
            public void OnClosePanel()
            {
                this.animator.SetBool("ExpendOpen", false);
                this.animator.SetBool("changeExpend", true);
            }
            public void OnExpend()
            {
                this.animator.SetBool("changeExpend", false);
                this.script.OnOpenPanelEnd();
            }
            public void OnFlodUp()
            {
                this.animator.SetBool("changeExpend", false);
                this.script.OnClosePanelEnd();
            }
            public Animator animator;
            public SefiraExpandPanel script;
        }
        public class StatePanelAnimScript : MonoBehaviour
        {
            public void OnOpenPanel()
            {
                this.animator.SetBool("StateOpen", true);
                this.animator.SetBool("changeState", true);
            }
            public void OnClosePanel()
            {
                this.animator.SetBool("StateOpen", false);
                this.animator.SetBool("changeState", true);
            }
            public void OnOpenStatePanel()
            {
                this.animator.SetBool("changeState", false);
                this.script.OnOpenStateEnd();
            }
            public void OnCloseStatePanel()
            {
                this.animator.SetBool("changeState", false);
                this.script.OnCloseStateEnd();
            }
            public Animator animator;
            public SefiraExpandPanel script;
        }
    }
    public class SefiraPanelExpandManager
    {
        public void PrintAllEventTriggerInfo(EventTrigger trigger)
        {
            // 获取场景中所有的EventTrigger组件
            string t= string.Empty;
            
                Debug.Log($"GameObject: {trigger.gameObject.name}", trigger.gameObject);

                // 遍历所有触发器
                foreach (EventTrigger.Entry entry in trigger.triggers)
                {
                    string callbackInfo = "  No callbacks";

                    if (entry.callback != null && entry.callback.GetPersistentEventCount() > 0)
                    {
                        // 获取所有持久化监听方法
                        List<string> methods = new List<string>();
                        for (int i = 0; i < entry.callback.GetPersistentEventCount(); i++)
                        {
                            string methodName = entry.callback.GetPersistentMethodName(i);
                            UnityEngine.Object target = entry.callback.GetPersistentTarget(i);
                           string name = "null";
                            if (target !=null)
                            {
                                 name = target.name;
                            }
                            if(methodName =="")
                            {
                                methodName = "delegate";
                            }
                            methods.Add($"{name}.{methodName}");
                        }
                         callbackInfo = "  Callbacks: ";
                         foreach (var item in methods)
                         {
 
                               callbackInfo += item+ ", ";
                         }
                    }

                    t+=$"  Trigger Type: {entry.eventID} | {callbackInfo}"+"\n";
                }
            File.WriteAllText(Harmony_Patch.path + "/" + trigger.gameObject.name + ".txt", t);
        }

        public void LoadinExpandPanel(Transform transform)
        {
            int n = 0;
            try
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(BlackPassage.AssetLoader.SefiraPanelAsset.LoadAsset<GameObject>("SefiraPanel"));
                SefiraPanel sefiraPanel = gameObject.AddComponent<SefiraExpandPanel>();
                gameObject.GetComponent<SefiraExpandPanel>().ExpandInit(gameObject.transform.Find("SefiraIcon").gameObject, gameObject.transform.Find("MainPanel").Find("SwitchPanelButton").gameObject);
                sefiraPanel.SefiraSound = DeployUI.instance.GetComponent<AudioClipPlayer>();
                gameObject.transform.SetParent(transform);
                gameObject.transform.localPosition = new Vector3(0, 0, 0); 
                gameObject.transform.Find("SefiraNamePanel").Find("Text").gameObject.AddComponent<FontLoadScript>();
                n++;
                sefiraPanel.FrameOutline = gameObject.transform.Find("Frame").gameObject.GetComponent<Outline>();
                Drop drop = gameObject.transform.Find("DropEventArea").gameObject.AddComponent<Drop>();
                //gameObject.transform.Find("DropEventArea").gameObject.GetComponent<Image>().AddListener(EventTriggerType.Drop,sefiraPanel.OnPanelEnter);
                gameObject.transform.Find("DropEventArea").AddListener(EventTriggerType.PointerEnter, sefiraPanel.OnPanelEnter);
                gameObject.transform.Find("DropEventArea").AddListener(EventTriggerType.PointerExit,(BaseEventData bData)=> sefiraPanel.OnPanelExit());
                gameObject.transform.Find("DropEventArea").AddListener(EventTriggerType.PointerClick, (BaseEventData bData) => sefiraPanel.OnClickPanel());
                sefiraPanel.dropScript = drop;
                n++;
                List<GameObject> slots = new List<GameObject>()
                {
                    gameObject.transform.Find("MainPanel").Find("AgentArea").Find("VeiwAble").Find("SefiraAgentSlot").gameObject,
                    gameObject.transform.Find("MainPanel").Find("AgentArea").Find("VeiwAble").Find("SefiraAgentSlot (1)").gameObject,
                    gameObject.transform.Find("MainPanel").Find("AgentArea").Find("VeiwAble").Find("SefiraAgentSlot (2)").gameObject,
                    gameObject.transform.Find("MainPanel").Find("AgentArea").Find("VeiwAble").Find("SefiraAgentSlot (3)").gameObject,
                    gameObject.transform.Find("MainPanel").Find("AgentArea").Find("VeiwAble").Find("SefiraAgentSlot (4)").gameObject
                };
                n++;
                List<DeploySefiraAgentSlot> agentSlots = new List<DeploySefiraAgentSlot>();
                foreach (var item in slots)
                {
                    n++;
                    agentSlots.Add(item.AddComponent<DeploySefiraAgentSlot>());
                    DeploySefiraAgentSlot deploySefiraAgentSlot = item.GetComponent<DeploySefiraAgentSlot>();

                    GameObject Portrait = Prefab.LoadPrefab("UIComponent/WorkerPortrait");
                   // Portrait.AddComponent<WorkerPortraitSetter>();
                   //this.InitImage( Portrait.GetComponent<WorkerPortraitSetter>());
                    Portrait.SetActive(false);
                    Portrait.transform.SetParent(item.transform.GetChild(0).Find("CharacterPanel").gameObject.GetComponent<RectTransform>());
                    Portrait.transform.localPosition = new Vector3 (-5, -20, 0);
                    Portrait.transform.localScale *= 0.3f;

                    deploySefiraAgentSlot.ui = new AgentSlotUI();
                    deploySefiraAgentSlot.ui.setter = Portrait.GetComponent<WorkerPortraitSetter>();
                    deploySefiraAgentSlot.CharacterPanel = item.transform.GetChild(0).Find("CharacterPanel").gameObject.GetComponent<RectTransform>();
                    deploySefiraAgentSlot.LockedPanel = item.transform.GetChild(0).Find("CharacterLocked").gameObject.GetComponent<RectTransform>();
                    deploySefiraAgentSlot.EmptyPanel = item.transform.GetChild(0).Find("CharacterEmpty").gameObject.GetComponent<RectTransform>();
                    deploySefiraAgentSlot.ui.Grade = deploySefiraAgentSlot.CharacterPanel.transform.Find("Grade").GetComponent<Image>();
                    deploySefiraAgentSlot.ui.AgentName = deploySefiraAgentSlot.CharacterPanel.transform.Find("Text").GetComponent<Text>();
                    deploySefiraAgentSlot.ui.AgentName.gameObject.AddComponent<FontLoadScript>();
                    deploySefiraAgentSlot.ui.outline = item.transform.Find("ImageControl").gameObject.GetComponent<Outline>();
                    deploySefiraAgentSlot.ui.graphics = new List<MaskableGraphic>();
                    deploySefiraAgentSlot.ui.normal = new List<MaskableGraphic>();
                    deploySefiraAgentSlot.ui.standalone = new List<MaskableGraphic>();
                    deploySefiraAgentSlot.ui.inverse = new List<MaskableGraphic>();

                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.ui.Grade.gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.ui.AgentName.gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(item.transform.GetChild(0).Find("Frame").gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.EmptyPanel.Find("EmptyImage").gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.EmptyPanel.Find("EmptyText").gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.LockedPanel.gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.LockedPanel.Find("LockedText").gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.ui.graphics.Add(deploySefiraAgentSlot.LockedPanel.Find("LockedImage").gameObject.GetComponent<MaskableGraphic>());
                    deploySefiraAgentSlot.panel = sefiraPanel;
                    deploySefiraAgentSlot.dragScript = item.AddComponent<Drag>();
                    deploySefiraAgentSlot.dragScript.eventTarget = deploySefiraAgentSlot.gameObject;
                    deploySefiraAgentSlot.dragScript.DragPositionFix = new Vector3(-37.5f, 51.93f, 0);
                    item.AddComponent<DragOverDrop>().dropScript = drop;
                    //deploySefiraAgentSlot.AddListener(EventTriggerType.PointerClick, deploySefiraAgentSlot.OnPointerClick);

                    deploySefiraAgentSlot.AddListener(EventTriggerType.PointerEnter,delegate (BaseEventData bData) {  deploySefiraAgentSlot.OnPointerEnter(); });
                    deploySefiraAgentSlot.AddListener(EventTriggerType.PointerClick, deploySefiraAgentSlot.OnPointerClick);
                    deploySefiraAgentSlot.AddListener(EventTriggerType.PointerExit, delegate (BaseEventData bData) { deploySefiraAgentSlot.OnPointerExit(); });
                    //deploySefiraAgentSlot.AddListener(EventTriggerType.PointerExit, (BaseEventData bData) => deploySefiraAgentSlot.OnPointerExit());
                    //deploySefiraAgentSlot.AddListener(EventTriggerType.PointerClick, sefiraPanel.OnClickAgentSlot);

                }
                List<GameObject> slots2 = new List<GameObject>()
                {
                    gameObject.transform.Find("MainPanel").Find("ExpandArea").Find("CreatureArea").Find("Visible").Find("CreaturePanel").gameObject,
                    gameObject.transform.Find("MainPanel").Find("ExpandArea").Find("CreatureArea").Find("Visible").Find("CreaturePanel (1)").gameObject,
                    gameObject.transform.Find("MainPanel").Find("ExpandArea").Find("CreatureArea").Find("Visible").Find("CreaturePanel (2)").gameObject,
                    gameObject.transform.Find("MainPanel").Find("ExpandArea").Find("CreatureArea").Find("Visible").Find("CreaturePanel (3)").gameObject
                };
                n++;
                List<SefiraPanel.CreaturePortrait> creaturePortraits = new List<SefiraPanel.CreaturePortrait>();
                foreach (GameObject slot in slots2)
                {
                    n++;
                    SefiraPanel.CreaturePortrait portrait = new SefiraPanel.CreaturePortrait();
                    portrait.portrait = slot.transform.Find("Portrait").GetComponent<Image>();
                    portrait.riskLevel = slot.transform.Find("Text").GetComponent<Text>();
                    if(slot.GetComponent<MaskableGraphic>() ==null)
                        slot.AddComponent<MaskableGraphic>();
                    if (slot.transform.Find("Line").gameObject.GetComponent<MaskableGraphic>() == null)
                        slot.transform.Find("Line").gameObject.AddComponent<MaskableGraphic>();
                    portrait.riskColor = new List<MaskableGraphic>
                    {
                        slot.GetComponent<MaskableGraphic>(),
                        slot.transform.Find("Line").gameObject.GetComponent<MaskableGraphic>()
                    };
                    creaturePortraits.Add(portrait);
                }
                n++;
                sefiraPanel.SefiraName = gameObject.transform.Find("SefiraNamePanel").Find("Text").gameObject.GetComponent<Text>();
                sefiraPanel.agentSlots = agentSlots.ToArray();
                sefiraPanel.creatureSlots = creaturePortraits.ToArray();
                sefiraPanel.mainRoot = new GameObject().AddComponent<RectTransform>();
                sefiraPanel.leftRoot = new GameObject().AddComponent<RectTransform>();
                sefiraPanel.rightRoot = new GameObject().AddComponent<RectTransform>();
                sefiraPanel.functionRoot = new GameObject().AddComponent<RectTransform>();
                sefiraPanel.scaleSetted = new List<ScaleSetter>();
                sefiraPanel.scrollExchanged = new List<ScrollExchanger>();
                sefiraPanel.graphics = new List<MaskableGraphic>()
                {
                    gameObject.transform.Find("ExpendButton").gameObject.GetComponent<MaskableGraphic>(),
                    gameObject.transform.Find("Black").Find("DefaultPanel").gameObject.GetComponent<MaskableGraphic>(),
                    gameObject.transform.Find("Frame").gameObject.GetComponent<MaskableGraphic>(),
                    gameObject.transform.Find("Black").Find("Line").gameObject.GetComponent<MaskableGraphic>(),
                    gameObject.transform.Find("SefiraNamePanel").gameObject.GetComponent<MaskableGraphic>(),
                    gameObject.transform.Find("SefiraNamePanel").Find("Text").gameObject.GetComponent<MaskableGraphic>(),
                    gameObject.transform.Find("BasePanelButton").Find("Text").gameObject.GetComponent<MaskableGraphic>()
                };
                sefiraPanel.alterGraphics = new List<MaskableGraphic>(); 
                DeployUI.instance.sefiraList.sefiraPanels.Add(new DeploySefiraList.SefiraPanelData()
                {
                    script = sefiraPanel,
                    targetSefira = MapCreater.Instance.sefiraPackageDatas[0].sefiraEnum
                });
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/SPEMError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
    }));
            }
        }
        public static SefiraPanelExpandManager Instance
        {
            get
            {
                if (SefiraPanelExpandManager._instance == null)
                {
                    SefiraPanelExpandManager._instance = new SefiraPanelExpandManager();
                }
                return SefiraPanelExpandManager._instance;
            }
        }
        private static SefiraPanelExpandManager _instance = new SefiraPanelExpandManager();
    }
}
namespace ChapterProcess
{
    public class ChapterManager
    {

    }
    public class ChapterChoseManager
    {
    }
    public class SefiraUIRegulator
    {
        
    }

}
namespace MoneySystem
{
    public class MoneySystem
    {
        public int GetMoney()
        {
            return money;
        }
        public int GetEnergy()
        {
            return energy;
        }
        public int energy =0;
        public int money =0;
        public static MoneySystem instance
        {
            get 
            {
                return MoneySystem._instance; 
            }
        }
        private static MoneySystem _instance = new MoneySystem();
    }
}
namespace HP
{
    public class Harmony_Patch
    {

        public Harmony_Patch()
        {
            int i = 0;
            try
            {
                //new Harmony("xxx").PatchAll(typeof(Harmony_Patch));
                Harmony_Patch.path = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().CodeBase).Path));
                //File.WriteAllText(Application.dataPath + "/BaseMods/path.txt", GlobalGameManager.instance.GetPrivateField<string>("saveFileName"));
                LCOmegaSaver.saveFileName = Harmony_Patch.path + "/SaveFile/Lobotomy/saveData170808.dat";
                HarmonyInstance harmonyInstance = HarmonyInstance.Create("Harmony_Patch1");
                MethodInfo method = typeof(Harmony_Patch).GetMethod("GameManager_StartGame");
                harmonyInstance.Patch(typeof(GameManager).GetMethod("StartGame", AccessTools.all), null, new HarmonyMethod(method), null);
                method = typeof(Harmony_Patch).GetMethod("MapGraph_LoadMap");
                harmonyInstance.Patch(typeof(MapGraph).GetMethod("LoadMap", new Type[0]), new HarmonyMethod(method), null, null);
                method = typeof(Harmony_Patch).GetMethod("MapGraph_Reset");
                harmonyInstance.Patch(typeof(MapGraph).GetMethod("Reset"), new HarmonyMethod(method), null, null);
                method = typeof(Harmony_Patch).GetMethod("CameraMover_currentRange");
                harmonyInstance.Patch(typeof(CameraMover).GetMethod("get_currentRange", AccessTools.all), null, new HarmonyMethod(method), null);
                i = 1;
                method = typeof(Harmony_Patch).GetMethod("CommandWindow_CreateWindow");
                harmonyInstance.Patch(typeof(CommandWindow.CommandWindow).GetMethod("CreateWindow", AccessTools.all), new HarmonyMethod(method), null, null);
                
                method = typeof(Harmony_Patch).GetMethod("ExpandSefiraPanel_OnClick");
                harmonyInstance.Patch(typeof(ExpandSefiraPanel).GetMethod("OnClick", AccessTools.all), new HarmonyMethod(method), null, null);
                
                method = typeof(Harmony_Patch).GetMethod("ExpandUI_Awake");
                harmonyInstance.Patch(typeof(ExpandUI).GetMethod("Awake", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("AgentUnit_OnClick");
                harmonyInstance.Patch(typeof(AgentUnit).GetMethod("OnClick", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("AgentUnit_OnSelect");
                harmonyInstance.Patch(typeof(AgentUnit).GetMethod("OnSelect", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("AgentUnit_IsDragSelectable");
                harmonyInstance.Patch(typeof(AgentUnit).GetMethod("IsDragSelectable", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("AgentModel_IsHostile");
                harmonyInstance.Patch(typeof(AgentModel).GetMethod("IsHostile", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("UnitMouseEventManager_IsRightClickable");
                harmonyInstance.Patch(typeof(UnitMouseEventManager).GetMethod("IsRightClickable", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("UIColorManager_GetSefiraColor");
                harmonyInstance.Patch(typeof(UIColorManager).GetMethod("GetSefiraColor", new Type[]
                {
                    typeof(Sefira)
                }), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("DeployUI_Init");
                harmonyInstance.Patch(typeof(DeployUI).GetMethod("Init", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("SefiraPanel_Init");
                harmonyInstance.Patch(typeof(SefiraPanel).GetMethod("Init", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("GameManager_FixedUpdate");
                harmonyInstance.Patch(typeof(GameManager).GetMethod("FixedUpdate", AccessTools.all), null, new HarmonyMethod(method), null);
                i = 2;
                
                method = typeof(Harmony_Patch).GetMethod("GlobalGameManager_LoadSaveFile");
                harmonyInstance.Patch(typeof(GlobalGameManager).GetMethod("LoadSaveFile", AccessTools.all), new HarmonyMethod(method), null, null);

                i = 3;
                method = typeof(Harmony_Patch).GetMethod("GlobalGameManager_SaveData");
                harmonyInstance.Patch(typeof(GlobalGameManager).GetMethod("SaveData", AccessTools.all), null, new HarmonyMethod(method), null);
                
                i = 4;
                //method = typeof(Harmony_Patch).GetMethod("Conversation_FixedUpdate");
                //harmonyInstance.Patch(typeof(Conversation).GetMethod("FixedUpdate", AccessTools.all), null, new HarmonyMethod(method), null);

                method = typeof(Harmony_Patch).GetMethod("GameStaticDataLoader_LoadSefiraIsolateData");
                harmonyInstance.Patch(typeof(GameStaticDataLoader).GetMethod("LoadSefiraIsolateData", AccessTools.all), null, new HarmonyMethod(method), null);

                method = typeof(Harmony_Patch).GetMethod("GameStaticDataLoader_LoadStaticData");
                harmonyInstance.Patch(typeof(GameStaticDataLoader).GetMethod("LoadStaticData", AccessTools.all), null, new HarmonyMethod(method), null);


                method = typeof(Harmony_Patch).GetMethod("GlobalGameManager_InitStoryMode");
                harmonyInstance.Patch(typeof(GlobalGameManager).GetMethod("InitStoryMode", AccessTools.all), new HarmonyMethod(method), null, null);
                //method = typeof(Harmony_Patch).GetMethod("GameStaticDataLoader_GetSaveData");
                //harmonyInstance.Patch(typeof(GameStaticDataLoader).GetMethod("GetSaveData", AccessTools.all), null, new HarmonyMethod(method), null);

                #region 播报员
                method = typeof(Harmony_Patch).GetMethod("Conversation_GetSefiraMessage");
                harmonyInstance.Patch(typeof(Conversation).GetMethod("GetSefiraMessage", new Type[]
                {
                    typeof(int),
                    typeof(int),
                    typeof(bool)
                }),  new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch).GetMethod("SefiraConversationController_OnNotice");
                harmonyInstance.Patch(typeof(SefiraConversationController).GetMethod("OnNotice", AccessTools.all), new HarmonyMethod(method),null , null);
                #endregion
                /*
                method = typeof(Harmony_Patch).GetMethod("SefiraManager_GetSefira");
                harmonyInstance.Patch(typeof(SefiraManager).GetMethod("GetSefira", new Type[]
                {
                    typeof(string)
                }), new HarmonyMethod(method), null, null);
                
                method = typeof(Harmony_Patch).GetMethod("AgentManager_OnChangeAgentSefira");
                harmonyInstance.Patch(typeof(AgentManager).GetMethod("OnChangeAgentSefira", AccessTools.all), new HarmonyMethod(method), null, null);
                
                
                method = typeof(Harmony_Patch).GetMethod("MapGraph_ActivateArea");
                harmonyInstance.Patch(typeof(MapGraph).GetMethod("ActivateArea", AccessTools.all), new HarmonyMethod(method), null, null);
                
                
                method = typeof(Harmony_Patch).GetMethod("SefiraManager_OpenSefiraWithCreature");
                harmonyInstance.Patch(typeof(SefiraManager).GetMethod("OpenSefiraWithCreature", AccessTools.all), new HarmonyMethod(method), null, null);
                */
                method = typeof(Harmony_Patch).GetMethod("UnitMouseEventManager_OnPointerClick_default_Trans");
                harmonyInstance.Patch(typeof(UnitMouseEventManager).GetMethod("OnPointerClick_default", AccessTools.all), null, null, new HarmonyMethod(method));

                method = typeof(Harmony_Patch).GetMethod("AgentModel_Suppress_Trans");
                harmonyInstance.Patch(typeof(AgentModel).GetMethod("Suppress", AccessTools.all), null, null, new HarmonyMethod(method));
                
                method = typeof(Harmony_Patch).GetMethod("SuppressWorkerCommand_Execute_Trans");
                harmonyInstance.Patch(typeof(SuppressWorkerCommand).GetMethod("Execute", AccessTools.all), null, null, new HarmonyMethod(method));

                //harmonyInstance.PatchAll(Assembly.GetExecutingAssembly());
                new Harmony_Patch2();
                Harmony_Patch.LoadTexture();
                MapCreater.Instance.loaded = false;
                //Harmony_Patch.LoadMp3Changer();
            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.dataPath + "/BaseMods/HPerror_LCPD.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine,
                    i.ToString()
    }));
            }
        }
        public static void GameStaticDataLoader_LoadSefiraIsolateData()
        {
            MapCreater.Instance.LoadIsolatedData();
        }
        
        public static void GameStaticDataLoader_LoadStaticData()
        {
            ActorManager.Instance.ReadActorData();
            SectionManager.Instance.ReadSectionData();
            SupportManager.Instance.ReadSupporterData();
            AnnouncerManager.Instance.Init();
        }
        #region 现在都不知道有啥用
        public static byte[] ToPNG(Sprite sprite)
        {
            Texture2D texture = sprite.texture;
            Rect textureRect = sprite.textureRect;
            int num = (int)textureRect.x;
            int num2 = (int)textureRect.y;
            int num3 = (int)textureRect.width;
            int num4 = (int)textureRect.height;
            bool flag = num < 0;
            if (flag)
            {
                num3 += num;
                num = 0;
            }
            bool flag2 = num2 < 0;
            if (flag2)
            {
                num4 += num2;
                num2 = 0;
            }
            bool flag3 = num + num3 > texture.width;
            if (flag3)
            {
                num3 = texture.width - num;
            }
            bool flag4 = num2 + num4 > texture.height;
            if (flag4)
            {
                num4 = texture.height - num2;
            }
            bool flag5 = num3 <= 0 || num4 <= 0;
            byte[] result;
            if (flag5)
            {
                result = null;
            }
            else
            {
                Color[] pixels = texture.GetPixels(0);
                Texture2D texture2D = new Texture2D(num3, num4, TextureFormat.RGBA32, false);
                int num5 = num3 * num4;
                Color[] array = new Color[num5];
                int num6 = 0;
                for (int i = 0; i < num4; i++)
                {
                    int num7 = (i + num2) * texture.width + num;
                    for (int j = 0; j < num3; j++)
                    {
                        array[num6++] = pixels[num7++];
                    }
                }
                texture2D.SetPixels(array);
                texture2D.Apply();
                byte[] array2 = texture2D.EncodeToPNG();
                result = array2;
            }
            return result;
        }
        public Texture2D turntoTex(Sprite sprite)
        {
            Texture2D texture2D = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
            Color[] pixels = sprite.texture.GetPixels((int)sprite.textureRect.x, (int)sprite.textureRect.y, (int)sprite.textureRect.width, (int)sprite.textureRect.height);
            texture2D.SetPixels(pixels);
            texture2D.Apply();
            return texture2D;
        }
        #endregion
        

        public static bool GlobalGameManager_LoadSaveFile(ref Dictionary<string, object> __result)
        {
            if (true)
            {
                __result = LCOmegaSaver.LoadSaveFile();
                return false;
            }
            return true;
        }
        public static void  GlobalGameManager_SaveData(bool saveCheckPoint = false)
        {
            LCOmegaSaver.SaveData(saveCheckPoint);
            return;
        }
       // public
        public static bool Conversation_GetSefiraMessage(int key, int type, bool isRobot, ref SefiraMessage __result)
        {
            if (key == 14)
            {
                __result = AnnouncerManager.Instance.announcers["Enemy"].GetSefiraMessage(key, type, isRobot);
                return false;
            }
            else if (AnnouncerManager.Instance.abledAnnouncer.TryGetValue(SefiraName.GetSefiraEnum(key.ToString()), out Announcer announcer ))
            {
                __result = announcer.GetSefiraMessage(key,type,isRobot);
                return false;
            }
            return true;
        }
        public static bool SefiraConversationController_OnNotice(SefiraConversationController __instance, string notice, params object[] param)
        {
            SefiraMessage sefiraMessage = new SefiraMessage();
            int num = 1;
            string text = sefiraMessage.desc;
            Announcer announcer;
            if (notice == NoticeName.OnAgentDead)
            {
                AgentModel agentModel = param[0] as AgentModel;
                num = agentModel.GetCurrentSefira().index;
                if (__instance.CheckMuted(num))
                {
                    return false;
                }
                if (num == 5 || num == 6)
                {
                    return true;
                }
                if (AnnouncerManager.Instance.abledAnnouncer.TryGetValue(agentModel.GetCurrentSefira().sefiraEnum, out announcer))
                {
                    bool isRobot2 = MissionManager.instance.ExistsFinishedBossMission(agentModel.GetCurrentSefira().sefiraEnum);
                    List<AgentModel> agentList = SefiraManager.instance.GetSefira(num).agentList;
                    int num4 = 0;
                    using (List<AgentModel>.Enumerator enumerator2 = agentList.GetEnumerator())
                    {
                        while (enumerator2.MoveNext())
                        {
                            if (enumerator2.Current.IsDead())
                            {
                                num4++;
                            }
                        }
                    }
                    if (num4 == agentList.Count)
                    {
                        sefiraMessage = Conversation.instance.GetSefiraMessage(num, 3, isRobot2);
                    }
                    else
                    {
                        sefiraMessage = Conversation.instance.GetSefiraMessage(num, 1, isRobot2);
                    }
                    text = sefiraMessage.desc;
                    text = text.Replace("#0", "<color=#66bfcd>" + agentModel.name + "</color>");
                    text = text.Replace("{Sefira}", "<color=#66bfcd>" + LocalizeTextDataModel.instance.GetTextAppend(new string[]
                    {
                        SefiraName.GetSefiraByEnum(SefiraName.GetSefiraEnum(num.ToString())),
                        "Name"
                    }) + "</color>");
                }
                else
                {
                    return false;
                }
            }
            else if (notice == NoticeName.OnAgentPanic)
            {
                AgentModel agentModel2 = param[0] as AgentModel;
                num = agentModel2.GetCurrentSefira().index;
                if (__instance.CheckMuted(num))
                {
                    return false;
                }
                if (num == 5 || num == 6)
                {
                    return true;
                }
                else if (AnnouncerManager.Instance.abledAnnouncer.TryGetValue(SefiraName.GetSefiraEnum(num.ToString()), out announcer))
                {
                    bool isRobot4 = MissionManager.instance.ExistsFinishedBossMission(agentModel2.GetCurrentSefira().sefiraEnum);
                    sefiraMessage = Conversation.instance.GetSefiraMessage(num, 0, isRobot4);
                    text = sefiraMessage.desc;
                    text = text.Replace("#0", "<color=#66bfcd>" + agentModel2.name + "</color>");
                    text = text.Replace("{Sefira}", "<color=#66bfcd>" + LocalizeTextDataModel.instance.GetTextAppend(new string[]
                    {
                        SefiraName.GetSefiraByEnum(SefiraName.GetSefiraEnum(num.ToString())),
                        "Name"
                    }) + "</color>");
                }
            }
            else if (notice == NoticeName.OnEscape)
            {
                if (param[0] is ChildCreatureModel)
                {
                    return false;
                }
                CreatureModel creatureModel = param[0] as CreatureModel;
                num = creatureModel.sefira.index;
                if (__instance.CheckMuted(num))
                {
                    return false;
                }
                if (num == 5 || num == 6)
                {
                    return true;
                }
                else if (AnnouncerManager.Instance.abledAnnouncer.TryGetValue(SefiraName.GetSefiraEnum(num.ToString()), out announcer))
                {
                    bool isRobot6 = MissionManager.instance.ExistsFinishedBossMission(creatureModel.sefira.sefiraEnum);
                    sefiraMessage = Conversation.instance.GetSefiraMessage(num, 2, isRobot6);
                    text = sefiraMessage.desc;
                    text = text.Replace("$0", "<color=#66bfcd>" + creatureModel.GetUnitName() + "</color>");
                    text = text.Replace("{Sefira}", "<color=#66bfcd>" + LocalizeTextDataModel.instance.GetTextAppend(new string[]
                    {
                        SefiraName.GetSefiraByEnum(SefiraName.GetSefiraEnum(num.ToString())),
                        "Name"
                    }) + "</color>");
                }
            }
            else
            {
                return true;
            }
            if (announcer != null) { 

            Sefira sefira = SefiraManager.instance.GetSefira(num);
            if (SefiraBossManager.Instance.IsAnyBossSessionActivated() || PlayerModel.instance.GetDay() >= 45)
            {
                return false;
            }
            if (MissionManager.instance.ExistsBossMission(sefira.sefiraEnum))
            {
                return false;
            }
            string name = sefira.name;
            Sprite sefiraPortrait = announcer.Portrait;
            Color color3 = CharacterResourceDataModel.instance.GetColor(name);
            __instance.UpdateConversation(sefiraPortrait, color3, text); 
            }
            return false;
        }
        
        public static void GameManager_FixedUpdate()
        {
            SectionManager.Instance.OnFixedUpdate();
            ActorManager.Instance.OnFixedUpdate();
        }

        public static bool SefiraPanel_Init(SefiraPanel __instance , SefiraEnum sefira)
        {
            bool result = true;
            foreach (var data in MapCreater.Instance.sefiraPackageDatas)
            {
                if(data.sefiraEnum == sefira)
                {
                    result = false;
                    break;
                }
            }
            if (result)
            {
                return true;
            }
            int n = 0;
            try
            {
                __instance.SetPrivateField(typeof(SefiraPanel),"_sefira", SefiraManager.instance.GetSefira(sefira));
                __instance.SetPrivateField(typeof(SefiraPanel), "_sefiraColor", UIColorManager.instance.GetSefiraColor(__instance.Sefira).imageColor);
                __instance.ActiveControl.SetActive(SefiraManager.instance.IsOpened(sefira));
                __instance.dropScript.SetDropEvent(new Drop.OnDropEvent(__instance.DropEvent));
                n = 1;
                if (__instance.SefiraName != null)
                {
                    __instance.SefiraName.text = LocalizeTextDataModel.instance.GetTextAppend(new string[]
                    {
                        __instance.Sefira.name,
                        "Name"
                    });
                }
                n = 2;
                List<CreatureModel> creatureList = __instance.Sefira.creatureList;
                int count = creatureList.Count;
                int sefiraLevel = (int)((int)__instance.Sefira.sefiraEnum / (int)SefiraEnum.TIPERERTH1);
                n = 3;
                for (int i = 0; i < 4; i++)
                {
                    SefiraPanel.CreaturePortrait creaturePortrait = __instance.creatureSlots[i];
                    creaturePortrait.index = i;
                    if (i < count)
                    {
                        creaturePortrait.SetCreature(creatureList[i], sefiraLevel, __instance.SefiraColor);
                        //TooltipMouseOver component = UnityEngine.Object.Instantiate<GameObject>(__instance.TooltipObj, creaturePortrait.portrait.transform).GetComponent<TooltipMouseOver>();
                        //component.ID = "Tooltip_ManagementPart@Creature_Encyclopedia";
                    }
                    else
                    {
                        creaturePortrait.SetEmpty(__instance.SefiraColor);
                    }
                }n = 4;
                __instance.Registration();
                __instance.allocateAgents.Clear();
                foreach (AgentModel item in __instance.Sefira.agentList)
                {
                    __instance.allocateAgents.Add(item);
                }
                __instance.SetPrivateField(typeof(SefiraPanel), "_allocateMax", __instance.Sefira.allocateMax);
                n = 5;
                typeof(SefiraPanel).GetMethod("AgentListInit", AccessTools.all).Invoke(__instance, null);
                //__instance.CallPrivateMethod<object>("AgentListInit", __instance);
                //__instance.CreaturePortraitInit();

                typeof(SefiraPanel).GetMethod("SetTextureColor", AccessTools.all).Invoke(__instance, null);
            }
            catch (Exception ex)
            {
                File.WriteAllText(Harmony_Patch.path + "/SefiraPanel_InitError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine,
                n.ToString()
    }));
            }
            return false;
        }
        public static bool AgentModel_IsHostile(AgentModel __instance, UnitModel target, ref bool __result)
        {
            
            if (target is AgentActorModel)
            {
                AgentActorModel actorModel = (AgentActorModel)target;
                if (actorModel.actorAIState == AgentActorAIState.NORMAL)
                {
                    if (__instance.targetWorker == target)
                    {
                        __result = true;
                        return false;

                    }
                }
                else if(actorModel.actorAIState == AgentActorAIState.ENEMY)
                {
                    __result = true;
                    return false;                    
                }
            }
            return true;
        }
        public static void AgentUnit_OnClick(AgentUnit __instance)
        {
            if( __instance.model is AgentActorModel)
            {
                if((__instance.model as AgentActorModel).actorAIState != AgentActorAIState.SUPPORT &&!__instance.model.IsDead())
                {
                    CommandWindow.CommandWindow.CreateWindow(CommandType.Suppress, __instance.model);
                }
            }
        }
        

        public static bool UnitMouseEventManager_IsRightClickable(UnitMouseEventTarget target, ref bool __result)
        {
            if (target.GetCommandTargetModel() is AgentActorModel)
            {
                if ((target.GetCommandTargetModel() as AgentActorModel).actorAIState != AgentActorAIState.SUPPORT && !(target.GetCommandTargetModel() as AgentActorModel).IsDead())
                {
                    __result = true;
                    return false;
                }
            }
            return true;
        }
        public static bool AgentUnit_IsDragSelectable(AgentUnit __instance ,ref bool __result)
        {
            if (__instance.model is AgentActorModel)
            {
                if ((__instance.model as AgentActorModel).actorAIState != AgentActorAIState.SUPPORT && !__instance.model.IsDead())
                {
                    __result = false;
                    return false;
                }
            }return true;
        }
        public static bool AgentUnit_OnSelect(AgentUnit __instance)
        {
            if (__instance.model is AgentActorModel)
            {
                if ((__instance.model as AgentActorModel).actorAIState != AgentActorAIState.SUPPORT)
                {
                    __instance.model.OnClick();
                    return false;
                }
            }return true;
        }
        
       
        public static void DeployUI_Init()
        {
            /*
            string t = string.Empty;
            Transform transform1 = DeployUI.instance.sefiraList.sefiraPanels[0].script.gameObject.transform;
            if (transform1 == null)
            {
                t += "SefiraAgentSlotNull";
            }
            else if (transform1.gameObject.GetComponent<SefiraPanel>() != null)
            {
                t += "graphics";
                foreach (var item in transform1.gameObject.GetComponent<SefiraPanel>().graphics)
                {
                    t += item.gameObject.name + "     ";
                }
                t += "\n";
                t += "alterGraphics";
                foreach (var item in transform1.gameObject.GetComponent<SefiraPanel>().alterGraphics)
                {
                    t += item.gameObject.name + "     ";
                }
                t += "\n";
            }

           // t += transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().dragScript.gameObject.name + "     ";

            t += "\n";

            File.WriteAllText(Harmony_Patch.path + "/sefirasPanel盒.txt", t);*/
            SefiraPanelExpandManager.Instance.LoadinExpandPanel(DeployUI.instance.sefiraList.sefiraPanels[0].script.transform.parent);
            //TechnoUI.Instance.Open();
            /*
             string t = string.Empty;
             Transform transform1 = DeployUI.instance.sefiraList.sefiraPanels[0].script.mainRoot.GetChild(2).GetChild(0).gameObject.transform;
            if(transform1 == null)
            {
                t += "SefiraAgentSlotNull";
            }
            else if(transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().ui !=null)
            {
                t += "graphics";
                foreach (var item in transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().ui.graphics)
                {
                    t += item.gameObject.name + "     ";
                }
                t += "\n";
                t += "standalone";
                foreach (var item in transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().ui.standalone)
                {
                    t += item.gameObject.name + "     ";
                }
                t += "\n";
                t += "inverse";
                foreach (var item in transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().ui.inverse)
                {
                    t += item.gameObject.name + "     ";
                }
                t += "\n";
                t += "normal";
                foreach (var item in transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().ui.normal)
                {
                    t += item.gameObject.name + "     ";
                }
                t += "\n";
            }
           
           t += transform1.gameObject.GetComponent<DeploySefiraAgentSlot>().dragScript.gameObject.name + "     ";

            t += "\n";

            File.WriteAllText(Harmony_Patch.path + "/sefirasPanel盒.txt", t);
            // DeployUI.instance.sefiraList.sefiraPanels[0].script.creatureSlots[0].riskColor;
            /*
            string t = string.Empty;
            Queue<Transform> queue = new Queue<Transform>();
            queue.Enqueue(DeployUI.instance.sefiraList.sefiraPanels[0].script.mainRoot.GetChild(1).GetChild(0).gameObject.transform);
            while (queue.Count > 0)
            {
                Transform current = queue.Dequeue();
                //输出当前节点的名字

                int n = 0;
                for (Transform transform = current; transform != DeployUI.instance.sefiraList.sefiraPanels[0].script.mainRoot.GetChild(1).GetChild(0).gameObject.transform; transform = transform.parent)
                {
                    n++;
                }
                for (int j = 0; j < n; j++)
                {
                    t += "          ";
                }
                t += current.gameObject.name + ":";
                Component[] components = current.gameObject.GetComponents<Component>();
                foreach (Component component in components)
                {
                    t += component.ToString() + "   ";
                    if (component is Transform)
                    {
                        t += "_" + ((Transform)component).position.ToString();
                    }
                    if (component is Image)
                    {
                        if (((Image)component).sprite != null)
                        {
                            t += "      " + ((Image)component).sprite.name.ToString() +"     ";
                        }
                    }
                }

                t += "\n";
                //如果当前节点有子节点，则将其加入队列，留待以后遍历
                for (int k = 0; k < current.childCount; k++)
                {
                    queue.Enqueue(current.GetChild(k));
                }
            }
            //GameObject.Destroy(DeployUI.instance.sefiraList.sefiraPanels[0].script.mainRoot.GetChild(1).GetChild(0).GetChild(0).gameObject);
            for (int i = 0; i < DeployUI.instance.sefiraList.sefiraPanels.Count; i++)
            {
            }
            File.WriteAllText(Harmony_Patch.path + "/sefirasPanel.txt", t);*/
        }
        /*
         * 
            Queue<Transform> queue = new Queue<Transform>();
            queue.Enqueue(DeployUI.instance.sefiraList.sefiraPanels[0].script.gameObject.transform);
            while (queue.Count > 0)
            {
                Transform current = queue.Dequeue();

                if (current.GetComponent<EventTrigger>() != null)
                {
                    SefiraPanelExpandManager.Instance.PrintAllEventTriggerInfo(current.GetComponent<EventTrigger>());
                }
                for (int k = 0; k < current.childCount; k++)
                {
                    queue.Enqueue(current.GetChild(k));
                }
            }
        public static void AgentManager_OnChangeAgentSefira(string oldSefira)
        {

            File.WriteAllText(Harmony_Patch.path + "/" + oldSefira, "");
        }
        
        public static void SefiraManager_GetSefira(string str)
        {

            File.WriteAllText(Harmony_Patch.path + "/"+str,"");
        }
        
        public static void MapGraph_ActivateArea(string name, string passageGroupName)
        {

            File.WriteAllText(Harmony_Patch.path + "/" + name +"_"+passageGroupName, "");
        }
        
        
        public static void SefiraManager_OpenSefiraWithCreature(SefiraEnum sefiraEnum)
        {

            Sefira sefira = SefiraManager.instance.GetSefira(sefiraEnum);
            File.WriteAllText(Harmony_Patch.path + "/" + sefira.name + "_" + sefira.openLevel.ToString(), "");
        }*/
        public static bool UIColorManager_GetSefiraColor(Sefira sefira,ref SefiraUIColor __result)
        {
            if(sefira  == ActorManager.Instance.enemySefira)
            {
                __result = ActorManager.Instance.enemyUIColor;
                return false;
            }
            foreach (SefiraPackageData sefira_ in MapCreater.Instance.sefiraPackageDatas)
            {
                if(sefira_.sefiraEnum == sefira.sefiraEnum)
                {
                    __result = sefira_.sefiraColor;
                    return false;
                }
            }

            return true;
        }
        /*
        public static void ExpandSefiraPanel_OnClick(ExpandSefiraPanel __instance)
        {
            try
            {
                
                string t = string.Empty;
                int n = 0;
                Queue<Transform> queue = new Queue<Transform>();
                queue.Enqueue(__instance.gameObject.transform);
                while (queue.Count > 0)
                {
                    Transform current = queue.Dequeue();                    
                    for (Transform transform = current; transform == __instance.gameObject.transform; transform = transform.parent)
                    {
                        n++;
                    }
                    for (int j = 0; j < n; j++)
                    {
                        t += "  ";
                    }
                    //输出当前节点的名字
                    t += current.gameObject.name + ":";
                    Component[] components = current.gameObject.GetComponents<Component>();
                    foreach (Component component in components)
                    {
                        t += component.ToString()+ "   ";
                    }
                    t += "\n";
                    //如果当前节点有子节点，则将其加入队列，留待以后遍历
                    for (int i = 0; i < current.childCount; i++)
                    {
                        queue.Enqueue(current.GetChild(i));
                    }
                }
                File.WriteAllText(Harmony_Patch.path + "/ExpandSefiraPanel.txt", t);
            }
            catch (Exception ex)
            {
                File.WriteAllText(Harmony_Patch.path + "/ExpandSefiraPanelError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine
    }));
            }
        }
        */
        
       
        public static void ExpandUI_Awake(ExpandUI __instance)
        {
            try
            {

                //.GetPrivateField<Transform>("tempParent")
                //File.WriteAllText(Harmony_Patch.path + "/ExpandUI_Awake().txt", "");
                float yoffset = 200;
                for (int  i = 0; i < MapCreater.Instance.sefiraPackageDatas.Count; i++)
                {
                    SefiraPackageData sefira = MapCreater.Instance.sefiraPackageDatas[i];
                    GameObject gameObject = GameObject.Instantiate(__instance.panels[0].script.gameObject, __instance.panels[0].script.gameObject.transform.parent);
                    ExpandSefiraPanel newpanel = gameObject.GetComponent<ExpandSefiraPanel>();
                    __instance.panels.Add(new ExpandUI.ExpandPanelData()
                    {
                        script = newpanel,
                        sefira = sefira.sefiraEnum
                    });
                    __instance.levelData[0].containsSefra.Add(sefira.sefiraEnum);
                    __instance.conditions.Add(new ExpandUI.ExpandCondition()
                    {
                        sefira = sefira.sefiraEnum,
                        hasPreviousSefira = false,
                        hasPreviousLayer = false

                    }) ;
                    Vector3 pos = __instance.panels[0].script.gameObject.transform.position;
                    gameObject.transform.position = new Vector3(pos.x, pos.y -yoffset, pos.z);
                    //gameObject.transform.localScale *= 10;
                    gameObject.SetActive(true);
                    yoffset += 200;
                }
                //newpanel.Init((SefiraEnum)2);
            }
            catch (Exception ex)
            {
                File.WriteAllText(Harmony_Patch.path + "/ExpandUI_AwakeError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine
    }));
            }
        }
        public static void CameraMover_currentRange(CameraMover __instance, ref CameraMover.CameraMoveRange __result)
        {
            __result = new CameraMover.CameraMoveRange();
            __result.min = new Vector2(-1000, -1000);
            __result.max = new Vector2(1000, 1000);
            __result.ortho = 100;
        }
        public static IEnumerable<CodeInstruction> UnitMouseEventManager_OnPointerClick_default_Trans(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
            string text = string.Empty;
            bool firsttime = true;
            for (int i = 1; i < codes.Count; i++)
            {
              
                if (codes[i].opcode == OpCodes.Isinst && codes[i].OperandIs(typeof(CreatureModel)) && firsttime)//需要using System.Reflection.Emit
                {
                    //codes[i].operand = typeof(MonoStageSetModel);
                    CodeInstruction code = new CodeInstruction(codes[i]);
                    code.operand = typeof(MonoStageSetModel);
                    CodeInstruction code2 = new CodeInstruction(codes[i + 5]);
                    code2.opcode = OpCodes.Brtrue;
                    CodeInstruction code3 = new CodeInstruction(OpCodes.Call, typeof(AgentActorModel).GetMethod("AgentActorControlableCheck", AccessTools.all));
                    CodeInstruction code4 = new CodeInstruction(codes[i + 5]);
                    code4.opcode = OpCodes.Brtrue;
                    //CodeInstruction code3 = new CodeInstruction(codes[i + 5]);
                    //codes[i + 1].opcode = OpCodes.Brtrue;
                    codes.Insert(i - 2, codes[i - 2]);
                    codes.Insert(i - 1, codes[i]);
                    codes.Insert(i, code);
                    codes.Insert(i + 1, code2);
                    codes.Insert(i + 2, codes[i - 2]);

                    codes.Insert(i + 3, codes[i - 1]);
                    codes.Insert(i + 4, code3);
                    codes.Insert(i + 5, code4);
                    firsttime = false;
                }
                //text += codes[i].ToString() + "\n";
                /*
                //File.WriteAllText(Harmony_Patch.path + "/imhere", "");
                if (codes[i].opcode == OpCodes.Isinst && codes[i].OperandIs(typeof(CreatureModel)))//需要using System.Reflection.Emit
                {
                    File.WriteAllText(Harmony_Patch.path + "/imhere", "");
                    codes[i].operand = typeof(MonoStageSetModel);
                    //CodeInstruction code = new CodeInstruction(OpCodes.);
                    //codes.Add(codes[i]);
                }
                */
            }
            //File.WriteAllText(Harmony_Patch.path + "/imhere1.txt", text);
            //yield break;
            //return codes.AsEnumerable<CodeInstruction>()
            return codes.AsEnumerable<CodeInstruction>();
        }
        public static IEnumerable<CodeInstruction> AgentModel_Suppress_Trans(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
            string text = string.Empty;
            bool firsttime = true;
            for (int i = 1; i < codes.Count; i++)
            {
                text += codes[i].ToString() + "\n";
                if (codes[i].opcode == OpCodes.Call && codes[i].OperandIs(typeof(WorkerCommand).GetMethod("MakeSuppressCommand",AccessTools.all)) && firsttime)//需要using System.Reflection.Emit
                {
                    codes[i].operand = typeof(AgentExtraMotion).GetMethod("MakeActorSuppressWorkerCommand", AccessTools.all);
                    CodeInstruction code = new CodeInstruction(codes[i-12]);
                    codes.Insert(i - 1, code);
                    firsttime = false;
                }
               
            }
            //File.WriteAllText(Harmony_Patch.path + "/imhere1.txt", text);
            return codes.AsEnumerable<CodeInstruction>();
        }
        public static IEnumerable<CodeInstruction> SuppressWorkerCommand_Execute_Trans(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
            string text = string.Empty;
            bool firsttime = true;
            for (int i = 1; i < codes.Count; i++)
            {

                if (codes[i].opcode == OpCodes.Beq&& firsttime)//需要using System.Reflection.Emit
                {
                    //codes[i].operand = typeof(MonoStageSetModel);
                    CodeInstruction code = new CodeInstruction(codes[i+1]);
                    CodeInstruction code2 = new CodeInstruction(OpCodes.Call, typeof(AgentActorModel).GetMethod("AgentActorControlableCheck", AccessTools.all));
                    CodeInstruction code3 = new CodeInstruction(codes[i + 3]);
                    //CodeInstruction code3 = new CodeInstruction(codes[i + 5]);
                    //codes[i + 1].opcode = OpCodes.Brtrue;
                    codes.Insert(i +1, code);
                    codes.Insert(i +2, code2);
                    codes.Insert(i +3, code3);
                    firsttime = false;
                }
                //text += codes[i].ToString() + "\n";
               
            }
            //File.WriteAllText(Harmony_Patch.path + "/imhere1.txt", text);
            //yield break;
            //return codes.AsEnumerable<CodeInstruction>()
            return codes.AsEnumerable<CodeInstruction>();
        }
        public static bool CommandWindow_CreateWindow(CommandType type, UnitModel target, ref CommandWindow.CommandWindow __result)
        {

            if (type == (CommandType)3)
            {
                if (!CommandWindow.CommandWindow.CurrentWindow.IsEnabled)
                {
                    CommandWindow.CommandWindow.CurrentWindow.IsEnabled = true;
                }
                CommandWindow.CommandWindow.CurrentWindow.SetPrivateField("_currentWindowType", type);
                CommandWindow.CommandWindow.CurrentWindow.SetPrivateField("_currentTarget", target);
                Sefira sefira = (target as MonoStageSetModel).CurrentSefira;
                CommandWindow.CommandWindow.CurrentWindow.SefiraMovementUI.ActiveControl.SetActive(false);
                if (CommandWindow.CommandWindow.CurrentWindow.CurrentSefira == null || CommandWindow.CommandWindow.CurrentWindow.CurrentSefira != sefira)
                {
                    CommandWindow.CommandWindow.CurrentWindow.SetPrivateField("_currentSefira", sefira);
                }
                CommandWindow.CommandWindow.CurrentWindow.WorkScrollUp.SetActive(false);
                CommandWindow.CommandWindow.CurrentWindow.WorkScrollDown.SetActive(false);
                CommandWindow.CommandWindow.CurrentWindow.SetAgentList(type, CommandWindow.CommandWindow.CurrentWindow.CurrentSefira);
                if (CommandWindow.CommandWindow.CurrentWindow.CheckSefiraMovementEnable())
                {
                    CommandWindow.CommandWindow.CurrentWindow.SefiraMovementUI.ActiveControl.SetActive(true);
                }
                else
                {
                    CommandWindow.CommandWindow.CurrentWindow.SefiraMovementUI.ActiveControl.SetActive(false);
                }
                CommandWindow.CommandWindow.CurrentWindow.PositionPivot.anchoredPosition = CommandWindow.CommandWindow.CurrentWindow.SuppressPosition;
                CommandWindow.CommandWindow.CurrentWindow.SefiraMovementPivot.anchoredPosition = CommandWindow.CommandWindow.CurrentWindow.Position_Suppress;
                CommandWindow.CommandWindow.CurrentWindow.WorkAllocate_ActiveControl.SetActive(false);
                CommandWindow.CommandWindow.CurrentWindow.Suppress_ActiveControl.SetActive(true);

                CommandWindow.CommandWindow.CurrentWindow.CretureSuppress.SetData(target);
                CommandWindow.CommandWindow.CurrentWindow.WorkerSuppress.ActiveControl.SetActive(false);
                CommandWindow.CommandWindow.CurrentWindow.CretureSuppress.ActiveControl.SetActive(true);
                __result = CommandWindow.CommandWindow.CurrentWindow;
                return false;

            }
            return true;
        }
        public static void GlobalGameManager_InitStoryMode()
        {
            //File.WriteAllText(Harmony_Patch.path + "/GlobalGameManager_InitStoryMode.txt", "");
            MapCreater.Instance.Clear();
            MapGraph.instance.Reset();
            new GameStaticDataLoader().LoadSefiraIsolateData();
        }
        public static bool MapGraph_LoadMap(MapGraph __instance)
        {
            int n = 0;
            try
            {
                if (__instance.loaded)
                {
                    return true;
                }
                n = 1;
                if (!MapCreater.Instance.IsStaticDataLoaded())
                {
                    MapCreater.Instance.ReadPassageData();
                    MapCreater.Instance.ReadSefiraData();
                    SefiraManager.instance.Clear();
                }
                n = 2;
                //MapCreater.Instance.PostSefiraList();
                if (!MapCreater.Instance.IsRestart()&&!MapCreater.Instance.mapCreated)
                {
                    Dictionary<string, object> dic = GlobalGameManager.instance.LoadSaveFile();
                    int key = 0;
                    int key2 = 0;
                    Dictionary<int, Dictionary<string, object>> dictionary = null;
                    GameUtil.TryGetValue<Dictionary<int, Dictionary<string, object>>>(dic, "dayList", ref dictionary);
                    GameUtil.TryGetValue<int>(dic, "lastDay", ref key);
                    n = 3;
                    Dictionary<string, object> dictionary2 = null;
                    n = 4;
                    if (dictionary.TryGetValue(key, out dictionary2))
                    {
                        Dictionary<string, object> data = dictionary2;
                        Dictionary<string, object> dic2 = null;
                        if (GameUtil.TryGetValue<Dictionary<string, object>>(data, "mapData", ref dic2))
                        {
                            MapCreater.Instance.LoadData(dic2);
                        }
                    }
                    n = 5;
                }
                MapCreater.Instance.MakeSefira();
                __instance.GetType().GetMethod("set_loaded", AccessTools.all).Invoke(__instance, new object[] { true });
                Notice.instance.Observe(NoticeName.FixedUpdate, __instance);
                Notice.instance.Observe(NoticeName.OnStageEnd, __instance);
                Notice.instance.Send(NoticeName.LoadMapGraphComplete, new object[0]);
                return false;
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/MapGraph_LoadMap.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine,
                    n.ToString()
    })) ;
            }


            /*
            string path = Harmony_Patch.path+ "/ChangedPassage.txt";
            if (!File.Exists(path))
            {
                TextAsset textAsset = Resources.Load<TextAsset>("xml/MapGraph_final2");
                File.WriteAllText(path, textAsset.text);
            }
            string xml = File.ReadAllText(path);
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xml);
            XmlNode nodeRoot = xmlDocument.SelectSingleNode("/map_graph/node_list");
            XmlNode edgeRoot = xmlDocument.SelectSingleNode("/map_graph/edge_list");
            __instance.LoadMap(nodeRoot, edgeRoot);
            */
            return true;

        }
        public static void MapGraph_Reset()
        {
            MapCreater.Instance.Reset();
        }
        public static void GameManager_StartGame()
        {
            SectionManager.Instance.OnStageStart();
            MakeDarkEffect.LoadDictData();
            
            List<PassageObjectModel> list = new List<PassageObjectModel>();
            List<string> strings = new List<string>();
            foreach (Sefira sefira in PlayerModel.instance.GetOpenedAreaList())
            {
                foreach (PassageObjectModel passageObjectModel in sefira.passageList)
                {
                 /*  
                    if (!strings.Contains(passageObjectModel.GetSrc()))
                    {
                        strings.Add(passageObjectModel.GetSrc());
                        File.WriteAllText(Harmony_Patch.path + "/"+ passageObjectModel.GetSrc().Split('/')[passageObjectModel.GetSrc().Split('/').Length-1] + ".txt", SefiraMapLayer.instance.GetPassageObject(passageObjectModel).gameObject.GetAllObject());

                    }
                    bool flag = passageObjectModel.isActivate && passageObjectModel.GetPassageType() == PassageType.HORIZONTAL && !(SefiraMapLayer.instance.GetPassageObject(passageObjectModel) == null) && SefiraMapLayer.instance.GetPassageObject(passageObjectModel).type != SpaceObjectType.HUBSHORT;
                    if (flag)
                    {
                        MakeDarkEffect.MakeEffect(passageObjectModel);
                    }*/
                }
            }
            
            //Harmony_Patch.MapTest();
            for (int i = 0; i < 3; i++)
            {
                MonoStageSetManager.instance.BuildMonoStageSet(new LcIdLong("test", 10000L), MapGraph.instance.GetCreatureRoamingPoint(), 0);
            }
            BulletExtraManager.Instance.MakeNewBulletSlot();
        }
        public static void MapTest()
        {

            try
            {
                int num = 0;
                string text = string.Empty;
                foreach (PassagesAndElevatorBetweenFloors stuffing in MapCreater.Instance.sefira[0].specialrooms)
                {
                    foreach (SpecialRoomData gapData in stuffing.specialRoomDatas)
                    {
                        GameObject gameObject = new GameObject("");
                        gameObject.AddComponent<SpriteRenderer>();
                        Texture2D texture2D = new Texture2D(2, 2);
                        texture2D = Texture2D.whiteTexture;
                        Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f));
                        gameObject.transform.localScale = new Vector3(gapData.room.lenth, gapData.room.ceilingOffset + gapData.room.floorOffset);
                        gameObject.transform.localScale *= 20;
                        gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
                        gameObject.GetComponent<SpriteRenderer>().sortingOrder = 999999;
                        gameObject.GetComponent<SpriteRenderer>().color = Color.green;
                        //gameObject.transform.SetParent(EffectLayer.currentLayer.transform.parent.parent);
                        gameObject.transform.position = new Vector3(gapData.room.position - 60, -gapData.RelativePositionY - gapData.room.floorOffset + (gapData.room.ceilingOffset + gapData.room.floorOffset) / 2, 0);
                        gameObject.SetActive(true);
                    }
                }
                File.WriteAllText(Harmony_Patch.path + "/Gaps.txt", text);
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/GapMark.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
                }));
            }
            try
            {
                int num = 0;
                string text = string.Empty;
                foreach (PassagesAndElevatorBetweenFloors stuffing in MapCreater.Instance.sefira[0].specialrooms)
                {
                    foreach (GapData gapData in stuffing.gaps)
                    {
                        num++;
                        text += stuffing.downfloor.ToString() + "_" + num.ToString() + gapData.ToString() + "\n";

                        //File.WriteAllText(Harmony_Patch.path + "/Gap"+num.ToString()+".txt", gapData.ToString());
                        GameObject gameObject = new GameObject("");
                        gameObject.AddComponent<SpriteRenderer>();
                        Texture2D texture2D = new Texture2D(2, 2);
                        texture2D = Texture2D.whiteTexture;
                        Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f));
                        gameObject.transform.localScale = new Vector3(gapData.wide, gapData.hight);
                        gameObject.transform.localScale *= 20;
                        gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
                        gameObject.GetComponent<SpriteRenderer>().sortingOrder = 999999;
                        //gameObject.transform.SetParent(EffectLayer.currentLayer.transform.parent.parent);
                        gameObject.transform.position = new Vector3(gapData._Xoffset - 60, -gapData._Yoffset, 0);
                        gameObject.SetActive(true);
                    }
                }
                File.WriteAllText(Harmony_Patch.path + "/Gaps.txt", text);
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/GapMark.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
                }));
            }
            try
            {
                int num = 0;
                string text = string.Empty;
                foreach (CreatedSefiraFloor stuffing in MapCreater.Instance.sefira[0].floors)
                {
                    foreach (PassageData gapData in stuffing.passageDatas)
                    {
                        num++;
                        //text += stuffing.downfloor.ToString() + "_" + num.ToString() + gapData.ToString() + "\n";

                        //File.WriteAllText(Harmony_Patch.path + "/Gap"+num.ToString()+".txt", gapData.ToString());
                        GameObject gameObject = new GameObject("");
                        gameObject.AddComponent<SpriteRenderer>();
                        Texture2D texture2D = new Texture2D(2, 2);
                        texture2D = Texture2D.whiteTexture;
                        Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f));
                        gameObject.transform.localScale = new Vector3(gapData.lenth, gapData.ceilingOffset + gapData.floorOffset);
                        gameObject.transform.localScale *= 20;
                        gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
                        gameObject.GetComponent<SpriteRenderer>().sortingOrder = 999999;
                        gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                        //gameObject.transform.SetParent(EffectLayer.currentLayer.transform.parent.parent);
                        gameObject.transform.position = new Vector3(gapData.position - 60, -stuffing.position - gapData.floorOffset + (gapData.ceilingOffset + gapData.floorOffset) / 2, 0);
                        gameObject.SetActive(true);
                    }
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/GapMark.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
                }));
            }
        }
        public static void LoadMp3Changer()
        {
            foreach (Assembly assembly in Add_On.instance.AssemList)
            {
                if (assembly.GetName().Name == "mp3")
                {
                    foreach (Type type in assembly.GetTypes())
                    {
                        if (type.Name == "Harmony_Patch")
                        {
                            Harmony_Patch.Mp3Loader = Activator.CreateInstance(type);
                            Harmony_Patch.Mp3ToWav = type.GetMethod("Mp3ToWav");
                            return;
                        }
                    }
                    return;
                }
            }
            foreach (Type type in Assembly.LoadFile(Harmony_Patch.path + "/AudioClip/mp3.dll").GetTypes())
            {
                if (type.Name == "Harmony_Patch")
                {
                    Harmony_Patch.Mp3Loader = Activator.CreateInstance(type);
                    Harmony_Patch.Mp3ToWav = type.GetMethod("Mp3ToWav");
                }

            }
            Add_On.instance.AssemList.Add(Assembly.LoadFile(Harmony_Patch.path + "/AudioClip/mp3.dll"));
        }

        public static void LoadTexture()
        {
            Dictionary<string, Texture2D> dic = new Dictionary<string, Texture2D>();
            IEnumerator enumerator = Directory.GetFiles(Harmony_Patch.path + "/Image").GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    object current = enumerator.Current;
                    string file = (string)current;
                    if (Path.GetExtension(file)?.ToLower() ==".png")
                    {
                        Texture2D texture2D = new Texture2D(2, 2);
                        texture2D.LoadImage(File.ReadAllBytes(file));
                        dic.Add(Path.GetFileNameWithoutExtension(file), texture2D);
                    }
                }
            }
            finally
            {
                IDisposable disposable3;
                if ((disposable3 = (enumerator as IDisposable)) != null)
                {
                    disposable3.Dispose();
                }
            }
            Harmony_Patch.textures = dic;
            /*
            DirectoryInfo[] directories = new DirectoryInfo(Harmony_Patch.path + "/Image").GetDirectories();
            foreach (DirectoryInfo directoryInfo in directories)
            { 
                foreach (string file in Directory.GetFiles(folderPath))
                {
                    if (Array.Exists(imageExtensions, ext => ext.Equals(Path.GetExtension(file), StringComparison.OrdinalIgnoreCase)))
                    {
                        imageFiles.Add(file);
                    }
                }
                IEnumerator enumerator = xmlNodeList.GetEnumerator();
                try
                {
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        string key = xmlNode.Attributes.GetNamedItem("Name").InnerText;
                        Sprite image = Sprite.
                            XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("Type");
                        List<SefiraMessage> list = new List<SefiraMessage>();
                        IEnumerator enumerator2 = xmlNodeList2.GetEnumerator();
                        try
                        {
                            while (enumerator2.MoveNext())
                            {
                                object obj2 = enumerator2.Current;
                                XmlNode xmlNode2 = (XmlNode)obj2;
                                int t = int.Parse(xmlNode2.Attributes.GetNamedItem("Num").InnerText);
                                IEnumerator enumerator3 = xmlNode2.SelectNodes("Item").GetEnumerator();
                                try
                                {
                                    while (enumerator3.MoveNext())
                                    {
                                        object obj3 = enumerator3.Current;
                                        XmlNode xmlNode3 = (XmlNode)obj3;
                                        int d = int.Parse(xmlNode3.Attributes.GetNamedItem("ID").InnerText);
                                        string innerText = xmlNode3.Attributes.GetNamedItem("Desc").InnerText;
                                        SefiraMessage item = new SefiraMessage(t, d, innerText);
                                        list.Add(item);
                                    }
                                }
                                finally
                                {
                                    IDisposable disposable;
                                    if ((disposable = (enumerator3 as IDisposable)) != null)
                                    {
                                        disposable.Dispose();
                                    }
                                }
                            }
                        }
                        finally
                        {
                            IDisposable disposable2;
                            if ((disposable2 = (enumerator2 as IDisposable)) != null)
                            {
                                disposable2.Dispose();
                            }
                        }
                        dictionary.Add(key, list);
                    }
                }
                finally
                {
                    IDisposable disposable3;
                    if ((disposable3 = (enumerator as IDisposable)) != null)
                    {
                        disposable3.Dispose();
                    }
                }
            }
            //Harmony_Patch.BlackFilter = texture2D;*/
        }
        public static AudioClip Mp3ToWave(string path)
        {
            return (AudioClip)Harmony_Patch.Mp3ToWav.Invoke(Harmony_Patch.Mp3Loader, new object[]
            {
                path
            });
        }
        public static MethodInfo Mp3ToWav;
        public static Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>() ;
        public static object Mp3Loader;

        public static string path;

    }

    public class Harmony_Patch2
    {
        public Harmony_Patch2()
        {
            int i = 0;
            try
            {
                //new Harmony("xxx").PatchAll(typeof(Harmony_Patch));
                Harmony_Patch.path = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().CodeBase).Path));
                HarmonyInstance harmonyInstance = HarmonyInstance.Create("Harmony_Patch2");
                #region 失去Sefira的部门适配
                MethodInfo method = typeof(Harmony_Patch2).GetMethod("WorkerSpriteManager_GetSefiraSymbol");
                harmonyInstance.Patch(typeof(WorkerSpriteManager).GetMethod("GetSefiraSymbol", new Type[]
                {
                    typeof(SefiraEnum),
                    typeof(int)
                }), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch2).GetMethod("SefiraName_GetSefiraByEnum");
                harmonyInstance.Patch(typeof(SefiraName).GetMethod("GetSefiraByEnum", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch2).GetMethod("SefiraName_GetLocalizingSefiraName");
                harmonyInstance.Patch(typeof(SefiraName).GetMethod("GetLocalizingSefiraName", AccessTools.all), new HarmonyMethod(method), null, null);
                method = typeof(Harmony_Patch2).GetMethod("SefiraName_GetSefiraEnum");
                harmonyInstance.Patch(typeof(SefiraName).GetMethod("GetSefiraEnum", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch2).GetMethod("UIColorManager_GetDisabledRoomColor");
                harmonyInstance.Patch(typeof(UIColorManager).GetMethod("GetDisabledRoomColor", AccessTools.all), new HarmonyMethod(method), null, null);

                method = typeof(Harmony_Patch2).GetMethod("ExpandUI_TryOpenSefira");
                harmonyInstance.Patch(typeof(ExpandUI).GetMethod("TryOpenSefira", new Type[]
                {
                    typeof(SefiraEnum)
                }), new HarmonyMethod(method), null, null);
                method = typeof(Harmony_Patch2).GetMethod("SefiraManager_Init_Pos");
                harmonyInstance.Patch(typeof(SefiraManager).GetMethod("Init", AccessTools.all), null, new HarmonyMethod(method), null);

                method = typeof(Harmony_Patch2).GetMethod("SefiraManager_Init_Pre");
                harmonyInstance.Patch(typeof(SefiraManager).GetMethod("Init", AccessTools.all), new HarmonyMethod(method), null, null);
                #endregion
            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.dataPath + "/BaseMods/HP2error_LCPD.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine,
                    i.ToString()
    }));
            }
        }
        public static bool ExpandUI_TryOpenSefira(ExpandUI __instance, SefiraEnum sefira)
        {
            if (MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira) != null)
            {
                __instance.SetPrivateField("_selectedSefira", sefira);
                StoryUI.CharacterVar characterVar = null;
                string text = string.Empty;

                SefiraUIColor sefiraColor = UIColorManager.instance.GetSefiraColor(sefira);
                foreach (ColorMultiplier colorMultiplier in __instance.buttonColorMultiplier)
                {
                    if (sefiraColor != null)
                    {
                        colorMultiplier.Init(sefiraColor.imageColor);
                    }
                }
                if (characterVar != null)
                {
                }
                else
                {
                    text = string.Format(LocalizeTextDataModel.instance.GetText("expend_default"), LocalizeTextDataModel.instance.GetTextAppend(new string[]
                    {
                        SefiraName.GetSefiraByEnum(sefira),
                        "Name"
                    }));
                    __instance.diaglogUI.gameObject.SetActive(true);
                    __instance.diaglogUI.gameObject.GetComponent<UIController>().Show();
                    __instance.diaglogUI.dialogueDisplay.OnOffBlink(false);
                    __instance.diaglogUI.Speak(null, text);
                    __instance.diaglogUI.SkipSentence();
                }
                return false;
            }
            return true;

        }
        public static bool WorkerSpriteManager_GetSefiraSymbol(SefiraEnum sefira, int level, ref Sprite __result)
        {
            if (sefira == (SefiraEnum)13)
            {
                __result = WorkerSpriteManager.instance.SefiraSymbol[0];
                return false;
            }
            else if (MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira) != null)
            {
                __result = WorkerSpriteManager.instance.SefiraSymbol[0];
                return false;
            }
            return true;
        }
        public static bool UIColorManager_GetDisabledRoomColor(SefiraEnum sefira, ref Color __result)
        {
            if (sefira == (SefiraEnum)13)
            {
                __result = UIColorManager.instance.orange;
                return false;
            }
            else if (MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira) != null)
            {
                SefiraPackageData sefiraPackageData = MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira);
                if (sefiraPackageData.DisabledColor != null)
                {
                    __result = MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira).DisabledColor;
                }
                else
                {
                    __result = UIColorManager.instance.GetDisabledRoomColor(SefiraName.GetSefiraEnum(sefiraPackageData.ActSefiraName));
                }
                return false;
            }
            return true;
        }
        public static bool SefiraName_GetLocalizingSefiraName(SefiraEnum sefira, ref string __result)
        {
            if (sefira == (SefiraEnum)13)
            {
                __result = LocalizeTextDataModel.instance.GetText("malkuth_name");
                return false;
            }
            else if (MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira) != null)
            {
                __result = LocalizeTextDataModel.instance.GetText(MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira).sefiraName.ToLower() + "_name");
                return false;
            }
            return true;
        }
        public static bool SefiraName_GetSefiraByEnum(SefiraEnum sefira, ref string __result)
        {
            if (sefira == (SefiraEnum)13)
            {
                __result = LocalizeTextDataModel.instance.GetText("malkuth_name");
                return false;
            }
            else if (MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira) != null)
            {
                __result = MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraEnum == sefira).sefiraName;
                return false;
            }
            return true;
        }
        public static bool SefiraName_GetSefiraEnum(string name, ref SefiraEnum __result)
        {
            if (name == "14" || name == "Enemy")
            {
                __result = (SefiraEnum)13;
                return false;
            }
            else if (MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraName == name) != null)
            {
                __result = MapCreater.Instance.sefiraPackageDatas.Find(x => x.sefiraName == name).sefiraEnum;
                return false;
            }
            else if (MapCreater.Instance.sefiraPackageDatas.Find(x => SefiraManager.instance.GetSefira(x.sefiraEnum).indexString == name) != null)
            {
                __result = MapCreater.Instance.sefiraPackageDatas.Find(x => SefiraManager.instance.GetSefira(x.sefiraEnum).indexString == name).sefiraEnum;
                return false;
            }
            return true;
        }
        public static void SefiraManager_Init_Pre(SefiraManager __instance)
        {
                __instance.sefiraIndexMax = 13;
        }
        public static void SefiraManager_Init_Pos(SefiraManager __instance)
        {
            Dictionary<SefiraEnum, Sefira> sefiradic = __instance.GetPrivateField<Dictionary<SefiraEnum, Sefira>>("_sefiraDic");
            ActorManager.Instance.MakeEmemySefiraInfo();
            __instance.sefiraList.Add(ActorManager.Instance.enemySefira);
            sefiradic.Add((SefiraEnum)13, ActorManager.Instance.enemySefira);

            foreach (SefiraPackageData sefiraPackageData in MapCreater.Instance.sefiraPackageDatas)
            {

                    Sefira _sefira = new Sefira(sefiraPackageData.sefiraName, (int)sefiraPackageData.sefiraEnum + 1, ((int)sefiraPackageData.sefiraEnum + 1).ToString(), sefiraPackageData.sefiraEnum);
                    __instance.sefiraList.Add(_sefira);
                    sefiradic.Add(_sefira.sefiraEnum, _sefira);
            }
            __instance.sefiraIndexMax = __instance.sefiraList.Count;

        }
    }
}

namespace ExtraDataSaveTool 
{
    public class LCOmegaSaver
    {
        public static Dictionary<string, object> GetStateSaveData()
        {
            return new Dictionary<string, object>
        {
            {
                "OmegaSaveInnerVer",
                "ver1"
            },
            {
                "day",
               PlayerModel.instance.GetDay()
            },
            {
                "money",
               MoneyModel.instance.GetSaveData()
            },
            {
                "agents",
               AgentManager.instance.GetSaveData()
            },
            {
                "creatures",
               CreatureManager.instance.GetSaveData()
            },
            {
                "playerData",
               PlayerModel.instance.GetSaveData()
            },
            {
                "sefiras",
                MapCreater.Instance.GetSefiraSaveData()
            },
            {
                "saveState",
                GlobalGameManager.instance.saveState
            },
            {
                "agentName",
               AgentNameList.instance.GetSaveData()
            },
            {
                "mapData",
               MapCreater.Instance.GetSaveData()
            }
        };
        }
        public static void LoadData() 
        {
            Dictionary<string, object> dic = LCOmegaSaver.LoadSaveFile();
        }
        public static void LoadDay(Dictionary<string, object> data)
        {
            Dictionary<string, object> dic = null;
           // int dayFromSaveData = LCOmegaSaver.GetDayFromSaveData(data);
            GameUtil.TryGetValue<Dictionary<string, object>>(data, "mapData", ref dic);
            MapCreater.Instance.LoadData(dic);
        }
        private static int GetDayFromSaveData(Dictionary<string, object> dayData)
        {
            int result = -1;
            string a = "old";
            GameUtil.TryGetValue<string>(dayData, "saveInnerVer", ref a);
            if (a != "old")
            {
                GameUtil.TryGetValue<int>(dayData, "day", ref result);
            }
            return result;
        }
        public static void SaveData(bool saveCheckPoint = false)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("OmegaSaveVer", "ver1");
            int day =PlayerModel.instance.GetDay();
            dictionary.Add("lastDay", day);
            Dictionary<int, Dictionary<string, object>> dictionary2 = new Dictionary<int, Dictionary<string, object>>();
            Dictionary<string, object> saveDayData = LCOmegaSaver.GetStateSaveData();
            dictionary2.Add(PlayerModel.instance.GetDay(), saveDayData);
            if (saveCheckPoint)
            {
                Dictionary<string, object> value = saveDayData;
                dictionary.Add("checkPointDay", day + 10000);
                dictionary2.Add(day + 10000, value);
            }
            else
            {
                Dictionary<string, object> dic = LCOmegaSaver.LoadSaveFile();
                int num = 0;
                Dictionary<string, object> value2 = null;
                Dictionary<int, Dictionary<string, object>> dictionary3 = null;
                if (GameUtil.TryGetValue<int>(dic, "checkPointDay", ref num) &&GameUtil.TryGetValue<Dictionary<int, Dictionary<string, object>>>(dic, "dayList", ref dictionary3) && dictionary3.TryGetValue(num, out value2))
                {
                    dictionary.Add("checkPointDay", num);
                    dictionary2.Add(num, value2);
                }
            }
            dictionary.Add("dayList", dictionary2);
           SaveUtil.WriteSerializableFile(LCOmegaSaver.saveFileName, dictionary);
        }
        public static Dictionary<string, object> LoadSaveFile()
        {
            return SaveUtil.ReadSerializableFile(LCOmegaSaver.saveFileName);
        }
        public static string saveFileName;
    }
}
namespace Tools
{
    public static class ObjectTool
    {
        public static string GetAllObject(this GameObject gameObject,int num =0) 
        {
            string result = string.Empty;
            for (int i = 0; i < num; i++)
            {
                result += "         ";
            }
            result += gameObject.name;
            foreach(Component x in gameObject.GetComponents<Component>())
            {
                result += "|"+x.GetType().Name;
            }
            result +="\n";
            for (int i = 0; i < gameObject.transform.childCount; i++)
            {
                result+= gameObject.transform.GetChild(i).gameObject.GetAllObject(num+1);
            }
            return result;
        }
    }
    public static class AgentExtraMotion
    {
        public static void FinishCheck(this AgentModel agentModel)
        {
            if (agentModel.GetPrivateField<AgentAIState>("_state") == (AgentAIState)11)
            {
                agentModel.SetPrivateField("_state", AgentAIState.IDLE);
                agentModel.GetUnit().SelectIconDisable();
                agentModel.target = null;
                agentModel.targetWorker = null;
                agentModel.SetTargetMonoStageSet(null);
            }
        }
        public static void CheckStageSet(this AgentModel agentModel, MonoStageSetModel target)
        {
            int i = 0;
            try
            {

                if (agentModel.IsCrazy() || agentModel.unconAction != null)
                {
                    return;
                }
                i = 1;
                if (agentModel.GetState() == (AgentAIState)11 && agentModel.GetCurrentCommand() is SuppressWorkerCommand && agentModel.TargetMonoStageSet() == target)
                {
                    return;
                }
                i = 2;
                agentModel.GetPrivateField<WorkerCommandQueue>("commandQueue").SetAgentCommand(AgentExtraMotion.MakeCheckSetCommand(target));
                agentModel.SetPrivateField("_state", (AgentAIState)11);
                agentModel.SetTargetMonoStageSet(target);
                agentModel.GetUnit().SelectIconForcelyEnable();
                i = 3;
                Notice.instance.Send(NoticeNameExtra.CheckStageSet, new object[]
                {
            target
                });
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/agentModelCheckError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
    }));
            }
        }
        public static void SuppressMonoStageSetModel(this AgentModel agentModel, MonoStageSetModel target)
        {
            agentModel.SetPrivateField("state", AgentAIState.SUPPRESS_OBJECT);
            agentModel.GetPrivateField<WorkerCommandQueue>("commandQueue").SetAgentCommand(WorkerCommand.MakeSuppressCommand(target));
            agentModel.SetTargetMonoStageSet(target);
            agentModel.GetUnit().SelectIconForcelyEnable();
        }
        public static WorkerCommand MakeCheckSetCommand(MonoStageSetModel targetObject)
        {
            return new CheckSetWorkerCommand(targetObject);
        }
        public static WorkerCommand MakeActorSuppressWorkerCommand(AgentModel model,UnitModel target)
        {
            if (model is AgentActorModel)
            {
                return (model as AgentActorModel).script.GetSuppressCommand(target);
            }
            else
            {
                return  WorkerCommand.MakeSuppressCommand(target);
            }
        }
        public static MonoStageSetModel TargetMonoStageSet(this AgentModel agentModel)
        {
            MonoStageSetModel mono;
            if (AgentExtraMotion.AgentTargetStageSetList.TryGetValue(agentModel, out mono))
            {
                return mono;
            }
            else
            {
                return null;
            }
        }
        public static void SetTargetMonoStageSet(this AgentModel agentModel, MonoStageSetModel model)
        {
            if (AgentExtraMotion.AgentTargetStageSetList.ContainsKey(agentModel))
            {
                AgentExtraMotion.AgentTargetStageSetList[agentModel] = model;
            }
            else
            {
                AgentExtraMotion.AgentTargetStageSetList.Add(agentModel, model);
            }
        }
        public static Dictionary<AgentModel, MonoStageSetModel> AgentTargetStageSetList = new Dictionary<AgentModel, MonoStageSetModel>();
    }
    public class NoticeNameExtra
    {

        public static string CheckStageSet = "CheckStageSet";

        public static string AddStageSet = "AddStageSet";

    }
    public static class CodeInstructionTool
    {
        public static PassageData Copy(this PassageData passage)
        {
            PassageData result = new PassageData
            {
                type = passage.type,
                id = passage.id,
                scr = passage.scr,
                lenth = passage.lenth,
                height = passage.height,
                rabbit = passage.rabbit,
                wallheight = passage.wallheight,
                groundheight = passage.groundheight,
                scale = passage.scale,
                nodeRelativePositionY = passage.nodeRelativePositionY,
                nodeRelativePositionX = new List<float>(passage.nodeRelativePositionX.ToArray()),
                centerIndex = passage.centerIndex,
                iselehub = passage.iselehub,

                spRoom = passage.spRoom,

                skipable = passage.skipable,

                floorOffset = passage.floorOffset,
                ceilingOffset = passage.ceilingOffset,

                neededPositions = new List<float>(passage.neededPositions.ToArray()),
                neededPositionsTopOrBottom = new List<string>(passage.neededPositionsTopOrBottom.ToArray()),
                //rightelevatorIndex = passage.rightelevatorIndex,
                //leftelevatorIndex = passage.leftelevatorIndex,
                DoorL = passage.DoorL,
                DoorR = passage.DoorR,
                elevator = passage.elevator
            };
            return result;
        }

        public static bool IsInteger(Type type)
        {
            if (type == null)
            {
                return false;
            }
            TypeCode typeCode = Type.GetTypeCode(type);
            return typeCode - TypeCode.SByte <= 7;
        }
        public static bool IsNumber(Type type)
        {
            return CodeInstructionTool.IsInteger(type) || CodeInstructionTool.IsFloatingPoint(type);
        }
        public static bool IsFloatingPoint(Type type)
        {
            if (type == null)
            {
                return false;
            }
            TypeCode typeCode = Type.GetTypeCode(type);
            return typeCode - TypeCode.Single <= 2;
        }
        public static void AddListener(this Component obj, EventTriggerType eventTriggerType, UnityAction<BaseEventData> callback)
        {
            EventTrigger trigger = obj.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = obj.gameObject.AddComponent<EventTrigger>();
            }
            List<EventTrigger.Entry> entries = trigger.triggers;
            if (entries == null)
            {
                entries = new List<EventTrigger.Entry>();
            }
            EventTrigger.Entry entry = new EventTrigger.Entry();
            bool isExist = false;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].eventID == eventTriggerType)
                {
                    entry = entries[i];
                    isExist = true;
                }
            }
            entry.callback.AddListener(callback);
            if (!isExist)
            {
                trigger.triggers.Add(entry);
            }
        }
        public static bool OperandIs(this CodeInstruction code, object value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }
            if (code.operand == null)
            {
                return false;
            }
           
            return object.Equals(code.operand, value);
        }

    }
    public class UIBlockingDetector : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetMouseButtonDown(0)) // 点击时检测
            {
                PointerEventData pointerData = new PointerEventData(EventSystem.current);
                pointerData.position = Input.mousePosition;

                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, results);

                if (results.Count > 0)
                {
                    string log = "点击位置UI层级:\n";
                    for (int i = 0; i < results.Count; i++)
                    {
                        log += $"{i + 1}. {results[i].gameObject.name}\n";
                    }
                    File.WriteAllText(Harmony_Patch.path + "/log.txt", log);
                }
            }
        }
    }
    public static class Extension
    {
        // Token: 0x06000064 RID: 100 RVA: 0x00005314 File Offset: 0x00003514
        public static T GetPrivateField<T>(this object instance, string fieldname)
        {
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
            return (T)((object)instance.GetType().GetField(fieldname, bindingAttr).GetValue(instance));
        }

        // Token: 0x06000065 RID: 101 RVA: 0x0000533C File Offset: 0x0000353C
        public static void SetPrivateField(this object instance, string fieldname, object value)
        {
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
            instance.GetType().GetField(fieldname, bindingAttr).SetValue(instance, value);
        }
        public static void SetPrivateField(this object instance,Type type, string fieldname, object value)
        {
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
            type.GetField(fieldname, bindingAttr).SetValue(instance, value);
        }
        // Token: 0x06000066 RID: 102 RVA: 0x00005360 File Offset: 0x00003560
        public static T CallPrivateMethod<T>(this object instance, string name, params object[] param)
        {
            BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
            return (T)((object)instance.GetType().GetMethod(name, bindingAttr).Invoke(instance, param));
        }

        // Token: 0x06000067 RID: 103 RVA: 0x0000538C File Offset: 0x0000358C
        public static T CallPrivateStaticMethod<T>(this object instance, string name, params object[] param)
        {
            BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.NonPublic;
            return (T)((object)instance.GetType().GetMethod(name, bindingAttr).Invoke(null, param));
        }
    }
   
}
namespace BlackPassage
{
    
  

    public class MapCreater
    {
        public void PostSefiraList()
        {

            string text = string.Empty;
            for (int i = 0; i < SefiraManager.instance.sefiraList.Count; i++)
            {
                text += SefiraManager.instance.sefiraList[i].name + ";" + SefiraManager.instance.sefiraList[i].indexString + ";" + SefiraManager.instance.sefiraList[i].index + "\n";
            }
            File.WriteAllText(Harmony_Patch.path + "/List.txt", text);
        }
        public void Init()
        {

        }
        public void Reset()
        {
            this.mapLoaded = false;
        }
        public bool IsStaticDataLoaded()
        {
            return this.loaded;
        }
        public void Clear()
        {
            this.mapLoaded = false;
            this.sefira = new SefiraCreatedMap();
            this.mapCreated = false;
            this.restart = true;
            foreach(SefiraObject sefiraobject in this.curtSefiraObjects)
            {
                sefiraobject.Clear();
            }
        }
        public bool IsRestart()
        {
            return this.restart;
        }
        public void MakeSefiraTest()
        {
            if (this.mapLoaded)
            {
                return;
            }
            SefiraManager.instance.Clear();
            this.sefira.Clear();
            this.PostSefiraList();
            this.CreateSefiraMap(120, 90, this.sefiraPackageDatas[0]);
            this.Translate(MapCreater.Instance.sefira, new Vector3(0, 0, 0));
            this.mapLoaded = true;
           // SectionManager.Instance.EnableSections(MapCreater.Instance.sefira[0]);
        }
        public void MakeSefira()
        {
            if (this.mapLoaded)
            {
                return;
            }
            if (!this.mapCreated)
            {
                if (this.sefira.Count==0)
                {
                    this.CreateSefiraMap(120, 90, this.sefiraPackageDatas[0]);
                }

            }
            if(sefira.Count>1)
            {
                File.WriteAllText(Harmony_Patch.path + "/Error.txt", "");
            }
            this.Translate(MapCreater.Instance.sefira, new Vector3(0, 0, 0));
            this.mapLoaded = true;
            //SectionManager.Instance.EnableSections(MapCreater.Instance.sefira[0]);
        }
        public void LoadMapObject()
        {
            int n = 0;
            try
            {
                n = 1;
                foreach (CreatedSefiraPackage createdSefira in this.sefira)
                {
                    if (createdSefira.Sefira == null) 
                    {
                        File.WriteAllText(Harmony_Patch.path + "/SefiraError.txt", "");
                    }
                    SefiraObject sefiraObject = new GameObject("_Sefira_" + createdSefira.Sefira.name).AddComponent<SefiraObject>();
                    n = 2;
                    sefiraObject.gameObject.SetActive(true);
                    n = 3;
                    sefiraObject.gameObject.transform.SetParent(SefiraMapLayer.instance.sefiras[0].gameObject.transform.parent);
                    n = 4;
                    string name = createdSefira.Sefira.indexString;
                    sefiraObject.sefiraName = name;
                    List<SefiraObject> sefiraObjects = SefiraMapLayer.instance.sefiras.ToList();
                    n = 5;
                    sefiraObjects.Add(sefiraObject);
                    this.curtSefiraObjects.Add(sefiraObject);
                    SefiraMapLayer.instance.sefiras = sefiraObjects.ToArray();
                    n = 6;
                }
                n = 5;
                Dictionary<string, SefiraObject> dic = new Dictionary<string, SefiraObject>();
                foreach (SefiraObject sefiraObjectitem in SefiraMapLayer.instance.sefiras)
                {
                    dic.Add(sefiraObjectitem.sefiraName, sefiraObjectitem);
                }
                n = 6;
                SefiraMapLayer.instance.GetType().GetField("sefiraDic", AccessTools.all).SetValue(SefiraMapLayer.instance, dic);
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/LoadMapObject.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
                }));
            }
        }
        public void ClearMapObject()
        {
            List<SefiraObject> sefiraObjects = SefiraMapLayer.instance.sefiras.ToList();
            foreach (SefiraObject sefiraObject in this.curtSefiraObjects)
            {
                if(sefiraObjects.Contains(sefiraObject))
                {
                    sefiraObjects.Remove(sefiraObject);
                    GameObject.Destroy(sefiraObject.gameObject);

                }
            }
            SefiraMapLayer.instance.sefiras = sefiraObjects.ToArray();
            this.curtSefiraObjects.Clear();
        }
        public void CreateSefiraMap(int maxLenth,int maxheight, SefiraPackageData sefiraPackageData)
        {
            this.mapCreated = true;
            int n = 0;
            try
            {
                List<PassageData> needyPassages = new List<PassageData>()
                {
                    this.IsolateRoom.Copy(),
                    this.IsolateRoom.Copy(),
                    this.IsolateRoom.Copy(),
                    this.IsolateRoom.Copy(),
                };
                CreatedSefiraPackage sefirapackage = new CreatedSefiraPackage();
                sefirapackage.Sefira = SefiraManager.instance.GetSefira(sefiraPackageData.sefiraEnum);
                sefirapackage.SefiraEnum = sefiraPackageData.sefiraEnum;
                int needycount = 0;
                bool hasSefira = false;
                float height = 0;
                int floornum = 0;
                bool build = false;
                List<PassageData> elevators = new List<PassageData>();
                do
                {
                    floornum++;
                    float lenth = 0;
                    CreatedSefiraFloor floor = new CreatedSefiraFloor();
                    floor.position = height;
                    //height += this.Ygapdistance;
                    floor.floor = floornum;
                    while (lenth < maxLenth)
                    {
                        if (!hasSefira && height > maxheight / 2)
                        {
                            List<PassageData> list = new List<PassageData>();
                            foreach (PassageData passageData in sefiraPackageData.passages)
                            {
                                if (lenth + passageData.lenth+ Xgapdistance*2 <= maxLenth)
                                {
                                    list.Add(passageData.Copy());
                                }
                            }
                            PassageData passage = list[UnityEngine.Random.Range(0, list.Count)];
                            passage.position = lenth + (passage.lenth / 2) + Xgapdistance;
                            if (!build)
                            {
                                build = true;
                                //passage.firstBuild = true;
                            }
                            if (floor.passageDatas.Count == 0)
                            {
                                //passage.elevopen = floor.bulidDirectionRight ? "Right" : "Left";
                                //passage.connected = elevator_;
                            }
                            passage.floor = floornum;
                            lenth += passage.lenth + Xgapdistance * 2;
                            floor.passageDatas.Add(passage);
                            if (lenth >= maxLenth / 4 && lenth <= maxLenth *3/ 4)
                            {
                                PassageData sefira = sefiraPackageData.sefira.Copy();
                                sefira.position = lenth + (passage.lenth / 2) + Xgapdistance;
                                sefira.floor = floornum;
                                lenth += sefira.lenth + Xgapdistance*2;
                                hasSefira = true;
                                floor.passageDatas.Add(sefira);
                            }
                        }
                        else
                        {
                            List<PassageData> list = new List<PassageData>();
                            List<PassageData> list2 = new List<PassageData>();
                            PassageData sefira =null;
                            if (!hasSefira)
                            {
                                if (lenth + sefiraPackageData.sefira.lenth + Xgapdistance * 2 <= maxLenth)
                                {
                                    sefira = sefiraPackageData.sefira.Copy();
                                    list.Add(sefira);
                                }
                            }
                            foreach (PassageData passageData in sefiraPackageData.passages)
                            {
                                if (lenth + passageData.lenth+ Xgapdistance * 2 <= maxLenth)
                                {
                                    list.Add(passageData.Copy());
                                    list2.Add(passageData.Copy());
                                }
                            }
                            if (lenth >= maxLenth / 5&&lenth<= maxLenth *4/ 5)
                            {
                                foreach (PassageData passageData in sefiraPackageData.depts)
                                {
                                    if (lenth + passageData.lenth + Xgapdistance * 2 <= maxLenth)
                                    {
                                       list.Add(passageData.Copy());
                                    }
                                }
                            }
                            if (lenth + this.elevatorRoom.lenth + Xgapdistance * 2 <= maxLenth)
                            {
                                list.Add(this.elevatorRoom.Copy());
                            }
                            if (list.Count <= 0)
                            {
                                break;
                            }
                            if (floor.passageDatas.Count > 0 && floor.passageDatas[floor.passageDatas.Count - 1].type == PassageType.DEPARTMENT)
                            {
                                if (list2.Count <= 0)
                                {
                                    break;
                                }
                                PassageData passage = list2[UnityEngine.Random.Range(0, list2.Count)];
                                passage.position = lenth + (passage.lenth / 2) + Xgapdistance;
                                passage.floor = floornum;
                                lenth += passage.lenth + Xgapdistance * 2;
                                floor.passageDatas.Add(passage);
                            }
                            else
                            {
                                PassageData passage = list[UnityEngine.Random.Range(0, list.Count)];
                                if(passage == sefira)
                                {
                                    hasSefira = true;
                                }
                                passage.position = lenth + (passage.lenth / 2)+ Xgapdistance;
                                if (!build)
                                {
                                    build = true;
                                    //passage.firstBuild = true;
                                }
                                if (floor.passageDatas.Count == 0)
                                {
                                    //passage.elevopen = floor.bulidDirectionRight ? "Right" : "Left";
                                    //passage.connected = elevator_;
                                }
                                passage.floor = floornum;
                                lenth += passage.lenth +( Xgapdistance * 2);
                                floor.passageDatas.Add(passage);
                                if (floor.passageDatas.Count>2&&passage.iselehub && floor.passageDatas[floor.passageDatas.Count -2].iselehub&&list.Count ==1)
                                {
                                    break;
                                    //forcelyNextFoor = true;
                                }
                            }
                        }
                    }
                    if (floor.passageDatas.Count > 0)
                    {
                        sefirapackage.floors.Add(floor);
                    }
                    else
                    {
                        break;
                    }
                    this.lastBuildposition = floor.passageDatas[floor.passageDatas.Count - 1].position + floor.passageDatas[floor.passageDatas.Count - 1].lenth / 2;
                    List<PassageData> elevator = new List<PassageData>();
                    foreach (PassageData passageData in sefiraPackageData.elevators)
                    {
                        if (height + passageData.ceilingOffset + passageData.floorOffset + Ygapdistance*2<= maxheight)
                        {
                            elevator.Add(passageData.Copy());
                        }
                    }
                    if (elevator.Count > 0)
                    {
                        PassageData passage = elevator[UnityEngine.Random.Range(0, elevator.Count)];
                        n = 10;
                        height += passage.ceilingOffset+passage.floorOffset + Ygapdistance*2;
                        elevators.Add(passage.Copy());
                    }
                    else
                    {
                        break;
                    }
                }
                while (height + 3 <= maxheight);
                n = 1;

                int i = 0;
                List<PassagesAndElevatorBetweenFloors> stuffings = new List<PassagesAndElevatorBetweenFloors>();
                foreach (CreatedSefiraFloor floor in sefirapackage.floors)
                {
                    if (floor.floor >= sefirapackage.floors.Count)
                    {
                        continue;
                    }
                    PassagesAndElevatorBetweenFloors stuffing = new PassagesAndElevatorBetweenFloors();
                    stuffing.gaps = sefirapackage.GetNextFloorGapList(floor);
                    stuffing.downfloor = floor.floor + 1;
                    if (stuffing.gaps != null)
                    {
                        stuffings.Add(stuffing);
                    }
                    if (i < elevators.Count)
                    {
                        stuffing.elevator = elevators[i].Copy();
                        i++;
                    }
                }
                n = 2;
                if(stuffings.Count == 0)
                {
                    File.WriteAllText(Harmony_Patch.path + "/specialroomsError_GapCaught.txt", "");
                }
                int num = 0;
                /*
                string text = string.Empty;
                foreach (PassagesAndElevatorBetweenFloors stuffing in stuffings)
                {
                    foreach (GapData gapData in stuffing.gaps)
                    {
                        num++;
                        text += stuffing.downfloor.ToString() + "_" + num.ToString() + gapData.ToString() + "\n";
                    }
                }
                //File.WriteAllText(Harmony_Patch.path + "/Gaps1.txt", text)*/
                foreach (PassagesAndElevatorBetweenFloors stuffing in stuffings)
                {
                    bool haselelevator = false;
                    PassageData elevator = stuffing.elevator;
                    List<GapData> gap = new List<GapData>();
                    List<GapData> lastgap = new List<GapData>();
                    n = 3;
                    int count = stuffing.gaps.Count;
                    for (int j = 0; j < count; j++)
                    {
                        if (stuffing.gaps.Count == 0)
                        {
                            break;
                        }
                        int index = UnityEngine.Random.Range(0, stuffing.gaps.Count);
                        gap.Add(stuffing.gaps[index]);
                        stuffing.gaps.RemoveAt(index);
                    }
                    n = 4;
                    for (int j = 0; j < gap.Count; j++)
                    {
                        GapData gapdata = gap[j];
                        List<PassageData> list = new List<PassageData>();
                        List<PassageData> needylist = new List<PassageData>();
                        if (elevator.lenth <= gapdata.wide && elevator.ceilingOffset + elevator.floorOffset + Ygapdistance <= gapdata.hight && !gapdata.BannedList.Contains(elevator.id))
                        {
                            list.Add(elevator.Copy());
                        }
                        if (haselelevator || list.Count == 0)
                        {
                            foreach (PassageData passageData in needyPassages)
                            {
                                if (passageData.lenth <= gapdata.wide && passageData.ceilingOffset + passageData.floorOffset + Ygapdistance <= gapdata.hight && !gapdata.BannedList.Contains(passageData.id))
                                {
                                    needylist.Add(passageData);
                                }
                            }
                            if (needylist.Count <= 0)
                            {
                                foreach (PassageData passageData in sefiraPackageData.specialrooms)
                                {
                                    if (passageData.lenth <= gapdata.wide && passageData.ceilingOffset + passageData.floorOffset+ Ygapdistance <= gapdata.hight && !gapdata.BannedList.Contains(passageData.id))
                                    {
                                        list.Add(passageData.Copy());
                                    }
                                }
                                /*
                                if (this.IsolateRoom.lenth <= gapdata.wide && this.IsolateRoom.ceilingOffset + this.IsolateRoom.floorOffset <= gapdata.hight && !gapdata.BannedList.Contains(this.IsolateRoom.id))
                                {
                                    //list.Add(this.Copy(this.IsolateRoom));
                                }*/
                            }
                        }
                        if (list.Count == 0)
                        {
                            lastgap.Add(gapdata);
                            continue;
                        }
                        n = 5;
                        SpecialRoomData roomdata = new SpecialRoomData();
                        PassageData passage;
                        if (!haselelevator)
                        {
                            passage = elevator.Copy();
                        }
                        else  if (needylist.Count > 0)
                        {

                            passage = needylist[UnityEngine.Random.Range(0, needylist.Count)];
                        }
                        else
                        {
                            passage = list[UnityEngine.Random.Range(0, list.Count)];
                            if (passage.skipable && (passage.type != PassageType.VERTICAL || haselelevator))
                            {
                                float num2 = UnityEngine.Random.value;
                                if (num2 > 0.7)
                                {
                                    lastgap.Add(gapdata);
                                    continue;
                                }
                            }
                        }
                        n = 6;
                        if (sefirapackage.GetSpecialRoomDoorAvailable(passage, gapdata, stuffing.downfloor, out List<ConnectNodeData> connectdatas))
                        {
                            //gap.Remove(gapdata);
                            //File.WriteAllText(Harmony_Patch.path + "/" + passage.floor + "_" + j.ToString() + ".txt", gapdata.ToString());
                            roomdata.connectNodeDatas = connectdatas;
                            roomdata.room = passage;
                            roomdata.RelativePositionY = gapdata._Yoffset + (gapdata.hight / 2) - passage.floorOffset - Ygapdistance;
                            GapData LeftgapData = new GapData();
                            LeftgapData._Yoffset = gapdata._Yoffset;
                            LeftgapData.hight = gapdata.hight;
                            LeftgapData._Xoffset = ((gapdata._Xoffset - (gapdata.wide / 2)) + (passage.position - (passage.lenth / 2))) / 2;
                            LeftgapData.wide = Mathf.Abs((passage.position - (passage.lenth / 2)) - (gapdata._Xoffset - (gapdata.wide / 2)));

                            GapData RightgapData = new GapData();
                            RightgapData._Yoffset = gapdata._Yoffset;
                            RightgapData.hight = gapdata.hight;
                            RightgapData._Xoffset = ((gapdata._Xoffset + (gapdata.wide / 2)) + (passage.position + (passage.lenth / 2))) / 2;
                            RightgapData.wide = Mathf.Abs((gapdata._Xoffset + (gapdata.wide / 2)) - (passage.position + (passage.lenth / 2)));

                            gap.Add(LeftgapData);
                            gap.Add(RightgapData);
                            stuffing.specialRoomDatas.Add(roomdata);
                            if(needyPassages.Contains(passage))
                            {
                                needyPassages.Remove(passage);
                            }
                            if (passage.type == PassageType.VERTICAL && !haselelevator)
                            {
                                haselelevator = true;
                            }
                        }
                        else
                        {
                            gapdata.BannedList.Add(passage.id);
                            gap.Add(gapdata);
                        }

                    }
                    stuffing.gaps = lastgap;
                    stuffing.hasElevator = haselelevator;
                }
                n = 7;
                sefirapackage.specialrooms = stuffings;
                this.sefira.Add(sefirapackage);

                if (this.sefira.Count == 0)
                {

                    File.WriteAllText(Harmony_Patch.path + "/SefiraCountError.txt", "");
                }
                if (needyPassages.Count>0)
                {
                    File.WriteAllText(Harmony_Patch.path + "/Rebirth.txt", "");
                    this.sefira.Clear();
                    this.CreateSefiraMap(maxLenth, maxheight, sefiraPackageData);
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/CreateSefiraMap.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
                }));
            }

        }
        public void LoadIsolatedData()
        {
            Vector3 vector = new Vector3(-60, 0, 0);
            foreach (CreatedSefiraPackage createdSefira in this.sefira)
            {
                string name = createdSefira.Sefira.indexString;
                Sefira sefira = SefiraManager.instance.GetSefira(name);

                if (createdSefira.specialrooms.Count == 0)
                {
                    File.WriteAllText(Harmony_Patch.path + "/specialroomsError_Count.txt", "");
                }
                List<SefiraIsolate> sefiraIsolates = new List<SefiraIsolate>();
                List<string> isolateNods = new List<string>();
                foreach (PassagesAndElevatorBetweenFloors stuffing in createdSefira.specialrooms)
                {
                    int passagenum = 0;

                    int isolate = 0;
                    foreach (SpecialRoomData specialroom in stuffing.specialRoomDatas)
                    {
                        passagenum++;
                        PassageData passage = specialroom.room;
                        if (passage.type == PassageType.ISOLATEROOM)
                        {
                            float isolate_x = passage.position + vector.x;
                            float isolate_y = -specialroom.RelativePositionY + vector.y;
                            SefiraIsolate sefiraIsolate = new SefiraIsolate();
                            sefiraIsolate.nodeId = specialroom.connectNodeDatas[0].connected.targetpassage.GetNodeList()[specialroom.connectNodeDatas[0].connected.GetNodeIndex(specialroom.connectNodeDatas[0].RelativePositionX)].GetId();
                            isolateNods.Add(sefiraIsolate.nodeId);
                            if (specialroom.connectNodeDatas[0].connected.floor == stuffing.downfloor)
                            {

                                sefiraIsolate.pos = IsolatePos.DOWN;
                            }
                            else
                            {

                                sefiraIsolate.pos = IsolatePos.UP;
                            }
                            sefiraIsolate.x = isolate_x;
                            sefiraIsolate.y = isolate_y;
                            sefiraIsolate.index = isolate;

                            sefiraIsolates.Add(sefiraIsolate);
                            continue;
                        }


                    }
                }
                sefira.isolateManagement = new SefiraIsolateManagement(sefiraIsolates.ToArray());
            }
        }
        public void LoadData(Dictionary<string, object> dic)
        {
            this.mapCreated = true;
            this.restart = false;
            int n = 0;
            try { 
            foreach (KeyValuePair<string, object> keyValuePair in dic)
            {
                CreatedSefiraPackage sefirapacage = new CreatedSefiraPackage();
                sefirapacage.Sefira = SefiraManager.instance.GetSefira(keyValuePair.Key);
                if (sefirapacage.Sefira != null)
                {
                        n = 2;
                    sefirapacage.SefiraEnum = sefirapacage.Sefira.sefiraEnum;
                    Dictionary<string, object> dictionary = keyValuePair.Value as Dictionary<string, object>;
                    if (dictionary != null)
                    {
                        Dictionary<string, object> floors = null;
                        GameUtil.TryGetValue(dictionary, "floors", ref floors);
                            n = 3;
                        foreach (KeyValuePair<string, object> floor in floors)
                        {
                            CreatedSefiraFloor createdSefiraFloor = new CreatedSefiraFloor();
                            GameUtil.TryGetValue(floor.Value as Dictionary<string, object>, "floor", ref createdSefiraFloor.floor);
                            GameUtil.TryGetValue(floor.Value as Dictionary<string, object>, "position", ref createdSefiraFloor.position);
                            Dictionary<string, object> rooms = null;
                            GameUtil.TryGetValue(floor.Value as Dictionary<string, object>, "rooms", ref rooms);
                            for (int i = 0; i < rooms.Count; i++)
                            {
                                rooms.TryGetValue(i.ToString(), out object roomdic);
                                long id = 0;
                                GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "room", ref id);
                                    if (this.passages.TryGetValue(id, out PassageData passage))
                                    {
                                        PassageData passage1 = passage.Copy();
                                        GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "position", ref passage1.position);
                                        passage1.floor = createdSefiraFloor.floor;
                                        createdSefiraFloor.passageDatas.Add(passage1);
                                        GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "nodeRelativePositionX", ref passage1.nodeRelativePositionX);
                                    }
                                    else if(this.elevatorRoom.id == id)
                                    {

                                        PassageData passage1 = this.elevatorRoom.Copy();
                                        GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "position", ref passage1.position);
                                        passage1.floor = createdSefiraFloor.floor;
                                        createdSefiraFloor.passageDatas.Add(passage1);
                                        GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "nodeRelativePositionX", ref passage1.nodeRelativePositionX);
                                    }
                                    
                                }
                            sefirapacage.floors.Add(createdSefiraFloor);
                        }n = 4;
                        Dictionary<string, object> specialrooms = null;
                        GameUtil.TryGetValue(dictionary, "specialrooms", ref specialrooms);
                        foreach (KeyValuePair<string, object> specialroom in specialrooms)
                        {
                                n = 5;
                                PassagesAndElevatorBetweenFloors stuff = new PassagesAndElevatorBetweenFloors();
                            GameUtil.TryGetValue(specialroom.Value as Dictionary<string, object>, "downfloor", ref stuff.downfloor);
                                long elevatorid=0;
                            GameUtil.TryGetValue(specialroom.Value as Dictionary<string, object>, "elevator", ref elevatorid);
                                passages.TryGetValue(elevatorid,out stuff.elevator);
                            GameUtil.TryGetValue(specialroom.Value as Dictionary<string, object>, "hasElevator", ref stuff.hasElevator);
                            Dictionary<string, object> specialRooms = null;
                            GameUtil.TryGetValue(specialroom.Value as Dictionary<string, object>, "specialRooms", ref specialRooms);
                                n = 6;
                            for (int i = 0; i < specialRooms.Count; i++)
                            {
                                    if (specialRooms.TryGetValue(i.ToString(), out object roomdic))
                                    {
                                        n = 61;
                                        SpecialRoomData specialRoomData = new SpecialRoomData();
                                        long id = 0;
                                        GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "room", ref id);
                                        n = 62;
                                        if(!this.passages.TryGetValue(id, out PassageData passage))
                                        {
                                            if(id== this.IsolateRoom.id)
                                            {
                                                passage = this.IsolateRoom;
                                            }
                                        }
                                        if (passage !=null)
                                        {
                                            PassageData passage2 = passage.Copy();
                                            n = 63;
                                            GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "position", ref passage2.position);
                                            n = 64;
                                            specialRoomData.room = passage2;
                                            GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "relativePositionY", ref specialRoomData.RelativePositionY);
                                            n = 65;
                                            Dictionary<string, object> connectNodeDatas = null;
                                            if (GameUtil.TryGetValue(roomdic as Dictionary<string, object>, "connectNodeDatas", ref connectNodeDatas))
                                            {
                                                n = 66;
                                                List<string> ints = new List<string>(connectNodeDatas.Keys);
                                                for (int j = 0; j < ints.Count; j++)
                                                {
                                                    ConnectNodeData connectNodeData = new ConnectNodeData();
                                                    n = 67;
                                                    connectNodeDatas.TryGetValue(j.ToString(), out object connectNodedic);
                                                    int connectfloor = 1;
                                                    int connectindex = 0;
                                                    n = 68;
                                                    if (GameUtil.TryGetValue(connectNodedic as Dictionary<string, object>, "connectedfloor", ref connectfloor) &&
                                                        GameUtil.TryGetValue(connectNodedic as Dictionary<string, object>, "connectedIndex", ref connectindex)&&connectindex !=-1)
                                                    {
                                                        n = 69;
                                                        //File.WriteAllText(Harmony_Patch.path + "/"+ connectfloor+"_"+ connectindex+".txt", keyValuePair.Key);
                                                        if (connectfloor <=sefirapacage.floors.Count)
                                                        {
                                                            if (connectindex < sefirapacage.floors[connectfloor - 1].passageDatas.Count)
                                                            {
                                                                connectNodeData.connected = sefirapacage.floors[connectfloor - 1].passageDatas[connectindex];
                                                            }
                                                            else
                                                            {
                                                                File.WriteAllText(Harmony_Patch.path + "/FloorPassageIndex" + connectindex + ".txt", keyValuePair.Key);

                                                            }
                                                        }
                                                        else
                                                        {
                                                            File.WriteAllText(Harmony_Patch.path + "/Floor"+ connectfloor + ".txt", keyValuePair.Key);

                                                        }
                                                        GameUtil.TryGetValue(connectNodedic as Dictionary<string, object>, "relativePositionX", ref connectNodeData.RelativePositionX);
                                                        GameUtil.TryGetValue(connectNodedic as Dictionary<string, object>, "relativePositionX_orig", ref connectNodeData.RelativePositionX_orig);
                                                        n = 691;
                                                        specialRoomData.connectNodeDatas.Add(connectNodeData);
                                                    }

                                                }
                                            }
                                        }
                                        stuff.specialRoomDatas.Add(specialRoomData);
                                    }

                            }
                                n = 7;
                                Dictionary<string, object> gaps = null;
                            GameUtil.TryGetValue(specialroom.Value as Dictionary<string, object>, "gaps", ref gaps); 
                                n = 8;
                                for (int i = 0; i < gaps.Count; i++)
                            {
                                GapData gap = new GapData();
                                gaps.TryGetValue(i.ToString(), out object gapdic);
                                GameUtil.TryGetValue(gapdic as Dictionary<string, object>, "wide", ref gap.wide);
                                GameUtil.TryGetValue(gapdic as Dictionary<string, object>, "hight", ref gap.hight);
                                GameUtil.TryGetValue(gapdic as Dictionary<string, object>, "X", ref gap._Xoffset);
                                GameUtil.TryGetValue(gapdic as Dictionary<string, object>, "Y", ref gap._Yoffset);
                                GameUtil.TryGetValue(gapdic as Dictionary<string, object>, "banList", ref gap.BannedList);
                                stuff.gaps.Add(gap);
                            }
                            sefirapacage.specialrooms.Add(stuff);
                        }
                    }
                }
                else
                {
                    File.WriteAllText(Harmony_Patch.path + "/sefirapacage_SefiraNull.txt", keyValuePair.Key);
                }
                this.sefira.Add(sefirapacage); }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/MapLoadData.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
                    Environment.NewLine,
                    n.ToString()
    }));
            }
        }
        public Dictionary<string, object> GetSaveData()
        {
            return  this.sefira.GetSaveData();
        }
        public Dictionary<string, object> GetSefiraSaveData()
        {
            Dictionary<string, object> dic = new Dictionary<string, object>();
            foreach (var item in SefiraManager.instance.GetActivatedSefiras())
            {
                dic.Add(item.indexString.ToString(), item.GetSaveData());
            }
            return dic;
        }
        public void Translate(List<CreatedSefiraPackage> createdSefiras,Vector3 position)
        {
            string wtf = string.Empty;
            int n = 0;
            try
            {
                Dictionary<string, SefiraEnum> GenNodeSefiraTable = new Dictionary<string, SefiraEnum>();
                int num = 1;
                string nodeName = string.Empty;
                Vector3 vector = new Vector3(-60, 0, 0);
                /*
                foreach (CreatedSefiraFloor sefiraFloor in floors)
                {
                    PassageData passageData = sefiraFloor.passageDatas.Find(x => x.firstBuild);
                    if (passageData != null)
                    {
                        vector.x = position.x - passageData.position;
                        vector.y = position.y - sefiraFloor.position;
                        break;
                    }
                }*/
                Dictionary<string, MapNode> dictionary2 = new Dictionary<string, MapNode>();
                Dictionary<string, List<MapNode>> dictionary3 = new Dictionary<string, List<MapNode>>();
                Dictionary<string, List<MapNode>> dictionary4 = new Dictionary<string, List<MapNode>>();
                Dictionary<string, List<MapNode>> dictionary5 = new Dictionary<string, List<MapNode>>();
                Dictionary<string, List<MapNode>> dictionary6 = new Dictionary<string, List<MapNode>>();
                Dictionary<string, List<MapNode>> dictionary7 = new Dictionary<string, List<MapNode>>();
                Dictionary<string, MapSefiraArea> dictionary8 = new Dictionary<string, MapSefiraArea>();
                Dictionary<string, PassageObjectModel> dictionary9 = new Dictionary<string, PassageObjectModel>();
                Dictionary<string, List<PassageObjectModel>> dictionary10 = new Dictionary<string, List<PassageObjectModel>>();
                List<MapNode> list = new List<MapNode>();
                MapSefiraArea mapSefiraArea = new MapSefiraArea();
                List<MapNode> list2 = new List<MapNode>();
                List<MapNode> list3 = new List<MapNode>();
                List<MapNode> list4 = new List<MapNode>();
                List<MapNode> list5 = new List<MapNode>();
                List<MapNode> list6 = new List<MapNode>();
                List<MapEdge> list7 = new List<MapEdge>();
                n = 1;
                int floornum = 0;
                string lastelevatorNodeName = string.Empty;
                if (this.curtSefiraObjects.Count <= 0)
                {
                    this.LoadMapObject();
                }
                //List<List<PassageObjectModel>> floorsWithPassageModel =new List<List<PassageObjectModel>>();
                foreach (CreatedSefiraPackage createdSefira in createdSefiras)
                {
                    string name = createdSefira.Sefira.indexString;
                    mapSefiraArea.sefiraName = name;
                    Sefira sefira = SefiraManager.instance.GetSefira(name);
                     //File.WriteAllText(Harmony_Patch.path + "/sefira.txt",sefira.name+";"+name);
                    foreach (CreatedSefiraFloor floor in createdSefira.floors)
                    {
                        floornum++;
                        MapNode doorNode = null;
                        //List<PassageObjectModel>  passageObjectModels = new List<PassageObjectModel>();
                        //floorsWithPassageModel.Add(passageObjectModels);
                        //List<MapNode> elevatorNodes = new List<MapNode>();
                        //for (int passagenum =0; passagenum > floor.passageDatas.Count; passagenum++)
                        int passagenum = 0;
                        foreach (PassageData passage in floor.passageDatas)
                        {
                            passagenum++;
                            //File.WriteAllText(Harmony_Patch.path + "/"+passagenum + floor.passageDatas.Count.ToString(), "");
                            //PassageData passage = floor.passageDatas[passagenum];
                            string text = "group@" + num;
                            num++;
                            PassageObjectModel passageObjectModel = null;
                            float x = passage.position + vector.x;
                            float y = -floor.position + vector.y;
                            if (passage.scr != null)
                            {
                                passageObjectModel = new PassageObjectModel(text, name, passage.scr);
                            }
                            else
                            {
                                passageObjectModel = new PassageObjectModel(text, name);
                            }
                            passage.targetpassage = passageObjectModel;
                            passageObjectModel.passageGroup = "1";
                            passageObjectModel.scaleFactor = passage.scale;
                            if (passage.rabbit != null)
                            {
                                passageObjectModel.rabbitTeamGroup = passage.rabbit;
                            }
                            passageObjectModel.position = new Vector3(x, y, 0f);
                            passageObjectModel.SetPassageType(passage.type);
                            passageObjectModel.height = passage.height;
                            n = 3;
                            if (passageObjectModel.height == 0f)
                            {
                                passageObjectModel.height = 2.5f;
                            }
                            if (passage.groundheight != null)
                            {
                                PassageGroundInfo passageGroundInfo = new PassageGroundInfo();
                                passageGroundInfo.height = float.Parse(passage.groundheight);
                                string[] array = new string[]
                                {
                                    "Sprites/Blood/blood_ground_00",
                                    "Sprites/Blood/blood_ground_01",
                                    "Sprites/Blood/blood_ground_02",
                                    "Sprites/Blood/blood_ground_03",
                                    "Sprites/Blood/blood_ground_04"
                                };
                                string[] array2 = new string[]
                                {
                                    "Sprites/Blood/Creature/blood_ground_00",
                                    "Sprites/Blood/Creature/blood_ground_01",
                                    "Sprites/Blood/Creature/blood_ground_02",
                                    "Sprites/Blood/Creature/blood_ground_03",
                                    "Sprites/Blood/Creature/blood_ground_04"
                                };
                                foreach (string name1 in array)
                                {
                                    Sprite sprite = ResourceCache.instance.GetSprite(name1);
                                    passageGroundInfo.bloodSprites.Add(sprite);
                                }
                                foreach (string name2 in array2)
                                {
                                    Sprite sprite2 = ResourceCache.instance.GetSprite(name2);
                                    passageGroundInfo.alterSprites.Add(sprite2);
                                }
                                passageObjectModel.groundInfo = passageGroundInfo;
                            }
                            if (passage.wallheight != null)
                            {
                                PassageWallInfo passageWallInfo = new PassageWallInfo();
                                passageWallInfo.height = float.Parse(passage.wallheight);
                                string[] array4 = new string[]
                                {
                                    "Sprites/Blood/blood_wall_00",
                                    "Sprites/Blood/blood_wall_01",
                                    "Sprites/Blood/blood_wall_02",
                                    "Sprites/Blood/blood_wall_03",
                                    "Sprites/Blood/blood_wall_04"
                                };
                                string[] array5 = new string[]
                                {
                                    "Sprites/Blood/Creature/blood_ground_00",
                                    "Sprites/Blood/Creature/blood_ground_01",
                                    "Sprites/Blood/Creature/blood_ground_02",
                                    "Sprites/Blood/Creature/blood_ground_03",
                                    "Sprites/Blood/Creature/blood_ground_04"
                                };
                                foreach (string name3 in array4)
                                {
                                    Sprite sprite3 = ResourceCache.instance.GetSprite(name3);
                                    passageWallInfo.bloodSprites.Add(sprite3);
                                }
                                foreach (string name4 in array5)
                                {
                                    Sprite sprite4 = ResourceCache.instance.GetSprite(name4);
                                    passageWallInfo.alterSprites.Add(sprite4);
                                }
                                passageObjectModel.wallInfo = passageWallInfo;
                            }
                            MapNode preNode = null;
                            //MapNode elevatorNode = null;
                            n = 4;
                            for (int i = 0; i < passage.nodeRelativePositionX.Count; i++)
                            {
                                nodeName = name + "-" + passage.floor + "-" + passagenum + "-" + i;
                                /*
                                if (!File.Exists(Harmony_Patch.path + "/nodes/" + nodeName + ".txt"))
                                {
                                    File.WriteAllText(Harmony_Patch.path + "/nodes/" + nodeName + ".txt", passage.nodeRelativePositionX[i].ToString());
                                }
                                else
                                {
                                    File.WriteAllText(Harmony_Patch.path + "/nodes/" + nodeName + "nodeNameRepeate.txt", "");
                                }*/
                                MapNode mapNode = new MapNode(nodeName, new Vector2(x + passage.nodeRelativePositionX[i], y + passage.nodeRelativePositionY), name, passageObjectModel);
                                //MonoStageSetManager.instance.BuildMonoStageSet(new LcIdLong("test", 10000L), mapNode, 0);
                                if (passage.centerIndex != null && int.Parse(passage.centerIndex) == i)
                                {
                                    passageObjectModel.centerNode = mapNode;
                                }
                                mapNode.activate = false;
                                n = 41;
                                if (!dictionary2.Keys.Contains(nodeName))
                                {
                                    dictionary2.Add(nodeName, mapNode);
                                }
                                list5.Add(mapNode);
                                if (passageObjectModel != null && passageObjectModel.GetPassageType() == PassageType.SEFIRA)
                                {
                                    list2.Add(mapNode);
                                }
                                else if (passageObjectModel != null && passageObjectModel.GetPassageType() == PassageType.DEPARTMENT)
                                {
                                    list3.Add(mapNode);
                                }
                                else
                                {
                                    list6.Add(mapNode);
                                }
                                list4.Add(mapNode);
                                if (passageObjectModel != null)
                                {
                                    passageObjectModel.AddNode(mapNode);
                                }
                                n = 42;
                                mapSefiraArea.AddNode(mapNode);
                                /*
                                if (passage.elevopen != null)
                                {
                                    if (passage.elevopen == "Right" && i == passage.rightelevatorIndex)
                                    {
                                        elevatorNode = mapNode;
                                    }
                                    else if (passage.elevopen == "Left" && i == passage.leftelevatorIndex)
                                    {
                                        elevatorNode = mapNode;
                                    }
                                }*/
                                n = 43;
                                if (preNode != null)
                                {
                                    MapEdge mapEdge = new MapEdge(preNode, mapNode, "road");
                                    list7.Add(mapEdge);
                                    preNode.AddEdge(mapEdge);
                                    mapNode.AddEdge(mapEdge);
                                }
                                else if (doorNode != null)
                                {
                                    if (i == 0)
                                    {
                                        if (passage.DoorL != null)
                                        {
                                            DoorObjectModel doorObjectModel = new DoorObjectModel(nodeName + "@door", passage.DoorL, passageObjectModel, mapNode);
                                            doorObjectModel.position = new Vector3(mapNode.GetPosition().x, mapNode.GetPosition().y, -0.01f);
                                            passageObjectModel.AddDoor(doorObjectModel);
                                            mapNode.SetDoor(doorObjectModel);
                                            doorObjectModel.Close();
                                        }
                                        else
                                        {
                                            File.WriteAllText(Harmony_Patch.path + "/" + nodeName + "doorR", "");
                                        }
                                    }
                                    MapEdge mapEdge = new MapEdge(doorNode, mapNode, "door");
                                    list7.Add(mapEdge);
                                    doorNode.AddEdge(mapEdge);
                                    mapNode.AddEdge(mapEdge);
                                }
                                n = 44;
                                if (i == passage.nodeRelativePositionX.Count - 1)
                                {
                                    doorNode = mapNode;
                                    if (passage.DoorR != null)
                                    {
                                        DoorObjectModel doorObjectModel = new DoorObjectModel(nodeName + "@door", passage.DoorR, passageObjectModel, mapNode);
                                        doorObjectModel.position = new Vector3(mapNode.GetPosition().x, mapNode.GetPosition().y, -0.01f);
                                        passageObjectModel.AddDoor(doorObjectModel);
                                        mapNode.SetDoor(doorObjectModel);
                                        doorObjectModel.Close();
                                    }
                                    else
                                    {
                                        File.WriteAllText(Harmony_Patch.path + "/" + nodeName + "doorR", "");
                                    }
                                }
                                n = 45;
                                preNode = mapNode;

                            }
                            n = 5;
                            if (passageObjectModel != null)
                            {
                                dictionary9.Add(text, passageObjectModel);
                                mapSefiraArea.AddPassage(passageObjectModel);
                                if (passageObjectModel.rabbitTeamGroup != string.Empty)
                                {
                                    if (!dictionary10.ContainsKey(passageObjectModel.rabbitTeamGroup))
                                    {
                                        dictionary10.Add(passageObjectModel.rabbitTeamGroup, new List<PassageObjectModel>());
                                    }
                                    dictionary10[passageObjectModel.rabbitTeamGroup].Add(passageObjectModel);
                                }
                                passageObjectModel.CheckCenter();
                            }
                            if (passageObjectModel != null)
                            {
                                sefira.AddPassage(passageObjectModel);
                            }
                            n = 6;
                        }

                    }
                    n = 2;
                    if (createdSefira.specialrooms.Count == 0)
                    {
                        File.WriteAllText(Harmony_Patch.path + "/specialroomsError_Count.txt", "");
                    }
                    else
                    {
                        List<SefiraIsolate> sefiraIsolates = new List<SefiraIsolate>();
                        List<string> isolateNods = new List<string>();
                        foreach (PassagesAndElevatorBetweenFloors stuffing in createdSefira.specialrooms)
                        {
                            int passagenum = 0;

                            int isolate = 0;
                            foreach (SpecialRoomData specialroom in stuffing.specialRoomDatas)
                            {
                                n = 3;
                                passagenum++;
                                PassageData passage = specialroom.room;
                                if (passage.type == PassageType.ISOLATEROOM)
                                {
                                    continue;
                                    float isolate_x = passage.position + vector.x;
                                    float isolate_y = -specialroom.RelativePositionY + vector.y;
                                    SefiraIsolate sefiraIsolate = new SefiraIsolate();
                                    sefiraIsolate.nodeId = specialroom.connectNodeDatas[0].connected.targetpassage.GetNodeList()[specialroom.connectNodeDatas[0].connected.GetNodeIndex(specialroom.connectNodeDatas[0].RelativePositionX)].GetId();
                                    isolateNods.Add(sefiraIsolate.nodeId);
                                    if (specialroom.connectNodeDatas[0].connected.floor == stuffing.downfloor)
                                    {

                                        sefiraIsolate.pos = IsolatePos.DOWN;
                                    }
                                    else
                                    {

                                        sefiraIsolate.pos = IsolatePos.UP;
                                    }
                                    sefiraIsolate.x = isolate_x;
                                    sefiraIsolate.y = isolate_y;
                                    sefiraIsolate.index = isolate;
                                    isolate++;

                                    sefiraIsolates.Add(sefiraIsolate);
                                }
                                string text = "group@" + num;
                                num++;
                                PassageObjectModel passageObjectModel = null;
                                float x = passage.position + vector.x;
                                float y = -specialroom.RelativePositionY + vector.y;
                                if (passage.scr != null)
                                {
                                    passageObjectModel = new PassageObjectModel(text, name, passage.scr);
                                }
                                else
                                {
                                    passageObjectModel = new PassageObjectModel(text, name);
                                }
                                passage.targetpassage = passageObjectModel;
                                passageObjectModel.passageGroup = "1";
                                passageObjectModel.scaleFactor = passage.scale;
                                if (passage.rabbit != null)
                                {
                                    passageObjectModel.rabbitTeamGroup = passage.rabbit;
                                }
                                passageObjectModel.position = new Vector3(x, y, 0f);
                                passageObjectModel.SetPassageType(passage.type);
                                passageObjectModel.height = passage.height;
                                n = 4;
                                if (passageObjectModel.height == 0f)
                                {
                                    passageObjectModel.height = 2.5f;
                                }
                                if (passage.groundheight != null)
                                {
                                    PassageGroundInfo passageGroundInfo = new PassageGroundInfo();
                                    passageGroundInfo.height = float.Parse(passage.groundheight);
                                    string[] array = new string[]
                                    {
                                    "Sprites/Blood/blood_ground_00",
                                    "Sprites/Blood/blood_ground_01",
                                    "Sprites/Blood/blood_ground_02",
                                    "Sprites/Blood/blood_ground_03",
                                    "Sprites/Blood/blood_ground_04"
                                    };
                                    string[] array2 = new string[]
                                    {
                                    "Sprites/Blood/Creature/blood_ground_00",
                                    "Sprites/Blood/Creature/blood_ground_01",
                                    "Sprites/Blood/Creature/blood_ground_02",
                                    "Sprites/Blood/Creature/blood_ground_03",
                                    "Sprites/Blood/Creature/blood_ground_04"
                                    };
                                    foreach (string name1 in array)
                                    {
                                        Sprite sprite = ResourceCache.instance.GetSprite(name1);
                                        passageGroundInfo.bloodSprites.Add(sprite);
                                    }
                                    foreach (string name2 in array2)
                                    {
                                        Sprite sprite2 = ResourceCache.instance.GetSprite(name2);
                                        passageGroundInfo.alterSprites.Add(sprite2);
                                    }
                                    passageObjectModel.groundInfo = passageGroundInfo;
                                }
                                if (passage.wallheight != null)
                                {
                                    PassageWallInfo passageWallInfo = new PassageWallInfo();
                                    passageWallInfo.height = float.Parse(passage.wallheight);
                                    string[] array4 = new string[]
                                    {
                                    "Sprites/Blood/blood_wall_00",
                                    "Sprites/Blood/blood_wall_01",
                                    "Sprites/Blood/blood_wall_02",
                                    "Sprites/Blood/blood_wall_03",
                                    "Sprites/Blood/blood_wall_04"
                                    };
                                    string[] array5 = new string[]
                                    {
                                    "Sprites/Blood/Creature/blood_ground_00",
                                    "Sprites/Blood/Creature/blood_ground_01",
                                    "Sprites/Blood/Creature/blood_ground_02",
                                    "Sprites/Blood/Creature/blood_ground_03",
                                    "Sprites/Blood/Creature/blood_ground_04"
                                    };
                                    foreach (string name3 in array4)
                                    {
                                        Sprite sprite3 = ResourceCache.instance.GetSprite(name3);
                                        passageWallInfo.bloodSprites.Add(sprite3);
                                    }
                                    foreach (string name4 in array5)
                                    {
                                        Sprite sprite4 = ResourceCache.instance.GetSprite(name4);
                                        passageWallInfo.alterSprites.Add(sprite4);
                                    }
                                    passageObjectModel.wallInfo = passageWallInfo;
                                }
                                MapNode preNode = null;
                                List<MapNode> _nodes = new List<MapNode>();
                                for (int i = 0; i < passage.nodeRelativePositionX.Count; i++)
                                {
                                    nodeName = "stuffing" + "_" + name + "-" + stuffing.downfloor + "-" + passagenum + "-" + i;
                                    MapNode mapNode = new MapNode(nodeName, new Vector2(x + passage.nodeRelativePositionX[i], y + passage.nodeRelativePositionY), name, passageObjectModel);
                                    _nodes.Add(mapNode);
                                    //MonoStageSetManager.instance.BuildMonoStageSet(new LcIdLong("test", 10000L), mapNode, 0);
                                    if (passage.centerIndex != null && int.Parse(passage.centerIndex) == i)
                                    {
                                        passageObjectModel.centerNode = mapNode;
                                    }
                                    mapNode.activate = false;
                                    n = 41;
                                    dictionary2.Add(nodeName, mapNode);
                                    list5.Add(mapNode);
                                    if (passageObjectModel != null && passageObjectModel.GetPassageType() == PassageType.SEFIRA)
                                    {
                                        list2.Add(mapNode);
                                    }
                                    else if (passageObjectModel != null && passageObjectModel.GetPassageType() == PassageType.DEPARTMENT)
                                    {
                                        list3.Add(mapNode);
                                    }
                                    else
                                    {
                                        list6.Add(mapNode);
                                    }
                                    list4.Add(mapNode);
                                    if (passageObjectModel != null)
                                    {
                                        passageObjectModel.AddNode(mapNode);
                                    }
                                    n = 42;
                                    mapSefiraArea.AddNode(mapNode);
                                    n = 43;
                                    if (preNode != null)
                                    {
                                        MapEdge mapEdge = new MapEdge(preNode, mapNode, "road");
                                        list7.Add(mapEdge);
                                        preNode.AddEdge(mapEdge);
                                        mapNode.AddEdge(mapEdge);
                                    }
                                    n = 45;
                                    preNode = mapNode;

                                }
                                n = 5;
                                if (passage.type == PassageType.VERTICAL)
                                {
                                    if (_nodes.Count == 0)
                                    {
                                        File.WriteAllText(Harmony_Patch.path + "/ElevatorError_WYHNN.txt", "");
                                    }
                                    else
                                    {
                                        MapNode mapNode = _nodes[0];
                                        ElevatorPassageModel elevatorPassageModel = new ElevatorPassageModel(mapNode, passageObjectModel, passage.elevator);
                                        MapNode mapNode2 = new MapNode("elevator1-" + nodeName, new Vector3(-1f, -0.8f, 0f), name, passageObjectModel);
                                        MapNode mapNode3 = new MapNode("elevator2-" + nodeName, new Vector3(-0.5f, -0.8f, 0f), name, passageObjectModel);
                                        MapNode mapNode4 = new MapNode("elevator3-" + nodeName, new Vector3(0f, -0.8f, 0f), name, passageObjectModel);
                                        MapNode mapNode5 = new MapNode("elevator4-" + nodeName, new Vector3(0.5f, -0.8f, 0f), name, passageObjectModel);
                                        MapNode mapNode6 = new MapNode("elevator5-" + nodeName, new Vector3(1f, -0.8f, 0f), name, passageObjectModel);
                                        n = 53;
                                        elevatorPassageModel.AddNode(mapNode2);
                                        elevatorPassageModel.AddNode(mapNode3);
                                        elevatorPassageModel.AddNode(mapNode4);
                                        elevatorPassageModel.AddNode(mapNode5);
                                        elevatorPassageModel.AddNode(mapNode6);
                                        dictionary2.Add(mapNode2.GetId(), mapNode2);
                                        dictionary2.Add(mapNode3.GetId(), mapNode3);
                                        dictionary2.Add(mapNode4.GetId(), mapNode4);
                                        dictionary2.Add(mapNode5.GetId(), mapNode5);
                                        dictionary2.Add(mapNode6.GetId(), mapNode6);
                                        mapNode.AttachElevator(elevatorPassageModel);
                                        list.Add(mapNode);
                                    }
                                }
                                n = 54;
                                foreach (ConnectNodeData connectData in specialroom.connectNodeDatas)
                                {
                                    n = 51;
                                    MapNode mapNode1 = _nodes[passage.GetNodeIndex(connectData.RelativePositionX_orig)];

                                    int index3 = connectData.connected.GetNodeIndex(connectData.RelativePositionX);
                                    if (index3 == -1)
                                    {
                                        File.WriteAllText(Harmony_Patch.path + "/index3.txt", "");
                                    }
                                    n = 54;
                                    MapNode mapNode2 = connectData.connected.targetpassage.GetNodeList()[index3];

                                    n = 55;
                                    MapEdge mapEdge = new MapEdge(mapNode1, mapNode2, "door");
                                    list7.Add(mapEdge);
                                    mapNode1.AddEdge(mapEdge);
                                    mapNode2.AddEdge(mapEdge);
                                }
                                if (passageObjectModel != null)
                                {
                                    dictionary9.Add(text, passageObjectModel);
                                    mapSefiraArea.AddPassage(passageObjectModel);
                                    passageObjectModel.CheckCenter();
                                }
                                if (passageObjectModel != null)
                                {
                                    sefira.AddPassage(passageObjectModel);
                                }
                            }


                        }
                        //sefira.isolateManagement = new SefiraIsolateManagement(sefiraIsolates.ToArray());
                        for (int a = 0; a < isolateNods.Count; a++)
                        {
                            GenNodeSefiraTable.Add(isolateNods[a], createdSefira.SefiraEnum);
                        }
                    }
                    dictionary8.Add(name, mapSefiraArea);
                    dictionary3.Add(name, list2);
                    dictionary4.Add(name, list3);
                    dictionary5.Add(name, list4);
                    dictionary6.Add(name, list5);
                    dictionary7.Add(name, list6);
                }


                n = 7;
                SefiraManager.instance.GetType().GetField("_GenNodeSefiraTable", AccessTools.all).SetValue(SefiraManager.instance, GenNodeSefiraTable);
                MapGraph.instance.GetType().GetField("graphNodes", AccessTools.all).SetValue(MapGraph.instance, dictionary2);
                MapGraph.instance.GetType().GetField("edges", AccessTools.all).SetValue(MapGraph.instance, list7);
                MapGraph.instance.GetType().GetField("mapAreaTable", AccessTools.all).SetValue(MapGraph.instance, dictionary8);
                MapGraph.instance.GetType().GetField("sefiraCoreNodesTable", AccessTools.all).SetValue(MapGraph.instance, dictionary3);
                MapGraph.instance.GetType().GetField("additionalSefiraTable", AccessTools.all).SetValue(MapGraph.instance, dictionary4);
                MapGraph.instance.GetType().GetField("sefiraRoamingNodesTable", AccessTools.all).SetValue(MapGraph.instance, dictionary5);
                MapGraph.instance.GetType().GetField("sefiraContainsTable", AccessTools.all).SetValue(MapGraph.instance, dictionary6);
                MapGraph.instance.GetType().GetField("sefiraPassageTable", AccessTools.all).SetValue(MapGraph.instance, dictionary7);
                n = 71;
                MapGraph.instance.GetType().GetField("passageTable", AccessTools.all).SetValue(MapGraph.instance, dictionary9);
                n = 72;
                MapGraph.instance.GetType().GetField("rabbitTeamGroupTable", AccessTools.all).SetValue(MapGraph.instance, dictionary10);
                //List<ElevatorPassageModel> elelist = (List<ElevatorPassageModel>)MapGraph.instance.GetType().GetField("rabbitTeamGroupTable", AccessTools.all).GetValue(MapGraph.instance);
                List<ElevatorPassageModel> elelist = new List<ElevatorPassageModel>();
                n = 8;
                foreach (MapNode mapNode10 in list)
                {
                    n = 9;
                    MapEdge[] array6 = mapNode10.GetEdges();
                    if (array6.Length > 1)
                    {
                        List<MapNode> list8 = new List<MapNode>();
                        List<MapNode> list9 = new List<MapNode>();
                        MapEdge[] array7 = array6;
                        for (int j = 0; j < array7.Length; j++)
                        {
                            MapNode mapNode11 = array7[j].ConnectedNodeIgoreActivate(mapNode10);
                            if (mapNode11.GetPosition().y > mapNode10.GetPosition().y)
                            {
                                list8.Add(mapNode11);
                            }
                            else
                            {
                                list9.Add(mapNode11);
                            }
                        }
                        if (list8.Count > 0 && list9.Count > 0)
                        {
                            ElevatorPassageModel elevator = mapNode10.GetElevator();
                            GameObject elevatorPrefab = elevator.GetElevatorPrefab();
                            if (elevatorPrefab != null)
                            {
                                ElevatorPassageObject component = elevatorPrefab.GetComponent<ElevatorPassageObject>();
                                elevator.AddFloorInfo(list8.ToArray(), new Vector3(0f, component.top, 0f) + mapNode10.GetPosition());
                                elevator.AddFloorInfo(list9.ToArray(), new Vector3(0f, component.bottom, 0f) + mapNode10.GetPosition());
                            }
                            else
                            {
                                elevator.AddFloorInfo(list8.ToArray(), new Vector3(0f, 3f, 0f) + mapNode10.GetPosition());
                                elevator.AddFloorInfo(list9.ToArray(), new Vector3(0f, -3.5f, 0f) + mapNode10.GetPosition());
                            }
                            elelist.Add(elevator);
                            mapNode10.GetAttachedPassage().AddElevator(elevator);
                        }
                        else
                        {
                            mapNode10.AttachElevator(null);
                        }
                    }
                    else
                    {
                        mapNode10.AttachElevator(null);
                    }
                }
                MapGraph.instance.GetType().GetField("elevatorList", AccessTools.all).SetValue(MapGraph.instance,elelist);
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/TrancelateSefiraMap.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
                }));
            }
        }

        
        public void ReadPassageData()
        {
            int i = 0;
            try
            {
                bool flag = File.Exists(Harmony_Patch.path + "/MapGraphBuild/BasePassages.txt");
                if (flag)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    string xml = File.ReadAllText(Harmony_Patch.path + "/MapGraphBuild/BasePassages.txt");
                    xmlDocument.LoadXml(xml);
                    IEnumerator enumerator = xmlDocument.SelectSingleNode("passageData_list").SelectNodes("passage").GetEnumerator();
                    i = 1;
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        PassageData passageData = new PassageData();
                        XmlAttributeCollection attributes = xmlNode.Attributes;
                        i = 2;
                        if (attributes.GetNamedItem("passageType") != null)
                        {
                            PassageType passageTypeByString = PassageObjectModel.GetPassageTypeByString(attributes.GetNamedItem("passageType").InnerText);
                            //passageObjectModel.SetPassageType(passageTypeByString);
                            passageData.type = passageTypeByString;
                            i = 3;

                            if (attributes.GetNamedItem("id") != null)
                            {
                                passageData.id = long.Parse(attributes.GetNamedItem("id").InnerText);
                            }
                            if (xmlNode.Attributes.GetNamedItem("specialroom") != null)
                            {
                                if (xmlNode.Attributes.GetNamedItem("specialroom").InnerText == "elevator")
                                {
                                    MapCreater.Instance.elevatorRoom = passageData;
                                    passageData.iselehub = true;
                                }
                                else if (xmlNode.Attributes.GetNamedItem("specialroom").InnerText == "isolateroom")
                                {
                                    MapCreater.Instance.IsolateRoom= passageData;
                                    passageData.spRoom = xmlNode.Attributes.GetNamedItem("specialroom").InnerText;
                                }
                                else
                                {
                                    MapCreater.Instance.passages.Add(passageData.id,passageData);
                                    passageData.spRoom = xmlNode.Attributes.GetNamedItem("specialroom").InnerText;
                                }
                            }
                            else
                            {
                                MapCreater.Instance.passages.Add(passageData.id, passageData);
                            }
                            i = 4;
                            if (attributes.GetNamedItem("rabbitTeamGroup") != null)
                            {
                                passageData.rabbit = attributes.GetNamedItem("rabbitTeamGroup").InnerText;
                            }
                            if (attributes.GetNamedItem("src") != null)
                            {
                                passageData.scr = attributes.GetNamedItem("src").InnerText;
                            }
                            if (attributes.GetNamedItem("scale") != null)
                            {
                                passageData.scale = float.Parse(attributes.GetNamedItem("scale").InnerText);
                            }
                            if (attributes.GetNamedItem("skip") != null)
                            {
                                passageData.skipable = bool.Parse(attributes.GetNamedItem("skip").InnerText);
                            }
                            else
                            {
                                passageData.skipable = true;
                            }
                            i = 5;
                            XmlNode xmlNode2 = xmlNode.SelectSingleNode("ground");
                            if (xmlNode2 != null)
                            {
                                passageData.groundheight = xmlNode2.Attributes.GetNamedItem("height").InnerText;
                            }
                            XmlNode xmlNode3 = xmlNode.SelectSingleNode("wall");
                            if (xmlNode3 != null)
                            {
                                passageData.wallheight = xmlNode3.Attributes.GetNamedItem("height").InnerText;
                            }
                            XmlNode xmlNode4 = xmlNode.SelectSingleNode("height");
                            if (xmlNode4 != null)
                            {
                                passageData.height = float.Parse(xmlNode4.InnerText);
                            }
                            XmlNode xmlNode5 = xmlNode.SelectSingleNode("lenth");
                            if (xmlNode5 != null)
                            {
                                passageData.lenth = float.Parse(xmlNode5.InnerText);
                            }
                            XmlNode xmlNode6 = xmlNode.SelectSingleNode("ceilingOffset");
                            if (xmlNode6 != null)
                            {
                                passageData.ceilingOffset = float.Parse(xmlNode6.InnerText);
                            }
                            XmlNode xmlNode7 = xmlNode.SelectSingleNode("floorOffset");
                            if (xmlNode7 != null)
                            {
                                passageData.floorOffset = float.Parse(xmlNode7.InnerText);
                            }
                            XmlNode xmlNode8 = xmlNode.SelectSingleNode("doorL");
                            if (xmlNode8 != null)
                            {
                                passageData.DoorL = xmlNode8.InnerText; 
                            }
                            XmlNode xmlNode9 = xmlNode.SelectSingleNode("doorR");
                            if (xmlNode9 != null)
                            {
                                passageData.DoorR = xmlNode9.InnerText;
                            }
                            XmlNode xmlNode10 = xmlNode.SelectSingleNode("nodeList");
                            i = 6;
                            if (xmlNode10 != null)
                            {
                                passageData.nodeRelativePositionY = float.Parse(xmlNode10.Attributes.GetNamedItem("y").InnerText);
                                XmlNodeList xmlNodeList2 = xmlNode10.SelectNodes("node");
                                if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
                                {
                                    //passageData.leftelevatorIndex = -1;
                                    IEnumerator enumerator4 = xmlNodeList2.GetEnumerator();
                                    try
                                    {
                                        while (enumerator4.MoveNext())
                                        {
                                            object obj4 = enumerator4.Current;
                                            XmlNode xmlNode11 = (XmlNode)obj4;
                                            //passageObjectModel.AddAttachedSefira(xmlNode9.InnerText);
                                            float x = float.Parse(xmlNode11.Attributes.GetNamedItem("x").InnerText);
                                            passageData.nodeRelativePositionX.Add(x);
                                            if (xmlNode11.Attributes.GetNamedItem("door") != null)
                                            {
                                                /*
                                                if (passageData.leftelevatorIndex == -1)
                                                {
                                                    passageData.leftelevatorIndex = passageData.nodeRelativePositionX.Count - 1;
                                                }
                                                else
                                                {
                                                    passageData.rightelevatorIndex = passageData.nodeRelativePositionX.Count - 1;
                                                }*/
                                            }
                                            if (passageData.type == PassageType.VERTICAL && xmlNode11.Attributes.GetNamedItem("elevator") != null)
                                            {
                                                passageData.elevator = xmlNode11.Attributes.GetNamedItem("elevator").InnerText;
                                            }
                                        }
                                    }
                                    finally
                                    {
                                        IDisposable disposable2;
                                        if ((disposable2 = (enumerator4 as IDisposable)) != null)
                                        {
                                            disposable2.Dispose();
                                        }
                                    }
                                }
                            }
                            XmlNode xmlNode12 = xmlNode.SelectSingleNode("neededPositions");
                            if(xmlNode12 != null)
                            {
                                XmlNodeList xmlNodeList3 = xmlNode12.SelectNodes("neededPosition");
                                if (xmlNodeList3 != null && xmlNodeList3.Count > 0)
                                {
                                    //passageData.leftelevatorIndex = -1;
                                    IEnumerator enumerator4 = xmlNodeList3.GetEnumerator();
                                    try
                                    {
                                        while (enumerator4.MoveNext())
                                        {
                                            object obj4 = enumerator4.Current;
                                            XmlNode xmlNode13 = (XmlNode)obj4;
                                            //passageObjectModel.AddAttachedSefira(xmlNode9.InnerText);
                                            float x = float.Parse(xmlNode13.Attributes.GetNamedItem("offset").InnerText);
                                            passageData.neededPositions.Add(x);
                                            passageData.AddNode(x);
                                            if (xmlNode13.Attributes.GetNamedItem("direction") != null)
                                            {
                                                passageData.neededPositionsTopOrBottom.Add(xmlNode13.Attributes.GetNamedItem("direction").InnerText);
                                            }
                                            else
                                            {
                                                passageData.neededPositionsTopOrBottom.Add("Bottom");
                                            }
                                        }
                                    }
                                    finally
                                    {
                                        IDisposable disposable2;
                                        if ((disposable2 = (enumerator4 as IDisposable)) != null)
                                        {
                                            disposable2.Dispose();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/ReadPassageData.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
        }

        public void ReadSefiraData()
        {
            this.loaded = true;
            int sefiraenum = 13;
            int i = 0;
            try
            {
                bool flag = File.Exists(Harmony_Patch.path + "/MapGraphBuild/BaseSefiraPackages.txt");
                if (flag)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    string xml = File.ReadAllText(Harmony_Patch.path + "/MapGraphBuild/BaseSefiraPackages.txt");
                    xmlDocument.LoadXml(xml);
                    IEnumerator enumerator = xmlDocument.SelectSingleNode("SefiraPackageData_list").SelectNodes("sefiraPackage").GetEnumerator();
                    i = 1;
                    while (enumerator.MoveNext())
                    {
                        sefiraenum++;
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        SefiraPackageData sefiraPackage = new SefiraPackageData();
                        XmlAttributeCollection attributes = xmlNode.Attributes;

                        i = 2;
                        if (attributes.GetNamedItem("name") != null)
                        {
                            sefiraPackage.name = attributes.GetNamedItem("name").InnerText;
                        }
                        if (xmlNode.Attributes.GetNamedItem("level") != null)
                        {
                            sefiraPackage.level = int.Parse(xmlNode.Attributes.GetNamedItem("level").InnerText);
                        }
                        if (xmlNode.SelectSingleNode("sefiraName") != null)
                        {
                            
                            sefiraPackage.sefiraName = xmlNode.SelectSingleNode("sefiraName").InnerText;
                        }

                        if (xmlNode.SelectSingleNode("ActSefiraName") != null)
                        {

                            sefiraPackage.ActSefiraName = xmlNode.SelectSingleNode("ActSefiraName").InnerText;
                        }
                        SefiraUIColor sefiraUIColor = new SefiraUIColor() ;
                        sefiraPackage.sefiraEnum = (SefiraEnum)sefiraenum;
                        SefiraUIColor actsefiraUIColor = UIColorManager.instance.GetSefiraColor(SefiraName.GetSefiraEnum(sefiraPackage.ActSefiraName));
                        
                        //File.WriteAllText(Harmony_Patch.path + "/sefiraenum.txt", sefiraPackage.sefiraEnum.ToString());
                        sefiraUIColor.sefira = (SefiraEnum)sefiraenum;
                        if (xmlNode.SelectSingleNode("ImageColor") != null)
                        {
                            Color white = actsefiraUIColor.imageColor;
                            ColorUtility.TryParseHtmlString(xmlNode.SelectSingleNode("ImageColor").InnerText, out white);
                            sefiraUIColor.imageColor = white;
                        }
                        if (xmlNode.SelectSingleNode("TextColor") != null)
                        {
                            Color white = actsefiraUIColor.textColor;
                            ColorUtility.TryParseHtmlString(xmlNode.SelectSingleNode("TextColor").InnerText, out white);
                            sefiraUIColor.textColor= white;
                        }
                        if (xmlNode.SelectSingleNode("UIColor1") != null)
                        {
                            Color white = actsefiraUIColor.ui_1;
                            ColorUtility.TryParseHtmlString(xmlNode.SelectSingleNode("UIColor1").InnerText, out white);
                            sefiraUIColor.ui_1 = white;
                        }

                        if (xmlNode.SelectSingleNode("UIColor2") != null)
                        {
                            Color white = actsefiraUIColor.ui_2;
                            ColorUtility.TryParseHtmlString(xmlNode.SelectSingleNode("UIColor2").InnerText, out white);
                            sefiraUIColor.ui_2 = white;
                        }
                        if (xmlNode.SelectSingleNode("DisabledColor") != null)
                        {
                            Color white = Color.white;
                            ColorUtility.TryParseHtmlString(xmlNode.SelectSingleNode("DisabledColor").InnerText, out white);
                            sefiraPackage.DisabledColor = white;
                        }
                        sefiraPackage.sefiraColor = sefiraUIColor;
                        XmlNode xmlNode10 = xmlNode.SelectSingleNode("passageDataList");
                        i = 6;
                        if (xmlNode10 != null)
                        {
                            XmlNodeList xmlNodeList2 = xmlNode10.SelectNodes("passage");
                            if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
                            {
                                IEnumerator enumerator4 = xmlNodeList2.GetEnumerator();
                                try
                                {
                                    while (enumerator4.MoveNext())
                                    {
                                        object obj4 = enumerator4.Current;
                                        XmlNode xmlNode11 = (XmlNode)obj4;
                                        long id = long.Parse(xmlNode11.Attributes.GetNamedItem("id").InnerText);
                                        PassageData passageData;
                                        if (this.passages.ContainsKey(id))
                                        {
                                            this.passages.TryGetValue(id, out passageData);
                                            if (passageData.spRoom != null)
                                            {
                                                sefiraPackage.specialrooms.Add(passageData);

                                            }
                                            else if (passageData.type == PassageType.SEFIRA)
                                            {
                                                sefiraPackage.sefira = passageData;
                                            }
                                            else if (passageData.type == PassageType.DEPARTMENT)
                                            {
                                                sefiraPackage.depts.Add(passageData);
                                            }
                                            else if (passageData.type == PassageType.VERTICAL)
                                            {
                                                sefiraPackage.elevators.Add(passageData);
                                            }
                                            else if (passageData.type == PassageType.HORIZONTAL)
                                            {
                                                sefiraPackage.passages.Add(passageData);
                                            }
                                        }

                                    }

                                }
                                finally
                                {
                                    IDisposable disposable2;
                                    if ((disposable2 = (enumerator4 as IDisposable)) != null)
                                    {
                                        disposable2.Dispose();
                                    }
                                }
                            }
                        }
                        /*
                    XmlNode xmlNode12 = xmlNode.SelectSingleNode("sectionsDataList");
                    i = 6;
                    if (xmlNode12 != null)
                    {
                        XmlNodeList xmlNodeList2 = xmlNode12.SelectNodes("section");
                        if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
                        {
                            IEnumerator enumerator4 = xmlNodeList2.GetEnumerator();
                            try
                            {
                                while (enumerator4.MoveNext())
                                {
                                    object obj4 = enumerator4.Current;
                                    XmlNode xmlNode13 = (XmlNode)obj4;
                                    long id = long.Parse(xmlNode13.Attributes.GetNamedItem("id").InnerText);
                                        sefiraPackage.sectionIds.Add(id);


                                }

                            }
                            finally
                            {
                                IDisposable disposable2;
                                if ((disposable2 = (enumerator4 as IDisposable)) != null)
                                {
                                    disposable2.Dispose();
                                }
                            }
                        }
                    }*/
                        this.sefiraPackageDatas.Add(sefiraPackage); 
                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/ReadSefiraPackageError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
            //this.loaded = true;
        }
        public static MapCreater Instance
        {
            get
            {
                if (MapCreater._instance == null)
                {
                    MapCreater._instance = new MapCreater();
                    MapCreater._instance.restart = false;
                }
                return MapCreater._instance;
            }
        }
        public bool restart;
        public readonly float Ygapdistance = 2;

        public readonly float Xgapdistance = 1;
        private static MapCreater _instance = new MapCreater();
        public List<SefiraObject> curtSefiraObjects = new List<SefiraObject>();
        public SefiraCreatedMap sefira =new SefiraCreatedMap();
        public List<SefiraPackageData> sefiraPackageDatas = new List<SefiraPackageData>();
        public Dictionary<string, MapSefiraArea> map =new Dictionary<string, MapSefiraArea>();

        public Dictionary<long, PassageData> passages = new Dictionary<long, PassageData>();
        /*
        public List<PassageData> passages = new List<PassageData>();
        
        public List<PassageData> depts = new List<PassageData>();
        public List<PassageData> elevators = new List<PassageData>();
        public List<PassageData> specialrooms = new List<PassageData>();
        public List<PassageData> sefiras = new List<PassageData>();
        */
        public PassageData elevatorRoom = new PassageData();
        public PassageData IsolateRoom = new PassageData();
        public bool loaded;
        public bool mapLoaded { get; private set; }
        public bool mapCreated { get; private set; }
        public float lastBuildposition;
    }
    public class SefiraCreatedMap: List<CreatedSefiraPackage>
    {
        public Dictionary<string, object> GetSaveData()
        {
            int n = 0;
            Dictionary<string, object> dic= new Dictionary<string, object>();
            try { 
            foreach (var package in this)
            {
                    n = 0;
                Dictionary<string, object> dicpackage = new Dictionary<string, object>();
                Dictionary<string, object> dicfloors = new Dictionary<string, object>();
                foreach (var floor in package.floors)
                {
                    Dictionary<string, object> dicfloor = new Dictionary<string, object>();
                    dicfloor.Add("floor", floor.floor);
                    dicfloor.Add("position", floor.position);
                    Dictionary<string, object> dicfloorunit = new Dictionary<string, object>();
                    for (int i = 0; i < floor.passageDatas.Count; i++)
                    {
                        dicfloorunit.Add(i.ToString(), new Dictionary<string, object>()
                        {
                            {
                                "room",floor.passageDatas[i].id
                            },
                            {
                                "position", floor.passageDatas[i].position
                            },
                            {
                                "nodeRelativePositionX", floor.passageDatas[i].nodeRelativePositionX
                            }
                        });
                    }
                    dicfloor.Add("rooms", dicfloorunit);
                    dicfloors.Add(floor.floor.ToString(), dicfloor);
                }
                n = 1;
                dicpackage.Add("floors",dicfloors);
                Dictionary<string, object> dicspecials = new Dictionary<string, object>();
                foreach (var floor in package.specialrooms)
                {
                    Dictionary<string, object> dicspecial = new Dictionary<string, object>();
                    dicspecial.Add("downfloor", floor.downfloor);
                    if (floor.elevator!=null)
                    {
                        dicspecial.Add("elevator", floor.elevator.id);
                    }
                    dicspecial.Add("hasElevator", floor.hasElevator);

                    Dictionary<string, object> dicfloorunit = new Dictionary<string, object>();
                    n = 2;
                    for (int i = 0; i < floor.specialRoomDatas.Count; i++)
                    {
                        Dictionary<string, object> connectNodeList = new Dictionary<string, object>();
                        for (int j = 0; j < floor.specialRoomDatas[i].connectNodeDatas.Count; j++)
                        {
                            ConnectNodeData connectData = floor.specialRoomDatas[i].connectNodeDatas[j];
                            connectNodeList.Add(j.ToString(), new Dictionary<string, object>()
                            {
                                {
                                    "connectedfloor", connectData.connected.floor
                                },
                                {
                                    "connectedIndex", package.floors[connectData.connected.floor - 1].passageDatas.IndexOf(connectData.connected)
                                },
                                {
                                    "relativePositionX", connectData.RelativePositionX
                                },
                                {
                                    "relativePositionX_orig", connectData.RelativePositionX_orig
                                }
                            });
                        }
                        dicfloorunit.Add(i.ToString(), new Dictionary<string, object>()
                        {
                            {
                                "room",floor.specialRoomDatas[i].room.id
                            },
                            {
                                "position", floor.specialRoomDatas[i].room.position
                            },
                            {
                                "relativePositionY", floor.specialRoomDatas[i].RelativePositionY
                            },
                            {
                                "connectNodeDatas", connectNodeList
                            }
                        });
                    }
                    n = 3;
                    dicspecial.Add("specialRooms", dicfloorunit);
                    Dictionary<string, object> dicgaps = new Dictionary<string, object>();
                    for (int  i = 0; i < floor.gaps.Count; i++)
                    {
                        GapData room = floor.gaps[i];
                        dicgaps.Add(i.ToString(), new Dictionary<string, object>()
                        {
                            {
                                "wide", room.wide
                            },
                            {
                                "hight", room.hight
                            },
                            {
                                "X", room._Xoffset
                            },
                            {
                                "Y", room._Yoffset
                            },
                            {
                                "banList", room.BannedList
                            }
                        });
                    }
                    n = 4;
                    dicspecial.Add("gaps", dicgaps);
                    dicspecials.Add(floor.downfloor.ToString(),dicspecial);
                }
                n = 5;
                dicpackage.Add("specialrooms", dicspecials);
                dic.Add("15", dicpackage);
            }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/GetSaveData.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
    }));
            }
return dic;
        }
    }
    public class SefiraPackageData
    {
        public string name;
        public int level;
        public SefiraEnum sefiraEnum;
        public string sefiraName;
        public SefiraUIColor sefiraColor;
        public Color DisabledColor;
        public string ActSefiraName;
        public PassageData sefira = new PassageData();
        public List<PassageData> passages = new List<PassageData>();
        public List<PassageData> depts = new List<PassageData>();
        public List<PassageData> elevators = new List<PassageData>();
        public List<PassageData> specialrooms = new List<PassageData>();
        /*
        public List<long> sectionIds =new List<long>();
        public List<SectionData> sections = new List<SectionData>();*/
    }
    public class CreatedSefiraPackage
    {
        public Sefira Sefira;
        public SefiraEnum SefiraEnum;
        public List<CreatedSefiraFloor> floors = new List<CreatedSefiraFloor>();
        public List<PassagesAndElevatorBetweenFloors> specialrooms = new List<PassagesAndElevatorBetweenFloors>();
        public List<SectionBase> activeSection = new List<SectionBase>();
        //public 
        public List<GapData> GetNextFloorGapList(CreatedSefiraFloor floor)
        {
            if (floor.floor >= floors.Count)
            {
                return null;
            }
            List<GapData> gaps = new List<GapData>();
            //List<GapData> __result = new List<GapData>();
            try
            {
                int num = 0;
                string text = string.Empty;
                foreach (PassageData passage in floor.passageDatas)
                {
                    CreatedSefiraFloor nextFloor = floors[floor.floor];
                    float basehight = nextFloor.position - floor.position - passage.floorOffset;
                    int index1 = nextFloor.GetPassageIndexByPosition(passage.position - (passage.lenth / 2));
                    int index2 = nextFloor.GetPassageIndexByPosition(passage.position + (passage.lenth / 2));
                    for (int i = index1; i < index2 + 1; i++)
                    {
                        GapData gapData = new GapData();
                        PassageData passageNextfloor = nextFloor.passageDatas[i];
                        //float distance1= passage.position - passage.lenth / 2- passageNextfloor.position;
                        float wide = Mathf.Abs(Mathf.Max(passageNextfloor.position - (passageNextfloor.lenth / 2), passage.position - (passage.lenth / 2)) - Mathf.Min(passageNextfloor.position + (passageNextfloor.lenth / 2), passage.position + (passage.lenth / 2)));
                        float hight = basehight - passageNextfloor.ceilingOffset;
                        gapData.wide = wide;
                        gapData.hight = hight;
                        gapData._Xoffset = Mathf.Max(passageNextfloor.position - (passageNextfloor.lenth / 2), passage.position - (passage.lenth / 2)) + (wide / 2);
                        gapData._Yoffset = floor.position + passage.floorOffset + (hight / 2);
                        //gapData.basePassage = passage;
                        gaps.Add(gapData);
                        text += floor.floor.ToString() + "_" + num.ToString() + gapData.ToString() + "\n";
                    }
                    num++;
                }
            for (int i = 0; i < gaps.Count; i++)
            {
                GapData gapData = gaps[i];
                List<GapData> samehightgapList = new List<GapData>();
                for(int j = i; j < gaps.Count; j++)
                {
                    if(gaps[j].hight != gapData.hight|| gaps[j]._Yoffset != gapData._Yoffset)
                    {
                        break;
                    }
                    samehightgapList.Add(gaps[j]);
                }
                foreach (GapData replaceddata in samehightgapList)
                {
                    gaps.Remove(replaceddata);
                }
                if (samehightgapList.Count > 1)
                {
                    GapData gapDataLast = samehightgapList[samehightgapList.Count - 1];
                    GapData gap = new GapData();
                    gap.hight = gapData.hight;
                    gap._Yoffset = gapData._Yoffset;
                    gap.wide = (gapData.wide/2)+ (gapDataLast.wide/2)+ Mathf.Abs(gapDataLast._Xoffset- gapData._Xoffset);
                    gap._Xoffset = (gapData._Xoffset - (gapData.wide / 2) )+ (gap.wide / 2);
                    gaps.Insert(i, gap);
                }
                else
                {
                    gaps.Insert(i,gapData);
                }
                }
                File.WriteAllText(Harmony_Patch.path + "/GapsPre.txt", text);
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/GetNextFloorGapListError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

}));
            }
            return gaps;
        }
        public List<GapData> GetLastFloorGapList(CreatedSefiraFloor floor)
        {
            if (floor.floor >= floors.Count||floor.floor<=1)
            {
                return null;
            }
            List<GapData> gaps = new List<GapData>();
            //List<GapData> __result = new List<GapData>();
            foreach (PassageData passage in floor.passageDatas)
            {
                GapData gapData = new GapData();
                CreatedSefiraFloor nextFloor = floors[floor.floor];
                float basehight = floor.position- nextFloor.position- passage.ceilingOffset;
                int index1 = floors[floor.floor-2].GetPassageIndexByPosition(passage.position - (passage.lenth / 2));
                int index2 = floors[floor.floor-2].GetPassageIndexByPosition(passage.position + (passage.lenth / 2));
                for (int i = index1; i < index2+1; i++)
                {
                    PassageData passageNextfloor = nextFloor.passageDatas[i];
                    //float distance1= passage.position - passage.lenth / 2- passageNextfloor.position;
                    float wide = Mathf.Abs(nextFloor.passageDatas[i].lenth / 2) - Mathf.Abs(passage.position - (passage.lenth / 2) - passageNextfloor.position);
                    float hight = basehight - passageNextfloor.floorOffset;
                    gapData.wide = wide;
                    gapData.hight = hight;
                    gapData._Xoffset = passage.position - (passage.lenth / 2) + (wide / 2);
                    gapData._Yoffset = floor.position + passage.ceilingOffset + hight / 2;
                    //gapData.basePassage = passage;
                    gaps.Add(gapData);
                }
            }
            for (int i = 0; i < gaps.Count; i++)
            {
                GapData gapData = gaps[i];
                List<GapData> samehightgapList = new List<GapData>();
                for (int j = i; j < gaps.Count; j++)
                {
                    if (gaps[j].hight != gapData.hight || gaps[j]._Yoffset != gapData._Yoffset)
                    {
                        break;
                    }
                    samehightgapList.Add(gaps[j]);
                    gaps.Remove(gaps[j]);
                }
                if (samehightgapList.Count > 1)
                {
                    GapData gapDataLast = samehightgapList[samehightgapList.Count - 1];
                    GapData gap = new GapData();
                    gap.hight = gapData.hight;
                    gap._Yoffset = gapData._Yoffset;
                    gap.wide = (gapData.wide / 2) + (gapDataLast.wide / 2) + Mathf.Abs(gapDataLast._Xoffset - gapData._Xoffset);
                    gap._Xoffset = (gapData._Xoffset + gapDataLast._Xoffset) / 2;
                    gaps.Insert(i, gap);
                }
                else
                {
                    gaps.Insert(i, gapData);
                }
            }
            return gaps;
        }

        public bool GetSpecialRoomDoorAvailable(PassageData passage, GapData gap, int floor, out List<ConnectNodeData> connectdatas)
        {
            bool __result = true;
            connectdatas = new List<ConnectNodeData>();
            int num = 0;
            try
            {
                float minx = gap._Xoffset - (gap.wide / 2);
                float maxx = gap._Xoffset + (gap.wide / 2);
                if (this.CanGetRandomPositionWithFloor(minx, maxx, passage, floor-1, out float position))
                {
                    passage.position = position;
                }
                else
                {
                    return false;
                }
                num = 1;
                for (int i = 0; i < passage.neededPositions.Count; i++)
                {
                    if (i <= passage.neededPositionsTopOrBottom.Count - 1)
                    {
                        int floor_ = floor-1;
                        if(passage.neededPositionsTopOrBottom[i] == "Any")
                        {
                            PassageData connect_ = floors[floor_].GetPassageByPosition(passage.position + passage.neededPositions[i]);
                            if (connect_ == null)
                            {
                                __result = false;
                                connectdatas = new List<ConnectNodeData>();
                                floor_ -= 1;
                            }
                            else if (floors[floor_].AddSpecialroomNodeByPosition(passage.position + passage.neededPositions[i], out float relativePosition))
                            {
                                connectdatas.Add(new ConnectNodeData
                                {
                                    connected = connect_,
                                    RelativePositionX = relativePosition,
                                    RelativePositionX_orig = passage.neededPositions[i]
                                });
                                continue;
                            }
                            else
                            {
                                __result = false;
                                connectdatas = new List<ConnectNodeData>();
                                floor_ -= 1;
                            }
                        }
                        if (passage.neededPositionsTopOrBottom[i] == "Top")
                        {
                            floor_ -= 1;
                        }
                        num = 2;
                        PassageData connect = floors[floor_].GetPassageByPosition(passage.position + passage.neededPositions[i]);
                        if (connect == null)
                        {
                            __result = false;
                            connectdatas = new List<ConnectNodeData>();
                            break;
                        }
                        else if (floors[floor_].AddSpecialroomNodeByPosition(passage.position + passage.neededPositions[i], out float relativePosition))
                        {
                            connectdatas.Add(new ConnectNodeData
                            {
                                connected = connect,
                                RelativePositionX = relativePosition,
                                RelativePositionX_orig = passage.neededPositions[i]
                            });
                        }
                        else
                        {
                            __result = false;
                            connectdatas = new List<ConnectNodeData>();
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/GetSpecialRoomDoorAvailableError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            num.ToString()
                 }));
            }
            return __result;

        }

        public bool CanGetRandomPositionWithFloor(float min, float max, PassageData passage, int floor, out float result)
        {
            int num = 0;
            try
            { 
                List<List<Vector2>> list2 = new List<List<Vector2>>();//range2_min
                num = 1;
                Vector2 range = new Vector2(min + (passage.lenth/2), max - (passage.lenth / 2));
                list2.Add(new List<Vector2> { range });
                for (int i = 0; i < passage.neededPositions.Count; i++)
                {
                    List<Vector2> list1 = new List<Vector2>();//range1_min
                    if (i <= passage.neededPositionsTopOrBottom.Count - 1)
                    {
                        int floor_ = floor;
                        if (passage.neededPositionsTopOrBottom[i] == "Any")
                        {
                            int index3 = floors[floor_].GetPassageIndexByPosition(min);
                            int index4 = floors[floor_].GetPassageIndexByPosition(max);
                            for (int k = index3; k < index4 + 1; k++)
                            {
                                Vector2 vector = new Vector2(0, 0);
                                vector.x = Mathf.Max(min, floors[floor_].passageDatas[k].position - (floors[floor_].passageDatas[k].lenth / 2)) - passage.neededPositions[i];
                                vector.y = Mathf.Min(max, floors[floor_].passageDatas[k].position + (floors[floor_].passageDatas[k].lenth / 2)) - passage.neededPositions[i];
                                list1.Add(vector);
                            }
                            list2.Add(list1);
                            floor_ -= 1;
                        }
                        if (passage.neededPositionsTopOrBottom[i] == "Top")
                        {
                            floor_ -= 1;
                        }
                        int index1 = floors[floor_].GetPassageIndexByPosition(min);
                        int index2 = floors[floor_].GetPassageIndexByPosition(max);
                        for (int k = index1; k < index2+1; k++)
                        {
                            Vector2 vector = new Vector2(0, 0);
                            vector.x = Mathf.Max(min, floors[floor_].passageDatas[k].position - (floors[floor_].passageDatas[k].lenth / 2)) - passage.neededPositions[i];
                            vector.y = Mathf.Min(max, floors[floor_].passageDatas[k].position + (floors[floor_].passageDatas[k].lenth / 2)) - passage.neededPositions[i];
                            list1.Add(vector);
                        }
                        list2.Add(list1);
                    }
                }
                num = 2;
                for (int i = 0; i < list2.Count - 1; i++)
                {
                    List<Vector2> vectors = new List<Vector2>();
                    for (int j = 0; j < list2[i].Count; j++)
                    {
                        for (int k = 0; k < list2[i + 1].Count; k++)
                        {
                            if (Mathf.Max(list2[i][j].x, list2[i + 1][k].x) <= Mathf.Min(list2[i][j].y, list2[i + 1][k].y))
                            {
                                Vector2 vector = new Vector2(0, 0);
                                vector.x = Mathf.Max(list2[i][j].x, list2[i + 1][k].x);
                                vector.y = Mathf.Min(list2[i][j].y, list2[i + 1][k].y);
                                vectors.Add(vector);

                            }
                        }
                    }
                    list2.Remove(list2[i + 1]);
                    list2.Insert(i + 1, vectors);
                }
                num = 3;
                List<Vector2> vector2 = list2[list2.Count - 1];
                if (vector2.Count > 0)
                {
                    string strinnnnn = string.Empty;
                    foreach (Vector2 vector2_ in vector2)
                    {
                        strinnnnn += vector2_.x.ToString() + ":" + vector2_.y.ToString() + "\n";
                    }
                    List<float> lenth = new List<float>();
                    List<float> lenth2 = new List<float>();
                    foreach (Vector2 vector2_ in vector2)
                    {
                        lenth.Add(vector2_.y - vector2_.x);
                    }
                    float alllenth = 0;
                    foreach (float lenth_ in lenth)
                    {
                        alllenth += lenth_;
                        lenth2.Add(alllenth);
                    }
                    num = 4;
                    float value = UnityEngine.Random.value;
                    float lastradian = 0;
                    for (int i = 0; i < lenth2.Count; i++)
                    {

                        if (value <= Mathf.Abs(lenth2[i] / alllenth))
                        {
                            result = vector2[i].x + (value - lastradian) * alllenth;

                            return true;

                            //lenth2[i] - (Mathf.Abs(lenth2[i] / alllenth) - num)
                        }
                        lastradian = Mathf.Abs(lenth2[i] / alllenth);
                    }
                    num = 5;
                    result = 0;
                    return false;
                }
                else
                {
                    //File.WriteAllText(Harmony_Patch.path + "/CanGetRandomPositionError.txt", "");
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/CGRPW_Error.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            num.ToString()
    }));
            }
            result = 0;
            return false;
        }
       
    }

    public class CreatedSefiraFloor
    {
        public List<PassageData> passageDatas = new List<PassageData>();
        public int floor;
        public float position;

        public PassageData GetPassageByPosition(float position)
        {
            PassageData __result = null;
            float i = passageDatas[0].position - (passageDatas[0].lenth / 2);
            foreach (var passage in passageDatas)
            {
                
                __result = passage;
                i += passage.lenth;
                if (i > position)
                {
                    break;
                }
                i ++;
                if(i > position)
                {
                    __result = null;
                    break;
                }
            }
            return __result;
        }
        public int GetPassageIndexByPosition(float position)
        {
            //PassageData __result = null;
            float i = passageDatas[0].position - (passageDatas[0].lenth / 2);
            int index = -1;
            foreach (var passage in passageDatas)
            {

                // __result = passage;
                i += passage.lenth;
                index++;
                if (i > position)
                {
                    break;
                }
                i++;
                if (i > position)
                {
                    if (index < passageDatas.Count-1)
                    {
                        index ++;
                    }
                    //i = -1;
                    //__result = null;
                    break;
                }
            }
            return index;
        }
        public bool AddSpecialroomNodeByPosition(float position,out float __result)
        {
            __result = 0;
            PassageData targetpassage =null;
            float i = passageDatas[0].position - (passageDatas[0].lenth / 2);
            foreach (var passage in passageDatas)
            {

                targetpassage = passage;
                i += passage.lenth;
                if (i > position)
                {
                    break;
                }
                i++;
                if (i > position)
                {
                    targetpassage = null;
                    return false;
                }
            }
            if(targetpassage != null)
            {
                float pos =position - targetpassage.position;
                for (int j=0;j< targetpassage.nodeRelativePositionX.Count; j++)
                {
                    if (targetpassage.nodeRelativePositionX[j] > pos)
                    {
                        if (j == 0)
                        {
                            return false;
                        }
                        else
                        {
                           //File.WriteAllText(Harmony_Patch.path + "/targetget"+this.floor+"_"+pos+".txt", targetpassage.ToString()+"\n"+pos.ToString() + "\n"+ targetpassage.nodeRelativePositionX[j].ToString());
                            targetpassage.nodeRelativePositionX.Insert(j, pos);
                            __result = pos;
                        }
                        return true;
                    }
                    else if(targetpassage.nodeRelativePositionX[j] == pos)
                    {
                        __result = pos;
                        return true;
                    }
                }
               
            }
            return false;
        }
       
        //public List<PassageData> elevatorDatas = new List<PassageData>();
        //public float height;
       // public bool bulidDirectionRight;
    }
    public class PassagesAndElevatorBetweenFloors
    {
        //public List<PassageData> passageDatas = new List<PassageData>();
        public List<SpecialRoomData> specialRoomDatas = new List<SpecialRoomData>();
        public List<GapData> gaps = new List<GapData>();
        public bool hasElevator;
        public PassageData elevator;
        public int downfloor;
        //public List<PassageData> elevatorDatas = new List<PassageData>();
        //public float height;
       // public bool bulidDirectionRight;
    }

    public class PassageData
    {
        public int floor;
        public long id;
        public PassageType type;
        public float position;
        public float lenth;
        public float height;
        public float scale;
        public string wallheight;
        public string groundheight;
        public string scr;
        public string rabbit;
        public string elevator;
        public string DoorL;
        public string DoorR;
        public string spRoom;
        public bool firstBuild;
        public bool iselehub;
        public bool skipable;
        public string centerIndex;
        
        public float ceilingOffset;
        public float floorOffset;
        public List<float> nodeRelativePositionX = new List<float>();
        public float nodeRelativePositionY = 0;

        
        public List<float> neededPositions = new List<float>();
        public List<string> neededPositionsTopOrBottom = new List<string>();
        public PassageObjectModel targetpassage;
        public void AddNode(float position)
        {
            for (int j = 0; j < this.nodeRelativePositionX.Count; j++)
            {
                if (this.nodeRelativePositionX[j] > position&&j!=0)
                {
                    this.nodeRelativePositionX.Insert(j, position);
                    return;
                }
                else if (this.nodeRelativePositionX[j] == position)
                {
                    return;
                }
            }
            return;
        }
        public int GetNodeIndex(float position)
        {
             return this.nodeRelativePositionX.IndexOf(position);
          
        }
        public override string ToString()
        {
            return string.Concat(new object[]
            {
            base.ToString(),
            "::[楼层]",
            this.floor,
            " [type]",
            this.type.ToString(),
            " [位置]",
            this.position
            });
        }
    }
    //public List<int> UPelevatorIndex = new List<int>();
    //public List<int> UPspecialRoomDoorIndex = new List<int>();
    //public List<int> DOWNelevatorIndex = new List<int>();
    //public List<int> DOWNspecialRoomDoorIndex = new List<int>();

    public class ConnectNodeData
    {
        public PassageData connected;
        public float RelativePositionX;
        public float RelativePositionX_orig;
    }
    public class SpecialRoomData
    {
        public PassageData room;
        public float RelativePositionY;
        public List<ConnectNodeData> connectNodeDatas = new List<ConnectNodeData>();
    }
    public class GapData
    {
        public float wide;
        public float hight;
        public float _Xoffset;
        public float _Yoffset;

        public List<long> BannedList =new List<long>();
        public override string ToString()
        {
            return string.Concat(new object[]
            {
                base.ToString(),
                "::[宽]",
                "\n"+wide.ToString()+"\n",
                "::[高]",
                "\n"+hight.ToString()+"\n",
                "::[X]",
                "\n"+_Xoffset.ToString()+"\n",
                "::[Y]",
                "\n"+_Yoffset.ToString()+"\n"
            });
        }
    }
    public class MakeDarkEffect : MonoBehaviour
    {
        public static GameObject MakeImage(GameObject canvas)
        {
            GameObject gameObject = new GameObject();
            gameObject.transform.SetParent(canvas.transform);
            gameObject.transform.localScale = Vector3.one;
            Image image = gameObject.AddComponent<Image>();
            image.sprite = MakeDarkEffect.DarkSprite;
            RectTransform rectTransform = image.rectTransform;
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            return gameObject;
        }
        public static GameObject MakeCanvas(PassageObjectModel passage)
        {
            Collider2D collider2D = MakeDarkEffect.FindAttachCollider(passage);
            Vector2 vector = collider2D.bounds.min;
            Vector2 a = collider2D.bounds.max;
            GameObject gameObject = new GameObject("blackCanvas");
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            RectTransform component = canvas.GetComponent<RectTransform>();
            component.localScale = new Vector3(0.01f, 0.01f, 1f);
            component.pivot = new Vector2(0f, 0f);
            component.position = vector;
            component.sizeDelta = (a - vector) * 100f;
            canvas.sortingOrder = 10;
            canvas.worldCamera = Camera.main;
            gameObject.transform.SetParent(collider2D.transform);
            return gameObject;
        }

        public static GameObject MakeEffect(PassageObjectModel passage)
        {
            try
            {
                GameObject gameObject = MakeDarkEffect.MakeCanvas(passage);
                MakeDarkEffect.MakeImage(gameObject);
                gameObject.AddComponent<ImageWithHole>().attachPassage = passage;
                return gameObject;
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/MakeEffect.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

                }));
            }
            return null;
        }

        public static Collider2D FindAttachCollider(PassageObjectModel passage)
        {
            if (!MakeDarkEffect.passageColliderDict.Keys.Contains(passage))
            {
                File.WriteAllText(Harmony_Patch.path + "/CannotGet.txt", passage.GetId());
                return null;
            }
            return MakeDarkEffect.passageColliderDict[passage];
        }

        public static void LoadDictData()
        {
            MakeDarkEffect.passageColliderDict.Clear();
            foreach (UnitMouseEventTarget unitMouseEventTarget in UnityEngine.Object.FindObjectsOfType<UnitMouseEventTarget>())
            {
                bool flag = unitMouseEventTarget.GetCommandTargetModel() is PassageObjectModel;
                if (flag)
                {
                    MakeDarkEffect.passageColliderDict[unitMouseEventTarget.GetCommandTargetModel() as PassageObjectModel] = unitMouseEventTarget.GetComponent<Collider2D>();
                }
            }
        }

        public static Sprite DarkSprite
        {
            get
            {
                bool flag = MakeDarkEffect.darkSprite == null;
                if (flag)
                {
                    if (Harmony_Patch.textures.TryGetValue("shade", out Texture2D texture)) 
                    {
                        MakeDarkEffect.darkSprite = Sprite.Create(texture, new Rect(0f, 0f, (float)texture.width, (float)texture.height), new Vector2(0.5f, 0.5f)); 
                    }
                }
                return MakeDarkEffect.darkSprite;
            }
        }
        public static Dictionary<PassageObjectModel, Collider2D> passageColliderDict = new Dictionary<PassageObjectModel, Collider2D>();

        private static Sprite darkSprite;
    }

    public class ImageWithHole : MonoBehaviour
    {
        private void Start()
        {
            try
            {
                this.Speed = 1.0f;
                bool flag = ImageWithHole.holeShader == null;
                if (flag)
                {
                    ImageWithHole.holeShader = AssetLoader.ShaderAsset.LoadAsset<Shader>("holeshader");
                }
                this.maskImg = base.GetComponentInChildren<Image>();
                this.maskImg.material = new Material(ImageWithHole.holeShader);
                if (this.attachPassage != null)
                {
                    this.parentRect = this.maskImg.transform.parent.GetComponent<RectTransform>();
                    this.floodHeight = this.parentRect.sizeDelta.y;
                    this.parentRect.sizeDelta += Vector2.down * this.floodHeight;
                    this.maskImg.canvasRenderer.SetAlpha(0f);
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.dataPath + "/BaseMods/LCerror.txt", ex.Message + Environment.NewLine + ex.StackTrace);
            }
        }

        public static Vector2 ScreenPointToUILocalPoint(RectTransform parentRT, Vector2 screenPoint)
        {
            Camera main = Camera.main;
            Vector2 result;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRT, screenPoint, main, out result);
            result.x += parentRT.rect.width / 2f;
            result.y += parentRT.rect.height / 2f;
            return result;
        }

        private void Update()
        {
            try
            {
                if (this.attachPassage != null)
                {
                    if (this.IsDawn)
                    {
                        if (this.curFloodTime > 0f)
                        {
                            this.curFloodTime -= Time.deltaTime * this.Speed;
                            this.parentRect.sizeDelta -= Vector2.up * (Time.deltaTime * this.Speed / this.totFloodTime) * this.floodHeight;
                            this.maskImg.canvasRenderer.SetAlpha(this.curFloodTime / this.totFloodTime);
                        }
                    }
                    else
                    {
                        if (this.curFloodTime < this.totFloodTime)
                        {
                            this.curFloodTime += Time.deltaTime * this.Speed;
                            this.parentRect.sizeDelta += Vector2.up * (Time.deltaTime * this.Speed / this.totFloodTime) * this.floodHeight;
                            this.maskImg.canvasRenderer.SetAlpha(this.curFloodTime / this.totFloodTime);
                        }
                    }
                    int num = 0;
                    foreach (MovableObjectNode movableObjectNode in this.attachPassage.GetEnteredTargets())
                    {
                        bool flag4 = false;
                        UnitModel unit = movableObjectNode.GetUnit();
                        if (unit is CreatureModel)
                        {
                            CreatureModel creatureModel = (CreatureModel)unit;
                            if (false)
                            {
                                flag4 = true;
                                goto IL_1CB;
                            }
                        }
                        if (unit.HasUnitBuf((UnitBufType)123456))
                        {
                            continue;
                        }
                    IL_1CB:
                        Vector3 v = Camera.main.WorldToScreenPoint(movableObjectNode.GetUnit().GetCurrentViewPosition() + Vector3.up);
                        this.holeVecs[num] = ImageWithHole.ScreenPointToUILocalPoint(this.maskImg.GetComponentInParent<RectTransform>(), v);
                        if (flag4)
                        {
                            this.holeVecs[num].z = 400f;
                        }
                        else
                        {
                            this.holeVecs[num].z = 200f;
                        }
                        num++;
                    }
                    this.maskImg.material.SetVectorArray("_PointsArr", this.holeVecs);
                    this.maskImg.material.SetInt("_PointCount", num);
                }
                /*
                if (this.attachRoom != null)
                {
                    int value = 2;
                    Vector3 v2 = Camera.main.WorldToScreenPoint(this.attachRoom.TargetUnit.model.GetCurrentViewPosition() + Vector3.up * 1.5f);
                    Vector3 v3 = Camera.main.WorldToScreenPoint(this.attachRoom.TargetUnit.model.GetCurrentViewPosition() + new Vector3(4f, -1f) + Vector3.up * 1.5f);
                    this.holeVecs[0] = ImageWithHole.ScreenPointToUILocalPoint(this.maskImg.GetComponentInParent<RectTransform>(), v2);
                    this.holeVecs[0].z = 400f;
                    this.holeVecs[1] = ImageWithHole.ScreenPointToUILocalPoint(this.maskImg.GetComponentInParent<RectTransform>(), v3);
                    this.holeVecs[1].z = 400f;
                    this.maskImg.material.SetVectorArray("_PointsArr", this.holeVecs);
                    this.maskImg.material.SetInt("_PointCount", value);
                }*/
            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.dataPath + "/BaseMods/LCerror.txt", ex.Message + Environment.NewLine + ex.StackTrace);
            }
        }

        public static Shader holeShader;

        public Image maskImg;

        public List<Transform> lights = new List<Transform>();

        public PassageObjectModel attachPassage;

        public Vector4[] holeVecs = new Vector4[20];

        public bool IsDawn;

        public float Speed;

        public float totFloodTime = 15f;

        public float curFloodTime;

        public float floodHeight;

        private RectTransform parentRect;
    }
    public static class AssetLoader
    {
        public static Material TextureTomaterial(Texture2D texture2D)
        {
            Shader shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
            return new Material(shader)
            {
                mainTexture = texture2D
            };
        }
        public static AssetBundle ShaderAsset
        {
            get
            {
                try
                {
                    bool flag = AssetLoader.shaderAsset == null;
                    if (flag)
                    {
                        AssetLoader.shaderAsset = AssetBundle.LoadFromFile(Harmony_Patch.path + "/TestAssets/shaders");
                    }

                }
                catch (Exception ex)
                {

                    File.WriteAllText(Harmony_Patch.path + "/LoadAssetError.txt", string.Concat(new string[]
                    {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

                    }));
                }
                return AssetLoader.shaderAsset;
            }
        }

        public static AssetBundle TechnoUI
        {
            get
            {
                try
                {
                    bool flag = AssetLoader.technoUI == null;
                    if (flag)
                    {
                        AssetLoader.technoUI = AssetBundle.LoadFromFile(Harmony_Patch.path + "/TestAssets/technoui");
                    }

                }
                catch (Exception ex)
                {

                    File.WriteAllText(Harmony_Patch.path + "/LoadAssetError.txt", string.Concat(new string[]
                    {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

                    }));
                }
                return AssetLoader.technoUI;
            }
        }
        public static AssetBundle SefiraPanelAsset
        {
            get
            {
                try
                {
                    bool flag = AssetLoader.sefirapanelAsset== null;
                    if (flag)
                    {
                        AssetLoader.sefirapanelAsset = AssetBundle.LoadFromFile(Harmony_Patch.path + "/TestAssets/sefirapanel");
                    }

                }
                catch (Exception ex)
                {

                    File.WriteAllText(Harmony_Patch.path + "/LoadAssetError.txt", string.Concat(new string[]
                    {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

                    }));
                }
                return AssetLoader.sefirapanelAsset;
            }
        }
        public static AssetBundle Support
        {
            get
            {
                try
                {
                    bool flag = AssetLoader.support == null;
                    if (flag)
                    {
                        AssetLoader.support = AssetBundle.LoadFromFile(Harmony_Patch.path + "/TestAssets/support");
                    }

                }
                catch (Exception ex)
                {

                    File.WriteAllText(Harmony_Patch.path + "/LoadAssetError.txt", string.Concat(new string[]
                    {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

                    }));
                }
                return AssetLoader.support;
            }
        }
        public static AssetBundle Rose
        {
            get
            {
                try
                {
                    bool flag = AssetLoader.rose == null;
                    if (flag)
                    {
                        AssetLoader.rose = AssetBundle.LoadFromFile(Harmony_Patch.path + "/TestAssets/rose");
                    }

                }
                catch (Exception ex)
                {

                    File.WriteAllText(Harmony_Patch.path + "/LoadAssetError.txt", string.Concat(new string[]
                    {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,

                    }));
                }
                return AssetLoader.rose;
            }
        }
        private static AssetBundle rose;
        private static AssetBundle support;
        private static AssetBundle sefirapanelAsset;
        private static AssetBundle technoUI;
        private static AssetBundle shaderAsset;
    }

    
}
namespace MonoStageSet
{
   
    public class MonoTest: MonoStageSetBase
    {
        public override void OnAgentChecking(AgentModel agent)
        {
            base.OnAgentChecking(agent);
            this.checkpoint += Time.deltaTime;
            if(this.checkpoint > 5)
            {
                this.checkover = true;
                this.model.Break();
                EnergyModel.instance.AddEnergy(10);
            }
        }
        public override void OnClick()
        {
            try
            {
                base.OnClick();
                this.model.range = 3;
                Notice.instance.Send("AddSystemLog", new object[]
            {
            "OnClick"
            });
                if (SefiraManager.instance.GetSefira((SefiraEnum)14).agentList[0] != null) 
                {
                    SefiraManager.instance.GetSefira((SefiraEnum)14).agentList[0].CheckStageSet(this.model);
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/OnClick.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine
    }));
            }
        }
        public override void OnViewInit(MonoStageSetUnit unit)
        {
            base.OnViewInit(unit);
            this._animscript = (MonoTestAnim)unit.animTarget;
            this._animscript.SetScript(this);
        }

        private MonoTestAnim _animscript;
        public float checkpoint;
    }
    public class MonoTestAnim : MonoStageSetAnimScript
    {
        public void SetScript(MonoTest script)
        {
            this.script = script;
            this.skeletonAnimator.state.SetAnimation(0, "animation", true);
        }
        public MonoTest script;
    }
    public class MonoStageSetManager
    {
        public static MonoStageSetManager instance
        {
            get
            {
                if (MonoStageSetManager._instance == null)
                {
                    MonoStageSetManager._instance = new MonoStageSetManager();
                }
                return MonoStageSetManager._instance;
            }
        }
        public void BuildMonoStageSet(LcIdLong lcid, MapNode node,float distance)
        {
            int num = 0;
            try
            {
                long instanceId;
                this.nextInstId = (instanceId = this.nextInstId) + 1L;
                MonoStageSetModel model = new MonoStageSetModel(instanceId);
                MonoStageSetTypeData data = MonoStageSetTypeList.instance.GetDataTest();
                object obj = null;
                num = 1;
                foreach (Assembly assembly in Add_On.instance.AssemList)
                {
                    foreach (Type type in assembly.GetTypes())
                    {
                        if (type.Name == data.script)
                        {
                            obj = Activator.CreateInstance(type);
                            break;
                        }
                    }
                }
                num = 2;
                data.positionfix = distance;
                data.positonMapNode = node;
                model.script = (MonoStageSetBase)obj;
                model.metaInfo = data;
                model.metadataId = lcid.id;
                model.isbreak = false;
                model.script.SetModel(model);
                model.script.OnInit();
                num = 3;
                this.RegisterMonoStageSet(model);
                num = 4;
                this.AddMonoStageSetAnim(model);
                model.baseMaxHp = model.metaInfo.maxhp;
                model.hp = model.maxHp;
                Notice.instance.Send("AddSystemLog", new object[]
       {
           node.GetPosition().ToString()
       }); 
            }
            catch (Exception ex)
            {
                File.WriteAllText(Harmony_Patch.path + "/MonoStageSetAnimation.txt", string.Concat(new string[]
                {
                    ex.Message,
                    Environment.NewLine,
                    ex.StackTrace,
                    Environment.NewLine,
                    num.ToString()
                }));
            }
        }
        public void RegisterMonoStageSet(MonoStageSetModel model)
        {
            model.GetMovableNode().SetActive(true);
            this.stageSetList.Add(model);
            if(model.metaInfo.positonMapNode ==null)
            {
                File.WriteAllText(Harmony_Patch.path + "/positonMapNodeNull.txt", "");
            }
            Notice.instance.Send(NoticeNameExtra.AddStageSet, new object[]
            {
            model
            });
        }
        public void GetMouseTargetData()
        {
            CreatureUnit gameObject = ResourceCache.instance.LoadPrefab("Unit/CreatureBase").GetComponent<CreatureUnit>(); 
            List<Component> comList = new List<Component>();
            string testdata = string.Empty;
            foreach (var component in gameObject._unitMouseEventTarget.GetComponents<Component>())
            {
                testdata += component.GetType().Name +"\n";
                
                
                comList.Add(component);
            }
            BoxCollider2D box = gameObject.defaultMouseTarget.GetComponent<BoxCollider2D>();
            if (!box.isTrigger)
            {
                File.WriteAllText(Harmony_Patch.path + "/isTrigger.txt", "");
            }
            if (!box.usedByEffector)
            {
                File.WriteAllText(Harmony_Patch.path + "/UsedbyEffectorTrigger.txt", "");
            }
            if (!box.usedByComposite)
            {
                File.WriteAllText(Harmony_Patch.path + "/UsedbyComposite.txt", "");
            }
            if (box.autoTiling)
            {
                File.WriteAllText(Harmony_Patch.path + "/autoTiling.txt", "");
            }
            File.WriteAllText(Harmony_Patch.path + "/Offset.txt", box.offset.x.ToString()+"\n"+box.offset.y.ToString()); 
            File.WriteAllText(Harmony_Patch.path + "/Size.txt", box.size.x.ToString() + "\n" + box.size.y.ToString());
            File.WriteAllText(Harmony_Patch.path + "/Edge.txt", box.edgeRadius.ToString());
            File.WriteAllText(Harmony_Patch.path + "/testdata.txt", testdata);

        }
        public void AddMonoStageSetAnim(MonoStageSetModel model)
        {
            int num = 0;
            try
            {
                //this.GetMouseTargetData();
                GameObject component =new GameObject();
                string competents = string.Empty;

                GameObject Mousetarget = new GameObject();
                Mousetarget.AddComponent<UnitMouseEventTarget>();
                Mousetarget.transform.SetParent(component.transform, false);
                Mousetarget.AddComponent<BoxCollider2D>();
                BoxCollider2D boxCollider = Mousetarget.GetComponent<BoxCollider2D>();
                boxCollider.size =new Vector2(3,4);
                boxCollider.isTrigger = false;
                boxCollider.usedByComposite = false;
                boxCollider.usedByEffector = false;
                boxCollider.transform.localPosition = Vector3.zero;
                boxCollider.offset = Vector3.zero;

                //UnityEngine.Object.Destroy(component.GetComponent<CreatureUnit>());
               
                num= 2;
                //File.WriteAllText(Harmony_Patch.path + "/CreatureBaseCompetens.txt", competents);
              
                //File.WriteAllText(Harmony_Patch.path + "/CreatureBaseLasted.txt", competentsLeft);
                num = 20;
                MonoStageSetUnit unit = component.AddComponent<MonoStageSetUnit>();
                unit._unitMouseEventTarget = Mousetarget.GetComponent<UnitMouseEventTarget>();
                unit._unitMouseEventTarget.target = unit;
                num = 21;
                unit.model = model;
                num = 22;
                //component.transform.SetParent(EffectLayer.currentLayer.transform, false);
                component.transform.SetParent(CreatureLayer.currentLayer.transform, false);
                num = 23;
                model.SetUnit(unit);
                num= 24;
                GameObject gameObject = new GameObject();
                num = 3;
                SkeletonDataAsset skeletonDataAsset;
                bool flag = Add_On.instance.EffectList.TryGetValue(model.metaInfo.anim, out skeletonDataAsset);
                if (flag)
                {
                    num = 4;
                    gameObject = SkeletonAnimation.NewSkeletonAnimationGameObject(skeletonDataAsset).gameObject;
                    SkeletonAnimation component2 = gameObject.GetComponent<SkeletonAnimation>();
                    gameObject.SetActive(true);
                    Type type = LobotomyBaseMod.ExtenionUtil.GetType(model.metaInfo.anim);
                    gameObject.AddComponent(type);
                    unit.animTarget = gameObject.GetComponent<MonoStageSetAnimScript>();
                    component.transform.SetParent(CreatureLayer.currentLayer.transform, false);
                    gameObject.transform.SetParent(component.transform, false);
                    gameObject.GetComponent<MonoStageSetAnimScript>().skeletonAnimator = component2;
                    model.GetMovableNode().SetCurrentNode(model.metaInfo.positonMapNode);
                }
                else
                {
                    File.WriteAllText(Harmony_Patch.path + "/CannotGetAnimation" + model.metaInfo.anim + ".txt", competents);

                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(Harmony_Patch.path + "/MonoStageSetAnimation.txt", string.Concat(new string[]
                {
                    ex.Message,
                    Environment.NewLine,
                    ex.StackTrace,
                    Environment.NewLine,
                    num.ToString()
                }));
            }
        }
        public void OnFixedUpdate()
        {
            try
            {
                foreach (MonoStageSetModel stageSetModel in this.stageSetList)
                {
                    try
                    {
                        stageSetModel.OnFixedUpdate();
                    }
                    catch (Exception message)
                    {
                        Debug.LogError(message);
                    }
                }
            }
            catch (InvalidOperationException arg)
            {
                Debug.LogError("list modified" + arg);
            }
        }

        private long nextInstId = 1L;
        private List<MonoStageSetModel> stageSetList = new List<MonoStageSetModel>();
        private static MonoStageSetManager _instance;
    }

    public class MonoStageSetBase
    {
        public virtual float GetRadius()
        {
            return 0f;
        }
        public virtual void OnClick()
        {

        }
        public virtual void OnStageStart()
        {

        }
        public virtual void OnStageRelese()
        {

        }
        public virtual void OnInit()
        {
        }
        public virtual void SetModel(MonoStageSetModel model)
        {
            this.model = model;
        }
        public virtual void OnViewInit(MonoStageSetUnit unit)
        {
        }
        public virtual void OnFixedUpdate()
        {

        }
        public virtual void OnAgentChecking(AgentModel agent)
        {

        }

        public virtual bool IsAttackTargetable()
        {
            return true;
        }
        public virtual bool CanTakeDamage(UnitModel attacker, DamageInfo dmg)
        {
            return true;
        }
        public virtual void OnTakeDamage(UnitModel actor, DamageInfo dmg, float value)
        {
        }
        public virtual float GetDamageFactor(UnitModel target, DamageInfo damage)
        {
            return 1f;
        }
        public virtual void OnBreak()
        {
        }
        public Vector3 GetPosition
        {
            get { return this.model.GetMovableNode().GetCurrentViewPosition(); }
        }
        public MonoStageSetModel model;
        public MonoStageSetUnit Unit
        {
            get
            {
                return model.Unit;
            }
        }
        public bool checkover =false;
    }
    public class MonoStageSetModel : UnitModel, IObserver, IMouseCommandTargetModel
    {
        public MonoStageSetModel(long instanceId)
        {
            //this.InstanceID = Guid.NewGuid();
            this.movableNode = new MovableObjectNode(this);
            this.movableNode.SetPassageChangedParam(this);
            //this.movableNode.AddUnpassableType(PassType.SHIELDBEARER);
            this.instanceId = instanceId;
        }
        public void OnNotice(string notice, params object[] param)
        {

        }
        public virtual void OnFixedUpdate()
        {
            if (GameManager.currentGameManager.ManageStarted)
            {
                this.script.OnFixedUpdate();
            }

        }
        public virtual MapEdge GetCurrentEdge()
        {
            return this.movableNode.GetCurrentEdge();
        }
        public void SetUnit(MonoStageSetUnit unit)
        {
            this._unit = unit;
        }
        public bool CheckRange(UnitModel target, float range)
        {
            if (target.GetMovableNode().currentPassage != this.movableNode.currentPassage)
            {
                return false;
            }
            float distanceDouble = target.GetMovableNode().GetDistanceDouble(this.movableNode);
            return distanceDouble <= range ;
        }
        public override void TakeDamage(UnitModel actor, DamageInfo dmg)
        {
            dmg = dmg.Copy();
            if (!this.script.CanTakeDamage(actor, dmg))
            {
                return;
            }
            base.TakeDamage(actor, dmg);
            if (base.Equipment.armor != null)
            {
                base.Equipment.armor.OnTakeDamage(actor, ref dmg);
            }
            if (base.Equipment.weapon != null)
            {
                base.Equipment.weapon.OnTakeDamage(actor, ref dmg);
            }
            base.Equipment.gifts.OnTakeDamage(actor, ref dmg);
            float num = 0f;
            float num2 = 1f;
            if (actor != null)
            {
                num2 = UnitModel.GetDmgMultiplierByEgoLevel(actor.GetAttackLevel(), this.GetDefenseLevel());
            }
            num2 *= this.GetBufDamageMultiplier(actor, dmg);
            num2 *= this.script.GetDamageFactor(actor, dmg);
            if (dmg.type == RwbpType.R || dmg.type == RwbpType.W)
            {
                num = dmg.GetDamageWithDefenseInfo(this.defense) * num2;
            }
            else if (dmg.type == RwbpType.B)
            {
                num = dmg.GetDamageWithDefenseInfo(this.defense) * num2;
            }
            else if (dmg.type == RwbpType.P)
            {
                num = dmg.GetDamageWithDefenseInfo(this.defense) * num2;
            }
            else if (dmg.type == RwbpType.N)
            {
                num = dmg.GetDamageWithDefenseInfo(this.defense) * num2;
            }
            if (this.hp > 0f)
            {
                if (num >= 0f)
                {
                    float num3 = (float)((int)this.hp);
                    this.hp -= num;
                    float num4 = num3 - (float)((int)this.hp);
                    this.MakeDamageEffect(dmg.type, num4, this.defense.GetDefenseType(dmg.type));
                    this.script.OnTakeDamage(actor, dmg, num);
                }
                else if (num < 0f)
                {
                    float num5 = -num;
                    if ((float)this.maxHp - this.hp >= num5)
                    {
                        this.hp += num5;
                    }
                    else
                    {
                        this.hp = (float)this.maxHp;
                    }
                }
            }
            this.hp = Mathf.Clamp(this.hp, 0f, (float)this.maxHp);
            if (this.hp <= 0f)
            {
                this.isbreak = true;
                this.Break();
            }
        }
        public virtual void Break()
        {
            this.script.OnBreak();
        }
        public bool isbreak;
        public long metadataId;
        public float range;
        public MonoStageSetTypeData metaInfo;
        public MonoStageSetBase script = new MonoStageSetBase();
        protected MonoStageSetUnit _unit;

        public Sefira CurrentSefira
        {
            get
            {
                if(this.movableNode.currentPassage.GetSefira() != null)
                {
                    return this.movableNode.currentPassage.GetSefira();
                }
                else
                {
                    return null;
                }
            }
        }
        public bool checkOver
        {
            get { return this.script.checkover; }
        }
        public MonoStageSetUnit Unit
        {
            get
            {
                return this._unit;
            }
        }

    }
    public class MonoStageSetUnit : MonoBehaviour, IMouseOnSelectListener, IMouseCommandTarget
    {
        public virtual void Start()
        {
            if (this.animTarget != null)
            {
                this.animTarget.gameObject.SetActive(true);
            }
            this.model.script.OnViewInit(this);
            if (this._unitMouseEventTarget != null)
            {
                //File.WriteAllText(Harmony_Patch.path + "/Errorrr.txt", "");

                BoxCollider2D component = this._unitMouseEventTarget.GetComponent<BoxCollider2D>();
                component.size = new Vector2(this.model.script.GetRadius() * 2f + 3f, component.size.y);
            }
           // this.currentStageSetCanvas.worldCamera = Camera.main;
        }
        public virtual void FixedUpdate()
        {
            this.UpdateViewPosition();
            //this.UpdateDirection();
        }
        protected virtual void UpdateViewPosition()
        {
            MapEdge currentEdge = this.model.GetCurrentEdge();
            base.transform.localScale = new Vector3(this.model.GetMovableNode().currentScale, this.model.GetMovableNode().currentScale, base.transform.localScale.z);
            if (currentEdge != null && currentEdge.type == "door")
            {
                if (this.visible)
                {
                    this.visible = false;
                    Vector3 currentViewPosition = this.model.GetCurrentViewPosition();
                    currentViewPosition.z = 100000f;
                    this.viewPosition = currentViewPosition;
                }
            }
            else
            {
                if (!this.visible)
                {
                    this.visible = true;
                }
                this.viewPosition = this.model.GetCurrentViewPosition();
            }
            base.transform.localPosition = this.viewPosition;
        }
        public void OnClicked()
        {
            this.model.script.OnClick();
            //File.WriteAllText(Harmony_Patch.path + "/Click.txt","");
            //CommandWindow.CommandWindow.CreateWindow((CommandType)3, this.model);
        }
        public void OnSelect()
        {
            this.OnClicked();
        }
        public void OnUnselect()
        {
        }
        public bool IsSelectable()
        {
            return this.model.hp > 0f;
        }
        public IMouseCommandTargetModel GetCommandTargetModel()
        {
            return this.model;
        }
        protected bool visible = true;

        public MonoStageSetModel model;

        public MonoStageSetAnimScript animTarget;

        public Canvas currentStageSetCanvas;

        public UnitMouseEventTarget defaultMouseTarget;

        public UnitMouseEventTarget _unitMouseEventTarget;

        protected Vector3 scaleFactor = new Vector3(1f, 1f, 1f);

        protected Vector3 viewPosition;
    }
    public class MonoStageSetAnimScript : AnimScript
    {
        public SkeletonAnimation skeletonAnimator;
        public Sprite StageSetSprite;
    }

    [Serializable]
    public class MonoStageSetTypeData
    {

        public long id;
        public int maxhp;
        public MapNode positonMapNode;
        public float positionfix;
        public string anim;
        public string script;
    }
    public class MonoStageSetTypeList
    {
        private MonoStageSetTypeList()
        {
        }

        public static MonoStageSetTypeList instance
        {
            get
            {
                if (MonoStageSetTypeList._instance == null)
                {
                    MonoStageSetTypeList._instance = new MonoStageSetTypeList();
                }
                return MonoStageSetTypeList._instance;
            }
        }

        public bool loaded
        {
            get
            {
                return this._loaded;
            }
        }

        public void Init(Dictionary<string, List<MonoStageSetTypeData>> list)
        {
            this._modlist = list;
            this._loaded = true;
        }
        public MonoStageSetTypeData GetDataTest()
        {
            return new MonoStageSetTypeData() 
            { 
                id =100000L,
                maxhp =50,
                anim = "MonoTestAnim",
                script = "MonoTest",
            };
        }
        public MonoStageSetTypeData GetData(LobotomyBaseMod.LcIdLong lcid)
        {
            bool flag = lcid.packageId == string.Empty;
            MonoStageSetTypeData result;
            if (flag)
            {
                return null;
            }
            else
            {
                if (this._modlist.ContainsKey(lcid.packageId))
                {
                    MonoStageSetTypeData info = this._modlist[lcid.packageId].Find((MonoStageSetTypeData x) => x.id == lcid.id);
                    result = info;
                }
                else
                {
                    result = null;
                }
            }
            return result;
        }

        private static MonoStageSetTypeList _instance;

        private bool _loaded;

        public Dictionary<string, List<MonoStageSetTypeData>> _modlist = new Dictionary<string, List<MonoStageSetTypeData>>();

    }

    public class CheckSetWorkerCommand : WorkerCommand
    {
        public CheckSetWorkerCommand(MonoStageSetModel target)
        {
            this.target = target;
        }

        public override void OnInit(WorkerModel agent)
        {
            base.OnInit(agent);

            Notice.instance.Send("AddSystemLog", new object[]
    {
            "init"
    });
            //AgentUnit agent2 = AgentLayer.currentLayer.GetAgent(agent.instanceId);
            // agent.PrepareWeapon();
        }

        public override void OnStart()
        {
            base.OnStart();
        }

        public override void Execute()
        {
            base.Execute();
            if (this.movingRemainingCoolTime > 0f)
            {
                this.movingRemainingCoolTime -= Time.deltaTime;
            }
            if (this.target.isbreak)
            {
                base.Finish();
                return;
            }
            if (this.target.checkOver)
            {
                base.Finish();
                return;
            }
            MovableObjectNode movableNode = this.actor.GetMovableNode();
            if (target == null || target.GetMovableNode() == null)
            {
                base.Finish();
                return;
            }
            if (!target.script.IsAttackTargetable())
            {
                movableNode.StopMoving();
                base.Finish();
                return;
            }
            if (target.GetMovableNode().GetPassage() == null)
            {
                movableNode.StopMoving();
                return;
            }
            this.Move_CheckOrAttack();
        }
        public override void OnStop()
        {
            base.OnStop();
        }
        public override void OnDestroy()
        {
            base.OnDestroy();
            this.actor.CancelWeapon();
            ((AgentModel)this.actor).FinishSuppress();
            ((AgentModel)this.actor).FinishCheck();
        }

        private void Move_CheckOrAttack()
        {
            if (this.actor.IsAttackState())
            {
                return;
            }
            MovableObjectNode movableNode = this.actor.GetMovableNode();
            /*
            if (this.actor.InWeaponRange(this.target))
            {
                movableNode.StopMoving();
                this.actor.Attack(this.target);
            }*/
            if (this.target.CheckRange(actor,this.target.range))
            {
                movableNode.StopMoving();
                target.script.OnAgentChecking((AgentModel)this.actor);
            }
            else if (!movableNode.IsMoving() || this.movingRemainingCoolTime <= 0f)
            {
                this.movingRemainingCoolTime = UnityEngine.Random.Range(2f, 4f);
                movableNode.MoveToMovableNode(this.target.GetMovableNode(), false);
            }
        }

        private float randomRange;

        private float movingRemainingCoolTime;

        private MonoStageSetModel target;
    }

    public class Actor_SuppressWorkerCommand : WorkerCommand
    {
        public Actor_SuppressWorkerCommand(UnitModel target)
        {
            this.target = target;
        }

        public override void OnInit(WorkerModel agent)
        {
            base.OnInit(agent);
            AgentUnit agent2 = AgentLayer.currentLayer.GetAgent(agent.instanceId);
            agent.PrepareWeapon();
        }

        public override void OnStart()
        {
            base.OnStart();
        }
        public override void Execute()
        {
            base.Execute();
            if (this.movingRemainingCoolTime > 0f)
            {
                this.movingRemainingCoolTime -= Time.deltaTime;
            }
            MovableObjectNode movableNode = this.actor.GetMovableNode();
            if (this.target is WorkerModel)
            {
                WorkerModel workerModel = (WorkerModel)this.target;
                if (workerModel.IsDead())
                {
                    this.SuccessSuppress();
                    base.Finish();
                    return;
                }
            }
            else if (this.target is CreatureModel)
            {
                CreatureModel creatureModel = (CreatureModel)this.target;
                if (creatureModel == null || creatureModel.GetMovableNode() == null)
                {
                    base.Finish();
                }
                if (!creatureModel.script.IsAttackTargetable())
                {
                    this.SuccessSuppress();
                    movableNode.StopMoving();
                    base.Finish();
                    return;
                }
                if (creatureModel.GetMovableNode().GetPassage() == null)
                {
                    movableNode.StopMoving();
                    return;
                }
            }
            this.MoveOrAttack();
        }

        public override void OnStop()
        {
            base.OnStop();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            this.actor.CancelWeapon();
            ((AgentModel)this.actor).FinishSuppress();
        }

        private void StartReload()
        {
        }
        public void GiveDamage()
        {
            GameObject gameObject = Prefab.LoadPrefab("Effect/HitEffectGun");
            gameObject.transform.localPosition = this.target.GetCurrentViewPosition();
        }

        private bool CanRetreat()
        {
            MovableObjectNode movableNode = this.actor.GetMovableNode();
            if (movableNode.GetCurrentViewPosition().x > this.target.GetMovableNode().GetCurrentViewPosition().x)
            {
                return movableNode.CanMoveBy(UnitDirection.RIGHT);
            }
            return movableNode.CanMoveBy(UnitDirection.LEFT);
        }

        private void Retreat()
        {
            MovableObjectNode movableNode = this.actor.GetMovableNode();
            if (movableNode.GetCurrentViewPosition().x > this.target.GetMovableNode().GetCurrentViewPosition().x)
            {
                movableNode.MoveBy(UnitDirection.RIGHT, 1f);
            }
            else
            {
                movableNode.MoveBy(UnitDirection.LEFT, 1f);
            }
        }

        private void SuccessSuppress()
        {
            if (this.actor is AgentModel)
            {
                (this.actor as AgentModel).history.SuccessCreatureSuppress();
            }
        }

        private void MoveOrAttack()
        {
            if (this.actor.IsAttackState())
            {
                return;
            }
            MovableObjectNode movableNode = this.actor.GetMovableNode();
            if (this.actor.InWeaponRange(this.target))
            {
                movableNode.StopMoving();
                this.actor.Attack(this.target);
            }
            else if (!movableNode.IsMoving() || this.movingRemainingCoolTime <= 0f)
            {
                this.movingRemainingCoolTime = UnityEngine.Random.Range(2f, 4f);
                movableNode.MoveToMovableNode(this.target.GetMovableNode(), false);
            }
        }

        private float randomRange;

        private float movingRemainingCoolTime;

        private UnitModel target;
    }

}
namespace Sections
{

    public class testsection : SectionBase
    {
        public override void OnStageStart()
        {

        }
        
    }
    public class SectionBase
    {
        public virtual void OnStageStart()
        {
            
        }
        public virtual void OnFixedUpdate()
        {

        }
        public List<UnitModel> actors =new List<UnitModel>();
        public PassageObjectModel passage;
        public SectionData sectioninfo;
        public long id;
    }
    public class SectionManager
    {
        public void ReadSectionData()
        {
            int i = 0;
            try
            {
                bool flag = File.Exists(Harmony_Patch.path + "/MapGraphBuild/BaseSections.txt");
                if (flag)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    string xml = File.ReadAllText(Harmony_Patch.path + "/MapGraphBuild/BaseSections.txt");
                    xmlDocument.LoadXml(xml);
                    IEnumerator enumerator = xmlDocument.SelectSingleNode("Section_list").SelectNodes("section").GetEnumerator();
                    i = 1;
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        SectionData section = new SectionData();
                        XmlAttributeCollection attributes = xmlNode.Attributes;

                        i = 2;
                        if (attributes.GetNamedItem("id") != null)
                        {
                            section.id = long.Parse(attributes.GetNamedItem("id").InnerText);
                        }
                        if (attributes.GetNamedItem("level") != null)
                        {
                            section.level = SectionManager.GetSectionLevel(xmlNode.Attributes.GetNamedItem("level").InnerText);
                        }

                        XmlNode xmlNode10 = xmlNode.SelectSingleNode("ApplicablePassageList");
                        i = 6;
                        if (xmlNode10 != null)
                        {
                            XmlNodeList xmlNodeList2 = xmlNode10.SelectNodes("passage");
                            if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
                            {
                                IEnumerator enumerator4 = xmlNodeList2.GetEnumerator();
                                try
                                {
                                    while (enumerator4.MoveNext())
                                    {
                                        object obj4 = enumerator4.Current;
                                        XmlNode xmlNode11 = (XmlNode)obj4;
                                        long id = long.Parse(xmlNode11.Attributes.GetNamedItem("id").InnerText);
                                        section.applicablePassages.Add(id);

                                    }

                                }
                                finally
                                {
                                    IDisposable disposable2;
                                    if ((disposable2 = (enumerator4 as IDisposable)) != null)
                                    {
                                        disposable2.Dispose();
                                    }
                                }
                            }
                        }
                        XmlNode xmlNode12 = xmlNode.SelectSingleNode("actorList");
                        i = 6;
                        if (xmlNode12 != null)
                        {
                            XmlNodeList xmlNodeList2 = xmlNode12.SelectNodes("actor");
                            if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
                            {
                                IEnumerator enumerator4 = xmlNodeList2.GetEnumerator();
                                try
                                {
                                    while (enumerator4.MoveNext())
                                    {
                                        object obj4 = enumerator4.Current;
                                        XmlNode xmlNode13 = (XmlNode)obj4;
                                        SectionData.ActorGroupData actorGroupData = new SectionData.ActorGroupData();
                                        long id = long.Parse(xmlNode13.Attributes.GetNamedItem("id").InnerText);                                        
                                        ActorData actorData =ActorManager.Instance.GetActorData(id);
                                        int num = int.Parse(xmlNode13.Attributes.GetNamedItem("num").InnerText);
                                        actorGroupData.actorData = actorData;
                                        actorGroupData.num = num;
                                       // actorData.num   = num;
                                        section.actors.Add(actorGroupData); 
                                        
                                    }

                                }
                                finally
                                {
                                    IDisposable disposable2;
                                    if ((disposable2 = (enumerator4 as IDisposable)) != null)
                                    {
                                        disposable2.Dispose();
                                    }
                                }
                            }
                        }
                        XmlNode xmlNode14 = xmlNode.SelectSingleNode("script");
                        if (xmlNode14 != null)
                        {
                            section.script_name = xmlNode14.InnerText;
                        }
                        this.sections.Add(section);
                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/ReadSectionError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
        }

        public static SectionLevel GetSectionLevel(string str)
        {
            string text =str.ToLower();
            switch (text)
            {
                case "relaxing": return SectionLevel.RELAXING;
                case "daily": return SectionLevel.DALIY;
                case "torture":return SectionLevel.TORTURE;
                case "despair":return SectionLevel.DESPAIR;
                case "shenanigan":return SectionLevel.SHENANIGAN;
                default: return SectionLevel.NONE;
            }
        }
        public void OnFixedUpdate()
        {
            foreach (var section in activeSections)
            {
                section.OnFixedUpdate();
            }
        }
        public void OnStageStart()
        {
            try
            {
                ActorManager.Instance.enemySefira.sefiraPassage = SefiraManager.instance.GetSefira(MapCreater.Instance.sefiraPackageDatas[0].sefiraEnum).sefiraPassage;
                foreach (SectionBase scetion in activeSections)
                {
                    scetion.OnStageStart();
                    foreach (SectionData.ActorGroupData actorData in scetion.sectioninfo.actors)
                    {
                        for (int i = 0; i < actorData.num; i++)
                        {
                            if (actorData.actorData.type == ActorType.ORDEAL)
                            {

                                //File.WriteAllText(Harmony_Patch.path + "/check.txt", "");
                                BugOrdeal bugOrdeal = new BugOrdeal();
                                MapNode node = scetion.passage.centerNode;
                                //this.fakeordealBases.Add(bugOrdeal);
                                bugOrdeal.isStarted = false;
                                OrdealCreatureModel ordealCreatureModel9 = OrdealManager.instance.AddCreature(actorData.actorData.id, node, bugOrdeal);
                                (ordealCreatureModel9.script as BugOrdealCreature).SetOrdeal(bugOrdeal, OrdealLevel.DAWN, RiskLevel.TETH, "bug_dawn");
                                bugOrdeal.GetPrivateField<List<OrdealCreatureModel>>("_curOrdealCreatureList").Add(ordealCreatureModel9);
                                scetion.actors.Add(ordealCreatureModel9);
                            }
                            else if( actorData.actorData.type == ActorType.AGENT)
                            {
                                while (AgentManager.instance.DeletedContain((long)(AgentManager.instance.GetPrivateField<int>("nextInstId"))))
                                {
                                    AgentManager.instance.SetPrivateField("nextInstId", (AgentManager.instance.GetPrivateField<int>("nextInstId") + 1));
                                }
                                AgentActorModel agentModel = new AgentActorModel(actorData.actorData.id);
                                agentModel._agentName = AgentNameList.instance.GetRandomNameByInfo();
                                agentModel.name = agentModel._agentName.GetName();
                                agentModel.hp = (float)agentModel.maxHp;
                                agentModel.mental = (float)agentModel.maxMental;
                                //this.agentListSpare.Add(agentModel);
                                WorkerSpriteManager.instance.GetRandomBasicData(agentModel.spriteData, true);
                                WorkerSpriteManager.instance.GetArmorData(0, ref agentModel.spriteData);
                                Notice.instance.Send(NoticeName.AddNewAgent, new object[]
                                {
                                       agentModel
                                });
                                agentModel.activated = true;
                                agentModel.GetMovableNode().SetActive(true);
                                agentModel.GetMovableNode().SetCurrentNode(scetion.passage.centerNode);
                                agentModel.currentSefira = ActorManager.Instance.enemySefira.indexString;
                                //AgentNameList.instance.agentList.Add(agentModel); 
                                if (actorData.actorData.agentData.weaponid != 0)
                                {
                                    agentModel.SetWeapon(WeaponModel.MakeWeapon(EquipmentTypeList.instance.GetData(actorData.actorData.agentData.weaponid)));
                                }
                                if (actorData.actorData.agentData.armorid != 0)
                                {
                                    agentModel.SetArmor(ArmorModel.MakeArmor(EquipmentTypeList.instance.GetData(actorData.actorData.agentData.armorid)));
                                }
                                Notice.instance.Send(NoticeName.DeployAgent, new object[]
                                {
                                    agentModel
                                });
                                agentModel.OnStageStart();
                                agentModel.SetWaitingPassage(scetion.passage);
                                ActorManager.Instance.agentActors.Add(agentModel);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/SectionManagerOnStageStartError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine
                }));
            }
        }
        public void EnableSections(CreatedSefiraPackage sefiraPackage)
        {
            foreach (CreatedSefiraFloor floor in sefiraPackage.floors)
            {
                foreach (PassageData passage in floor.passageDatas)
                {
                    List<SectionData> sections = new List<SectionData>();
                    foreach (SectionData section in this.sections)
                    {
                        if (section.applicablePassages.Contains(passage.id))
                        {
                            sections.Add(section);
                        }
                    }
                    if (sections.Count > 0)
                    {
                        SectionBase sectionBase = this.GetSectionBase(sections[UnityEngine.Random.Range(0, sections.Count - 1)], passage);
                        if (sectionBase != null)
                        {
                            this.activeSections.Add(sectionBase);

                        }
                    }
                }
            }
        }
        public SectionBase GetSectionBase(SectionData data,PassageData passage)
        {
            if (data.applicablePassages.Contains(passage.id))
            {
                if (data.script_name != null)
                {
                    foreach (Assembly assembly in Add_On.instance.AssemList)
                    {
                        foreach (Type type in assembly.GetTypes())
                        {
                            if (type.Name == data.script_name)
                            {
                                object obj = Activator.CreateInstance(type);
                                SectionBase section =  (SectionBase)obj;
                                section.sectioninfo = data;
                                section.passage = passage.targetpassage;
                                return (SectionBase)obj;
                            }
                        }
                    }
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            return null;
        }
        /*
        public SectionData GetSectionByRoomid(long id)
        {

        }*/
        public static SectionManager Instance
        {
            get
            {
                if (SectionManager._instance == null)
                {
                    SectionManager._instance = new SectionManager();
                }
                return SectionManager._instance;
            }
        }
        private static SectionManager _instance = new SectionManager();
        public List<SectionBase> activeSections = new List<SectionBase>();
        public List<SectionData> sections = new List<SectionData>();
    }
    public class SectionData
    {
        public long id;
        public SectionLevel level;
        public string script_name;
        public SectionBase script;
        public List<long> applicablePassages = new List<long>();
        public List<ActorGroupData> actors = new List<ActorGroupData>();
        public class ActorGroupData
        {
            public ActorData actorData;
            public int num;
        }


    }
    public enum SectionLevel
    {
        NONE,
        RELAXING,
        DALIY,
        TORTURE,
        DESPAIR,
        SHENANIGAN
    }
   
}
namespace Actor
{
    public class ActorManager
    {
        public void MakeEmemySefiraInfo()
        {
            if(this.enemySefira !=null)
            {
                return;
            }

            Sefira sefira = new Sefira("ENEMY", 14, "14", (SefiraEnum)13);
            SefiraUIColor sefiraUIColor = new SefiraUIColor();
            sefiraUIColor.sefira = (SefiraEnum)13;
            Color white = Color.white;
            if (ColorUtility.TryParseHtmlString("#FF2400", out white))
            {
                sefiraUIColor.imageColor = white;
            }
            if (ColorUtility.TryParseHtmlString("#FF2400", out white))
            {
                sefiraUIColor.textColor = white;
            }
            if (ColorUtility.TryParseHtmlString("#FF2400", out white))
            {
                sefiraUIColor.ui_1 = white;
            }
            if (ColorUtility.TryParseHtmlString("#FF2400", out white))
            {
                sefiraUIColor.ui_2 = white;
            }
            this.enemyUIColor = sefiraUIColor;
            //SefiraManager.instance.sefiraList.Add(sefira);
            this.enemySefira = sefira;
            //Dictionary<SefiraEnum, Sefira> sefiradic = SefiraManager.instance.GetPrivateField<Dictionary<SefiraEnum, Sefira>>("_sefiraDic");
            //sefiradic.Add(sefira.sefiraEnum, sefira);
        }
        public void OnFixedUpdate()
        {
            foreach (UnitModel agentModel in this.agentActors)
            {
                try
                {
                    if (agentModel is AgentActorModel)
                    {
                        (agentModel as AgentActorModel).OnFixedUpdate();
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }
        public static ActorType GetActorTypeByString(string str)
        {
            if (str != null)
            {
                if (str == "agent")
                {
                    return ActorType.AGENT;
                }
                if (str == "creature")
                {
                    return ActorType.CREATURE;
                }
                if (str == "ordeal")
                {
                    return ActorType.ORDEAL;
                }
                if (str == "corrosion")
                {
                    return ActorType.CORROSION;
                }
                if (str == "derivative")
                {
                    return ActorType.DERIVATIVE;
                }
            }
            return ActorType.NONE;
        }
        public static AgentActorType GetAgentActorTypeByString(string str)
        {
            if (str != null)
            {
                if (str == "agent")
                {
                    return AgentActorType.AGENT;
                }
                if (str == "fixer")
                {
                    return AgentActorType.FIXER;
                }
            }
            return AgentActorType.AGENT;
        }
        public void ReadActorData()
        {
            int i = 0;
            try
            {
                bool flag = File.Exists(Harmony_Patch.path + "/MapGraphBuild/BaseActorData.txt");
                if (flag)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    string xml = File.ReadAllText(Harmony_Patch.path + "/MapGraphBuild/BaseActorData.txt");
                    xmlDocument.LoadXml(xml);
                    IEnumerator enumerator = xmlDocument.SelectSingleNode("Actor_list").SelectNodes("actor").GetEnumerator();
                    i = 1;
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        ActorData actor = new ActorData();
                        XmlAttributeCollection attributes = xmlNode.Attributes;

                        i = 2;
                        if (attributes.GetNamedItem("id") != null)
                        {
                            actor.id = long.Parse(attributes.GetNamedItem("id").InnerText);
                        }
                        if (attributes.GetNamedItem("name") != null)
                        {
                            actor.name = attributes.GetNamedItem("name").InnerText;
                        }
                        if (xmlNode.SelectSingleNode("Type") != null)
                        {
                            actor.type = ActorManager.GetActorTypeByString(xmlNode.SelectSingleNode("Type").InnerText.ToLower());
                        }
                        if (actor.type == ActorType.AGENT)
                        {

                            XmlNode xmlNode10 = xmlNode.SelectSingleNode("AgentActorData");
                            actor.agentData = new ActorData.AgentActorData();
                            i = 6;
                            if (xmlNode10 != null)
                            {
                                if (xmlNode10.SelectSingleNode("AgentActorType") != null)
                                {
                                    actor.agentData.agentType = ActorManager.GetAgentActorTypeByString(xmlNode10.SelectSingleNode("AgentActorType").InnerText.ToLower());
                                }
                                if (xmlNode10.SelectSingleNode("StartActorAIState") != null)
                                {
                                    if(xmlNode10.SelectSingleNode("StartActorAIState").InnerText.ToLower() == "normal")
                                    {
                                        actor.agentData.StartActorAIState = AgentActorAIState.NORMAL;
                                    }
                                    else if(xmlNode10.SelectSingleNode("StartActorAIState").InnerText.ToLower() == "enemy")
                                    {
                                        actor.agentData.StartActorAIState = AgentActorAIState.ENEMY;
                                    }else if (xmlNode10.SelectSingleNode("StartActorAIState").InnerText.ToLower() == "support")
                                    {
                                        actor.agentData.StartActorAIState = AgentActorAIState.SUPPORT;
                                    }
                                }
                                if (xmlNode10.SelectSingleNode("weapon") != null)
                                {
                                    actor.agentData.weaponid = int.Parse(xmlNode10.SelectSingleNode("weapon").Attributes.GetNamedItem("id").InnerText);

                                }
                                if (xmlNode10.SelectSingleNode("armor") != null)
                                {
                                    actor.agentData.armorid = int.Parse(xmlNode10.SelectSingleNode("armor").Attributes.GetNamedItem("id").InnerText);
                                }
                            }
                        }
                        else
                        {

                            XmlNode xmlNode10 = xmlNode.SelectSingleNode("CreatureBasedActorData");
                            actor.creatureData = new ActorData.CreatureBaseData();
                            i = 6;
                            if (xmlNode10 != null)
                            {
                                if (xmlNode10.SelectSingleNode("id") != null)
                                {
                                    actor.creatureData.id = int.Parse(xmlNode10.SelectSingleNode("id").InnerText);
                                }
                            }
                        }
                        if (xmlNode.SelectSingleNode("UnHostileID") != null)
                        {
                            IEnumerator enumerator2 = xmlNode.SelectSingleNode("UnHostileID").SelectNodes("id").GetEnumerator(); 
                            while (enumerator2.MoveNext())
                            {
                                XmlNode xmlNode13 = (XmlNode)enumerator2.Current;
                                actor.unhostileIds.Add(long.Parse(xmlNode13.InnerText));
                            }
                        }
                        XmlNode xmlNode14 = xmlNode.SelectSingleNode("script");
                        if (xmlNode14 != null)
                        {
                            actor.script = xmlNode14.InnerText;
                        }
                        this.actorDatas.Add(actor);
                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/ReadactorError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
        }
        public ActorData GetActorData(long id)
        {
            ActorData __result = null;
            if(actorDatas.Find(x => x.id == id) != null)
            {
                __result = actorDatas.Find(x => x.id == id);
            }
            return __result;
        }
        public static ActorAgentActionScript GetAgentScript(string name)
        {
            ActorAgentActionScript __result;
            if (name != null)
            {
                object obj = null;
                foreach (Assembly assembly in Add_On.instance.AssemList)
                {
                    foreach (Type type in assembly.GetTypes())
                    {
                        bool flag = type.Name == name;
                        if (flag)
                        {
                            obj = Activator.CreateInstance(type);
                            return (ActorAgentActionScript)((object)obj);
                        }
                    }

                }
            }
            ActorAgentActionScript modOrdeal = new ActorAgentActionScript();
            __result = modOrdeal;
            return __result;
        }
        public static ActorManager Instance
        {
            get
            {
                if (ActorManager._instance == null)
                {
                    ActorManager._instance = new ActorManager();
                }
                return ActorManager._instance;
            }
        }
        private static ActorManager _instance = new ActorManager();
        public List<UnitModel> agentActors = new List<UnitModel>();
        public Sefira enemySefira;
        public SefiraUIColor enemyUIColor;
        public List<ActorData> actorDatas = new List<ActorData>();
    }
    public class TestAgentActor : ActorAgentActionScript
    {
        public override bool OnTakeDamage(DamageInfo damage, UnitModel actor)
        {
            this.model.ChangeActorAIState(AgentActorAIState.ENEMY);
            this.runningaway = false;
            return base.OnTakeDamage(damage, actor);
        }
        public override void EnemyAction()
        {
            base.EnemyAction();
            this.model.AutoSuppress();
            if (this.model.GetState() == AgentAIState.IDLE)
            {
                PassageObjectModel passage = this.model.GetMovableNode().GetPassage();
                if (passage != null && passage == this.model.GetCurWaitingPassage() && !this.model.counterAttackEnabled)
                {
                    this.model.counterAttackEnabled = true;
                }
                if (this.model.waitTimer <= 0f)
                {
                    if (this.model.GetCurWaitingPassage() != null)
                    {
                        this.model.MoveToMovable(this.model.GetCurWaitingPassage().GetRandomMovableNode());
                    }
                    this.model.waitTimer = 3.5f + UnityEngine.Random.value;
                }
            }
        }
        public override void NormalAction()
        {
            base.NormalAction();
            PassageObjectModel passage = this.model.GetMovableNode().GetPassage();
            if (!this.model.willDead && passage != null)
            {
                UnitModel unitModel = null;
                foreach (MovableObjectNode movableObjectNode in passage.GetEnteredTargets())
                {
                    UnitModel unit = movableObjectNode.GetUnit();
                    if (unit.IsAttackTargetable() && this.model.IsHostile(unit))
                    {
                        unitModel = unit;
                        break;
                    }
                }
                if (this.model.GetState() == AgentAIState.IDLE && unitModel != null&&!runningaway  && this.model.GetFaction().Check(unitModel) == FactionActionType.HOSTILE && (!(unitModel is CreatureModel) || (unitModel as CreatureModel).script.IsAutoSuppressable()))
                {
                    File.WriteAllText(Harmony_Patch.path + "/check.txt", this.model.GetMovableNode().GetPassage().GetSefira().indexString);
                    MapNode mapNode = MapGraph.instance.GetRoamingNodeByRandom(this.model.GetMovableNode().GetPassage().GetSefira().indexString);
                    //this.model.MoveToNode(mapNode);
                    this.model.SetWaitingPassage(mapNode.GetAttachedPassage());
                    this.runningaway = true;
                    
                }
            }
            if (this.model.GetState() == AgentAIState.IDLE)
            {
                //PassageObjectModel curpassage = this.model.GetMovableNode().GetPassage();
                PassageObjectModel curpassage = this.model.GetMovableNode().GetPassage();
                if (curpassage != null && curpassage == this.model.GetCurWaitingPassage() && this.runningaway)
                {
                    this.runningaway = false;
                }
                if (this.model.waitTimer <= 0f)
                {
                    if (this.model.GetCurWaitingPassage() != null)
                    {
                        this.model.MoveToMovable(this.model.GetCurWaitingPassage().GetRandomMovableNode());
                    }
                    this.model.waitTimer = 3.5f + UnityEngine.Random.value;
                }
            }
        }
        public bool runningaway;
    }
    public class AgentActorModel :AgentModel
    {
        public AgentActorModel(long id):base ((long)(AgentManager.instance.GetPrivateField<int>("nextInstId")+1)) 
        {
            AgentManager.instance.SetPrivateField("nextInstId", (AgentManager.instance.GetPrivateField<int>("nextInstId") + 1));
            this.agentActorData = ActorManager.Instance.GetActorData(id);
            this.ChangeActorAIState(this.agentActorData.agentData.StartActorAIState);
            this.name = this.agentActorData.name;
            this.script = ActorManager.GetAgentScript(this.agentActorData.script);  
            this.script.model = this;
        }
        public override void EncounterCreature(UnitModel encounteredCreature)
        {
            if (this.IsCrazy() || this.IsPanic() || this.IsDead())
            {
                return;
            }
            if (this.actorAIState == AgentActorAIState.SUPPORT) 
            {
                if (this.GetState() != AgentAIState.SUPPRESS_CREATURE && this.GetState() != AgentAIState.SUPPRESS_OBJECT && this.counterAttackEnabled && this.factionTypeInfo.Check(encounteredCreature) == FactionActionType.HOSTILE)
                {
                    this.Suppress(encounteredCreature, true);
                } 
            }
        }
        public void AutoSuppress()
        {
            PassageObjectModel passage = this.movableNode.GetPassage();
            if (!this.willDead && passage != null)
            {
                UnitModel unitModel = null;
                foreach (MovableObjectNode movableObjectNode in passage.GetEnteredTargets())
                {
                    UnitModel unit = movableObjectNode.GetUnit();
                    if (unit.IsAttackTargetable() && this.IsHostile(unit))
                    {
                        unitModel = unit;
                        break;
                    }
                }
                if (this.GetState() == AgentAIState.IDLE && unitModel != null && this.counterAttackEnabled && this.factionTypeInfo.Check(unitModel) == FactionActionType.HOSTILE && (!(unitModel is CreatureModel) || (unitModel as CreatureModel).script.IsAutoSuppressable()))
                {
                    this.Suppress(unitModel, true);
                }
            }
        }
        public override void TakeDamage(UnitModel actor, DamageInfo dmg)
        {
            if (this.script.OnTakeDamage(dmg, actor)) 
            { 
                base.TakeDamage(actor, dmg);
            }
        }
        public PassageObjectModel GetCurWaitingPassage()
        {
            return (PassageObjectModel)typeof(AgentModel).GetField("_currentWaitingPassage", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(this);
        }
        public static bool AgentActorControlableCheck(UnitModel unitModel)
        {
            if(unitModel is AgentActorModel)
            {
                if ((unitModel as AgentActorModel).actorAIState != AgentActorAIState.SUPPORT)
                    return true;

            }
            return false;
        }
        public void ChangeActorAIState(AgentActorAIState agentAIState)
        {
            switch(agentAIState)
            {
                case AgentActorAIState.NORMAL:
                    this.actorAIState = AgentActorAIState.NORMAL;
                    this.factionTypeInfo = FactionTypeList.instance.GetFaction(FactionTypeList.StandardFaction.Worker);
                    break;
                case AgentActorAIState.ENEMY:
                    this.actorAIState = AgentActorAIState.ENEMY;
                    this.factionTypeInfo = FactionTypeList.instance.GetFaction(FactionTypeList.StandardFaction.PanicWorker);
                    break;
                case AgentActorAIState.SUPPORT:
                    this.actorAIState = AgentActorAIState.SUPPORT;
                    this.factionTypeInfo = FactionTypeList.instance.GetFaction(FactionTypeList.StandardFaction.Worker);
                    break;
            }
        }
        public override void InitialEncounteredCreature(UnitModel encountered)
        {
            if (this.IsDead())
            {
                return;
            }
            if (this.invincible)
            {
                return;
            }
            base.InitialEncounteredCreature(encountered);
            //this.HorrorDamage(encountered);
        }
        public override void OnStageStart()
        {
            base.OnStageStart();
            this.script.OnStageStart();
        }
        public override bool IsHostile(UnitModel target)
        {
            if(target == this)
            {
                return false;
            }
            if (this.actorAIState == AgentActorAIState.SUPPORT)
            {
                return base.IsHostile(target);
            }
            else if (this.actorAIState == AgentActorAIState.NORMAL)
            {
                if (target is WorkerModel)
                {
                    if(target is AgentActorModel)
                    {
                        if(this.agentActorData.unhostileIds.Contains((target as AgentActorModel).agentActorData.id))
                        {
                            return false;
                        }
                    }
                    if (this.hostileUnitModels.Contains(target))
                    {
                        return this.script.IsHostle(target);
                    }
                    return false;
                }
                else
                {
                    if (target is CreatureModel)
                    {
                        if (this.agentActorData.unhostileIds.Contains(ActorManager.Instance.actorDatas.Find(x => x.creatureData != null && x.creatureData.id == (target as CreatureModel).metaInfo.id).id))
                        {
                            return false;
                        }
                        return (target as CreatureModel).script.IsAutoSuppressable() && this.script.IsHostle(target);
                    }
                    return base.IsHostile(target)&& this.script.IsHostle(target);
                }
            }
            else
            {
                if (this.CannotControll() && this.unconAction != null && this.unconAction.HasUniqueHostility())
                {
                    return this.unconAction.IsHostile();
                }
                if (target is WorkerModel)
                {
                    if (target is AgentActorModel)
                    {
                        if (this.agentActorData.unhostileIds.Contains((target as AgentActorModel).agentActorData.id))
                        {
                            return false;
                        }
                    }
                    return this.script.IsHostle(target);
                }
                else
                {
                    if (target is CreatureModel)
                    {
                        if(this.agentActorData.unhostileIds.Contains(ActorManager.Instance.actorDatas.Find(x => x.creatureData!=null&& x.creatureData.id ==(target as CreatureModel).metaInfo.id).id ))//我不知道为什么要这么写
                        {
                            return false;
                        }
                        return (target as CreatureModel).script.IsAutoSuppressable() &&this.script.IsHostle(target);
                    }
                    if (target is RabbitModel)
                    {
                        return this.script.IsHostle(target);
                    }
                }
            }
            return false;
        }
        public void Run()//?
        {

        }
        public override void OnFixedUpdate()
        {
            if (this.actorAIState == AgentActorAIState.SUPPORT)
            {
                base.OnFixedUpdate();
                return;
            }
            if (this.IsDead())
            {
                return;
            }
            this.UpdateBufState();
            if (this.remainAttackDelay > 0f)
            {
                this.remainAttackDelay -= Time.deltaTime;
            }
            if (this.remainMoveDelay > 0f)
            {
                this.remainMoveDelay -= Time.deltaTime;
            }
            if (this._equipment.weapon != null)
            {
                this._equipment.weapon.OnFixedUpdate();
            }
            if (this._equipment.armor != null)
            {
                this._equipment.armor.OnFixedUpdate();
            }
            this._equipment.gifts.OnFixedUpdate();
            if (this._equipment.kitCreature != null)
            {
                this._equipment.kitCreature.OnFixedUpdateInKitEquip(this);
            }
            this.tempAnim.OnFixedUpdate();
            if (this.stunTime > 0f)
            {
                this.stunTime -= Time.deltaTime;
                return;
            }
            if (this.haltUpdate)
            {
                return;
            }
            this.ProcessAction();
            this.waitTimer -= Time.deltaTime;
            if (this.IsDead())
            {
                return;
            }
            if (this._equipment.weapon != null && this._equipment.weapon.remainDelay > 0f)
            {
                this.movableNode.StopMoving();
            }
            if (this.remainMoveDelay > 0f)
            {
                this.movableNode.ProcessMoveNode(0f);
            }
            else
            {
                this.movableNode.ProcessMoveNode(this.GetMovementValue() * this.movementMul * base.GetMovementScaleByBuf());
            }
        }
        public override void ProcessAction()
        {
            if (this.IsPanic())
            {
                base.ProcessAction();
                return;
            }
            if (this.actorAIState == AgentActorAIState.SUPPORT)
            {
                base.ProcessAction();
                return;
            }
            else if (this.actorAIState == AgentActorAIState.ENEMY)
            {
                this.commandQueue.Execute(this);
                this.script.EnemyAction();
            }
            else if (this.actorAIState == AgentActorAIState.NORMAL)
            {
                this.commandQueue.Execute(this);
                this.script.NormalAction();
            }
        }
        public List<UnitModel> hostileUnitModels = new List<UnitModel>();

        public AgentActorAIState actorAIState;
        public ActorData agentActorData;
        public ActorAgentActionScript script;
    }
    public enum AgentActorAIState
    {
        NORMAL,
        SUPPORT,
        ENEMY
    }
    public class ActorAgentActionScript
    {
        public virtual bool IsHostle(UnitModel target)
        {
            return true;
        }
        public WorkerCommand GetSuppressCommand(UnitModel target)
        {
            return new Actor_SuppressWorkerCommand(target);
        }
        public virtual void NormalAction()
        {

        }
        public virtual void EnemyAction()
        {

        }
        public virtual void OnStageStart()
        {

        }

        public virtual void OnGiveDamage(DamageInfo damage, UnitModel target)
        {

        }
        public virtual bool OnTakeDamage(DamageInfo damage,UnitModel actor)
        {
            return true;
        }
        public AgentActorModel model;
    }
    public class ActorData
    {
        public long id;

        public string name;//后。修。

        public ActorType type;
        public string script;
        public AgentActorData agentData;
        public CreatureBaseData creatureData;
        public List<long> unhostileIds = new List<long>();
        public class AgentActorData
        {
            public AgentActorAIState StartActorAIState;
            public AgentActorType agentType;
            public int weaponid;
            public int armorid;
        }
        public class CreatureBaseData
        {
            public int id;
        }
    }
    public enum AgentActorType
    {
        NONE,
        AGENT,
        FIXER

    }
    public enum ActorType
    {
        NONE,
        CREATURE,
        ORDEAL,
        AGENT,
        CORROSION,
        DERIVATIVE
    }
}
namespace TechnoTree
{
    public class TechnoUI: MonoBehaviour
    {
        public void Open()
        {

        }
        public void Init()
        {
            this.drag = false;
            this.dragPanel = base.gameObject.transform.Find("ButtonPanel").Find("dragPanel").gameObject;
            this.isBase = false;
        }
        public void Update()
        {
            if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
            {
                this.Diference = Input.mousePosition - this.Origin;
                if (!this.drag)
                {
                    this.drag = true;
                    CursorManager.instance.CursorSet(MouseCursorType.CLICK);
                    this.Origin = Input.mousePosition;
                    this.Origin_ = this.dragPanel.transform.position;
                }
                else
                {
                    this.dragPanel.transform.position =this.Origin_+ this.Diference;
                }
            }
            else
            {
                if (this.drag)
                {
                    if (UnitMouseEventManager.instance.suppressCursor)
                    {
                        CursorManager.instance.CursorSet(MouseCursorType.SUPPRESS);
                    }
                    else
                    {
                        CursorManager.instance.CursorSet(MouseCursorType.NORMAL);
                    }
                }
                this.drag = false;
            }
        }
        public static TechnoUI Instance
        {
            get
            {
                if (TechnoUI._instance == null)
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(BlackPassage.AssetLoader.TechnoUI.LoadAsset<GameObject>("TechnoUI"));
                    if (gameObject != null)
                    {
                        gameObject.transform.SetParent(DeployUI.instance.sefiraList.sefiraPanels[0].script.transform.parent);
                        gameObject.transform.localPosition = new Vector3(0, 0, 0);
                        TechnoUI._instance = gameObject.AddComponent<TechnoUI>();
                        TechnoUI._instance.Init();
                    }else
                    {
                        _instance = new TechnoUI();
                    }
                }
                return TechnoUI._instance;
            }
        }
        private static TechnoUI _instance;
        public bool drag;
        private Vector3 Origin;
        private Vector3 Origin_;
        public bool isBase;
        private Vector3 Diference;
        public GameObject dragPanel;
        public TechnoUISefiraButton kether;
        public TechnoUISefiraButton chokmah;
        public TechnoUISefiraButton Binah;
        public TechnoUISefiraButton Chesed;
        public TechnoUISefiraButton Geburah;
        public TechnoUISefiraButton Tiphereth;
        public TechnoUISefiraButton Netszach;
        public TechnoUISefiraButton Hod;
        public TechnoUISefiraButton Yesod;
        public TechnoUISefiraButton Malchut;
    }
    public class TechnoUISefiraButton
    {
        public void Init(Button button,Image image)
        {
            this.button = button;
            this.Image = image;
        }
        public Button button;
        public Image Image;
        public Animator animator;
    }
    public class TechnoUnitButton
    {
        public TechnoInfo metaInfo;
        public Button button;
        public Image image;
        public void OnClick()
        {
            this.metaInfo.isActivated = this.metaInfo.isActivated? false: true;
        }

    }
    public class TechnoInfo
    {
        public int id;
        public string name;
        public string baseTechno;
        public bool isActivated;
        public List<int> depends = new List<int>();
    }
}
namespace AnnouncerArea
{
    public class AnnouncerManager
    {
        public void Init()
        {
            this.GetAnnoucerData();
            this.Enabled((SefiraEnum)14, "O-09-05");
        }
        public void GetAnnoucerData()
        {            
            bool flag = File.Exists(Harmony_Patch.path + "/xmlsData/" + GlobalGameManager.instance.GetCurrentLanguage() + "/AnnouncerDesc_cn.xml");
            if (flag)
            {
                XmlDocument xmlDocument = new XmlDocument();
                string xml = File.ReadAllText(Harmony_Patch.path + "/xmlsData/" + GlobalGameManager.instance.GetCurrentLanguage() + "/AnnouncerDesc_cn.xml");
                xmlDocument.LoadXml(xml);
                XmlNodeList xmlNodeList = xmlDocument.SelectNodes("root/Annoucer");
                Dictionary<string, Announcer> announcerdata = new Dictionary<string, Announcer>();
                //Dictionary<int, List<SefiraMessage>> dictionary = new Dictionary<int, List<SefiraMessage>>();
                IEnumerator enumerator = xmlNodeList.GetEnumerator();
                try
                {
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        Announcer announcer = new Announcer();
                        string key = xmlNode.Attributes.GetNamedItem("Name").InnerText;
                        if (Harmony_Patch.textures.TryGetValue(xmlNode.Attributes.GetNamedItem("Portrait").InnerText, out Texture2D texture))
                        {
                            announcer.Portrait = Sprite.Create(texture, new Rect(0f, 0f, (float)texture.width, (float)texture.height), new Vector2(0.5f, 0.5f));
                        }
                        if (Harmony_Patch.textures.TryGetValue(xmlNode.Attributes.GetNamedItem("Illustrayion").InnerText, out Texture2D texture2))
                        {
                            announcer.Illustrayion = Sprite.Create(texture2, new Rect(0f, 0f, (float)texture2.width, (float)texture2.height), new Vector2(0.5f, 0.5f));
                        }
                        XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("Type");
                        IEnumerator enumerator2 = xmlNodeList2.GetEnumerator();
                        try
                        {
                            while (enumerator2.MoveNext())
                            {
                                object obj2 = enumerator2.Current;
                                XmlNode xmlNode2 = (XmlNode)obj2;
                                List<SefiraMessage> list = new List<SefiraMessage>();
                                int t = int.Parse(xmlNode2.Attributes.GetNamedItem("Num").InnerText);
                                IEnumerator enumerator3 = xmlNode2.SelectNodes("Item").GetEnumerator();
                                try
                                {
                                    while (enumerator3.MoveNext())
                                    {
                                        object obj3 = enumerator3.Current;
                                        XmlNode xmlNode3 = (XmlNode)obj3;
                                        int d = int.Parse(xmlNode3.Attributes.GetNamedItem("ID").InnerText);
                                        string innerText = xmlNode3.Attributes.GetNamedItem("Desc").InnerText;
                                        SefiraMessage item = new SefiraMessage(t, d, innerText);
                                        list.Add(item);
                                    }
                                }
                                finally
                                {
                                    IDisposable disposable;
                                    if ((disposable = (enumerator3 as IDisposable)) != null)
                                    {
                                        disposable.Dispose();
                                    }
                                }
                                announcer.dictionary.Add(t, list);
                            }
                        }
                        finally
                        {
                            IDisposable disposable2;
                            if ((disposable2 = (enumerator2 as IDisposable)) != null)
                            {
                                disposable2.Dispose();
                            }
                        }
                        announcerdata.Add(key, announcer);
                    }
                }
                finally
                {
                    IDisposable disposable3;
                    if ((disposable3 = (enumerator as IDisposable)) != null)
                    {
                        disposable3.Dispose();
                    }
                }
                this.announcers = announcerdata;
            }
        }
        public void Enabled(SefiraEnum sefira ,string Announcer)
        {
            announcers.TryGetValue(Announcer, out Announcer announcer);
            if (abledAnnouncer.TryGetValue(sefira, out Announcer OrigAnnouncer))
            {
                abledAnnouncer[sefira] = announcer;
            }
            else
            {
                abledAnnouncer.Add(sefira, announcer);

            }
        }
        public Dictionary<SefiraEnum, Announcer> abledAnnouncer = new Dictionary<SefiraEnum, Announcer>();
        public Dictionary<string,Announcer> announcers = new Dictionary<string, Announcer>();
        public static AnnouncerManager Instance
        {
            get
            {
                if (AnnouncerManager._instance == null)
                {
                    AnnouncerManager._instance = new AnnouncerManager();
                }
                return AnnouncerManager._instance;
            }
        }
        private static AnnouncerManager _instance = new AnnouncerManager();
    }
    public class Announcer
    {
        public SefiraMessage GetSefiraMessage(int num,int situation,bool special)
        {
            SefiraMessage result = new SefiraMessage();
            if(this.dictionary.TryGetValue(situation, out List<SefiraMessage> list))
            {
                result = list[UnityEngine.Random.Range(0, list.Count)];
                /*
                SefiraMessage temp = list[UnityEngine.Random.Range(0, list.Count)];
                
                string text = temp.desc;
                text = text.Replace("{Sefira}", "<color=#66bfcd>" + LocalizeTextDataModel.instance.GetTextAppend(new string[]
                    {
                        SefiraName.GetSefiraByEnum(SefiraName.GetSefiraEnum(num.ToString())),
                        "Name"
                    }) + "</color>");
                result.SetPrivateField("_type",temp.type);
                result.SetPrivateField("_desc",text);
                result.SetPrivateField("_descId", temp.GetPrivateField<int>("_descId"));*/
            }
            return result;
        }
        public List<Sefira> enabledsefira = new List<Sefira>();
        public Sprite Portrait;
        public Sprite Illustrayion;
        public string announcerName ="Malkut";
        public Dictionary<int, List<SefiraMessage>> dictionary = new Dictionary<int, List<SefiraMessage>>();
    }
}
namespace SupportArea 
{
    public class SupportUI:MonoBehaviour
    {
        public SupportUI()
        {
            int i = 0;
            try
            {
                GameObject gameObject = base.gameObject;
                this.SupportSelection = gameObject.transform.Find("Text").GetComponent<Text>();
                this.SupportEnergy = gameObject.transform.Find("EnergyText").GetComponent<Text>();
                this.SupportEnergyNum = this.SupportEnergy.transform.Find("Money").GetComponent<Text>();
                this.SupportMoney = gameObject.transform.Find("MoneyText").GetComponent<Text>();
                this.SupportMoneyNum = this.SupportMoney.transform.Find("Money").GetComponent<Text>();
                this.SefiraSupport = gameObject.transform.Find("SefiraSupportPanel").Find("Text").GetComponent<Text>();
                this.lastpage = gameObject.transform.Find("ChosePanel").Find("Button").GetComponent<Button>();
                this.LastPage = this.lastpage.transform.Find("Text").GetComponent<Text>();
                this.nextpage = gameObject.transform.Find("ChosePanel").Find("Button (1)").GetComponent<Button>();
                this.NextPage = this.nextpage.transform.Find("Text").GetComponent<Text>();
                this.pageSet = gameObject.transform.Find("ChosePanel").Find("Text").GetComponent<Text>();
                this.graphic.Add(this.SupportSelection);
                this.graphic.Add(this.SupportEnergy);
                this.graphic.Add(this.SupportEnergyNum); 
                this.graphic.Add(this.SupportMoney); 
                this.graphic.Add(this.SupportMoneyNum);
                this.graphic.Add(this.SefiraSupport);
                this.graphic.Add(this.LastPage);
                //this.graphic.Add(this.lastpage.image);
                this.graphic.Add(this.NextPage);
                //this.graphic.Add(this.nextpage.image);
                this.graphic.Add(this.pageSet); 
                this.graphic.Add(gameObject.transform.Find("Frame").GetComponent<Image>());
                i = 1;
                Transform detailPanel = gameObject.transform.Find("DetailPanel");
                this.SupporterImage = detailPanel.Find("Icon").GetComponent<Image>();
                this.supporterName = detailPanel.Find("SupporterName").GetComponent<Text>();
                this.supporterDesc = detailPanel.Find("SupporterDesc").GetComponent<Text>();
                this.SupportCost = detailPanel.Find("CostPanel").Find("Text").GetComponent<Text>();
                this.costRight = detailPanel.Find("CostPanel").Find("Right").GetComponent<Image>();
                this.costLeft = detailPanel.Find("CostPanel").Find("Left").GetComponent<Image>();
                this.costLeft.gameObject.AddComponent<MoverButton>().direction = -1;
                this.costRight.gameObject.AddComponent<MoverButton>().direction = 1;
                this.supportItemSelect = detailPanel.Find("CostPanel").Find("Button").GetComponent<Button>();
                this.itemPanel = new ItemPanel(gameObject.transform.Find("ItemPanel"));
                this.cost = detailPanel.Find("CostPanel").Find("cost").Find("CostMover").GetComponent<RectTransform>();
                this.costLeft.gameObject.GetComponent<MoverButton>().mover = this.cost.gameObject;
                this.costRight.gameObject.GetComponent<MoverButton>().mover = this.cost.gameObject;
                //this.graphic.Add(this.SupporterImage);
                this.graphic.Add(this.supporterName);
                this.graphic.Add(this.supporterDesc);
                this.graphic.Add(this.SupportCost);
                this.graphic.Add(this.costRight);
                this.graphic.Add(this.costLeft);
                this.graphic.Add(this.supportItemSelect.image);
                i = 2;
                this.SupportReward = detailPanel.Find("SupportPanel").Find("Text").GetComponent<Text>();
                this.rewardRight = detailPanel.Find("SupportPanel").Find("Right").GetComponent<Image>();
                this.rewardLeft = detailPanel.Find("SupportPanel").Find("Left").GetComponent<Image>();
                this.rewardRight.gameObject.AddComponent<MoverButton>().direction = 1;
                this.rewardLeft.gameObject.AddComponent<MoverButton>().direction = -1;
                //this.supportItemSelect = detailPanel.Find("SupportPanel").Find("Button").GetComponent<Button>();
                this.graphic.Add(this.SupportReward);
                this.graphic.Add(this.rewardRight);
                this.graphic.Add(this.rewardLeft);

                this.reward = detailPanel.Find("SupportPanel").Find("support").Find("SupportMover").GetComponent<RectTransform>();
                this.rewardRight.gameObject.GetComponent<MoverButton>().mover = this.reward.gameObject;
                this.rewardLeft.gameObject.GetComponent<MoverButton>().mover = this.reward.gameObject;
                this.SupportAgent = detailPanel.Find("AgentPanel").Find("Image").Find("Text").GetComponent<Text>();
                this.SupportAgentNum = detailPanel.Find("AgentPanel").Find("Image").Find("Number").GetComponent<Text>();
                this.graphic.Add(this.SupportAgent);
                this.graphic.Add(this.SupportAgentNum);
                i = 3;
                Transform dealpanel = detailPanel.Find("DealPanel");
                this.confirmButton = dealpanel.Find("Confirm").GetComponent<Button>();
                this.confirm = this.confirmButton.transform.Find("Text").GetComponent<Text>();
                this.SupportLast = dealpanel.Find("Text").GetComponent<Text>();
                this.Sub = dealpanel.Find("Sub").GetComponent<Button>();
                this.Add = dealpanel.Find("Plus").GetComponent<Button>();
                this.Day = dealpanel.Find("Day").GetComponent<Text>();
                this.DayNum = dealpanel.Find("Number").GetComponent<Text>();
                i = 4;
                this.switchSelect = gameObject.transform.Find("SwitchPanel").Find("Image").GetComponent<Image>();
                this.SwitchButton1 = gameObject.transform.Find("SwitchPanel").Find("Button").GetComponent<Button>();
                this.Switch1 = this.SwitchButton1.transform.GetComponent<Text>();
                this.SwitchButton2 = gameObject.transform.Find("SwitchPanel").Find("Button (1)").GetComponent<Button>();
                this.Switch2 = this.SwitchButton2.transform.GetComponent<Text>();
                this.SwitchButton3 = gameObject.transform.Find("SwitchPanel").Find("Button (2)").GetComponent<Button>();
                this.Switch3 = this.SwitchButton3.transform.GetComponent<Text>();
                this.SwitchButton4 = gameObject.transform.Find("SwitchPanel").Find("Button (3)").GetComponent<Button>();
                this.Switch4 = this.SwitchButton4.transform.GetComponent<Text>();
                this.SwitchButton5 = gameObject.transform.Find("SwitchPanel").Find("Button (4)").GetComponent<Button>();
                this.Switch5 = this.SwitchButton5.transform.GetComponent<Text>();
                i = 5;
                List<Transform> list1 = new List<Transform>()
            {
                 gameObject.transform.Find("ChosePanel").Find("SupportButton"),
                 gameObject.transform.Find("ChosePanel").Find("SupportButton (1)"),
                 gameObject.transform.Find("ChosePanel").Find("SupportButton (2)"),
                 gameObject.transform.Find("ChosePanel").Find("SupportButton (3)"),
                 gameObject.transform.Find("ChosePanel").Find("SupportButton (4)"),
                 gameObject.transform.Find("ChosePanel").Find("SupportButton (5)")
            };

                List<SupporterSlot> slots = new List<SupporterSlot>();
                foreach (var item in list1)
                {
                    SupporterSlot supporterSlot = new SupporterSlot(item);
                    slots.Add(supporterSlot);
                }
                this.supporterSlots = slots.ToArray();

                List<SefiraSupportUnit> units = new List<SefiraSupportUnit>();
                i = 6;
                List<Transform> list2 = new List<Transform>()
            {
                 gameObject.transform.Find("SefiraSupportPanel").Find("SefiraSupport1"),
                 gameObject.transform.Find("SefiraSupportPanel").Find("SefiraSupport2"),
                 gameObject.transform.Find("SefiraSupportPanel").Find("SefiraSupport3")
            };
                foreach (var item in list2)
                {
                    SefiraSupportUnit sefiraSupportUnit = new SefiraSupportUnit(item);
                    units.Add(sefiraSupportUnit);
                }
                this.sefiraSupportUnits = units.ToArray();
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/NewUIError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
        }
        public void EnableButtons()
        {
            this.confirmButton.onClick.AddListener(delegate ()
            {
                this.OnClickConfirm();
            });
            this.Add.onClick.AddListener(delegate ()
            {
                this.OnClickAdd();
            });
            this.Sub.onClick.AddListener(delegate ()
            {
                this.OnClickSub();
            });
            this.SwitchButton1.onClick.AddListener(delegate ()
            {
                this.OnClickSwichButton(0, this.SwitchButton1.gameObject);
            });
            this.SwitchButton2.onClick.AddListener(delegate ()
            {
                this.OnClickSwichButton(1, this.SwitchButton2.gameObject);
            });
            this.SwitchButton3.onClick.AddListener(delegate ()
            {
                this.OnClickSwichButton(2, this.SwitchButton3.gameObject);
            });
            this.SwitchButton4.onClick.AddListener(delegate ()
            {
                this.OnClickSwichButton(3, this.SwitchButton4.gameObject);
            });
            this.SwitchButton5.onClick.AddListener(delegate ()
            {
                this.OnClickSwichButton(4, this.SwitchButton5.gameObject);
            });
            this.nextpage.onClick.AddListener(delegate ()
            {
                this.OnNextPageClick();
            });
            this.lastpage.onClick.AddListener(delegate ()
            {
                this.OnLastPageClick();
            });
            //sefira的还没加上去
            //item
            //update
            this.costLeft.AddListener(EventTriggerType.PointerDown, this.costLeft.gameObject.GetComponent<MoverButton>().OnPress);
            this.costRight.AddListener(EventTriggerType.PointerDown, this.costRight.gameObject.GetComponent<MoverButton>().OnPress);
            this.rewardLeft.AddListener(EventTriggerType.PointerDown, this.rewardLeft.gameObject.GetComponent<MoverButton>().OnPress);
            this.rewardRight.AddListener(EventTriggerType.PointerDown, this.rewardRight.gameObject.GetComponent<MoverButton>().OnPress);
            this.costLeft.AddListener(EventTriggerType.PointerUp, this.costLeft.gameObject.GetComponent<MoverButton>().OnPointerUp);
            this.costRight.AddListener(EventTriggerType.PointerUp, this.costRight.gameObject.GetComponent<MoverButton>().OnPointerUp);
            this.rewardLeft.AddListener(EventTriggerType.PointerUp, this.rewardLeft.gameObject.GetComponent<MoverButton>().OnPointerUp);
            this.rewardRight.AddListener(EventTriggerType.PointerUp, this.rewardRight.gameObject.GetComponent<MoverButton>().OnPointerUp);
            this.supportItemSelect.onClick.AddListener(delegate ()
            {
                this.itemPanel.OnOpenPanel();
            });
            foreach (var supporter in this.supporterSlots)
            {
                supporter.button.onClick.AddListener(delegate ()
                {
                    this.OnSupporterClick(supporter.curtSupporter);
                });
            }

        }
        public void InitStaticText()
        {
            this.Switch1.text = LocalizeTextDataModel.instance.GetText("Support_choseAll");
            this.Switch2.text = LocalizeTextDataModel.instance.GetText("Support_company");
            this.Switch3.text = LocalizeTextDataModel.instance.GetText("Support_association");
            this.Switch4.text = LocalizeTextDataModel.instance.GetText("Support_gang");
            this.Switch5.text = LocalizeTextDataModel.instance.GetText("Support_firm");
            this.SupportSelection.text = LocalizeTextDataModel.instance.GetText("SupportSelection");
            this.SupportEnergy.text = LocalizeTextDataModel.instance.GetText("SupportEnergy");
            this.SupportMoney.text = LocalizeTextDataModel.instance.GetText("SupportMoney");
            this.SefiraSupport.text = LocalizeTextDataModel.instance.GetText("SefiraSupport");
            this.LastPage.text = LocalizeTextDataModel.instance.GetText("SupportChoseLastPage");
            this.NextPage.text = LocalizeTextDataModel.instance.GetText("SupportChoseNextPage");
            this.confirm.text = LocalizeTextDataModel.instance.GetText("SupportDealConfirm");
            this.Day.text = LocalizeTextDataModel.instance.GetText("SupportLastDay");
            this.SupportLast.text = LocalizeTextDataModel.instance.GetText("SupportLast");
            this.SupportAgent.text = LocalizeTextDataModel.instance.GetText("SupportAgent");
            this.SupportCost.text = LocalizeTextDataModel.instance.GetText("SupportCost");
            this.SupportReward.text = LocalizeTextDataModel.instance.GetText("SupportReward");
            for (int i = 0; i < this.sefiraSupportUnits.Length; i++)
            {
                this.sefiraSupportUnits[i].InitStaicText();
            }
        }
        public void OnSupporterClick(SupporterData supporter)
        {
            if(supporter == null)
            {
                return;
            }
            if (supporter.icon.bounds.size.x> supporter.icon.bounds.size.y)
            {
                this.SupporterImage.rectTransform.sizeDelta = new Vector2(50f, 50f * supporter.icon.bounds.size.y/ supporter.icon.bounds.size.x);
            }
            else
            {
                this.SupporterImage.rectTransform.sizeDelta = new Vector2(50f * supporter.icon.bounds.size.x/ supporter.icon.bounds.size.y, 50f);
            }
                //this.SupporterImage.rectTransform.sizeDelta = new Vector2(supporter.icon.textureRect.width, supporter.icon.textureRect.height);
            this.SupporterImage.sprite = supporter.icon;
            this.supporterName.text = LocalizeTextDataModel.instance.GetText("Supporter_" + supporter.id.ToString()+"_Name");
            this.supporterDesc.text = LocalizeTextDataModel.instance.GetText("Supporter_" + supporter.id.ToString() + "_Desc");
            this.cost.anchoredPosition = Vector3.zero;
            this.reward.anchoredPosition = Vector3.zero;
            this.ClearcostItem();
            this.ClearewardItem();
            foreach (var level in supporter.levels)
            {
                foreach(SupportData support in level.list)
                {
                    GameObject gameObject = GameObject.Instantiate(this.supportPrefab);
                    gameObject.GetComponent<Text>().text =LocalizeTextDataModel.instance.GetText(support.desc);
                    gameObject.GetComponent<ContentSizeFitter>().SetLayoutHorizontal();
                    this.AddrewardItem(gameObject);
                }
                this.AddCost(level.dailycost);
            }
            this.curPinnedSupporter = supporter;
            this.dealingDay = 0;
            this.DayNum.text = this.dealingDay.ToString();
        }
        public void OnClickSub()
        {
            if (this.dealingDay > 0)
            {
                this.dealingDay--;
                this.DayNum.text = this.dealingDay.ToString();
            }
        }
        public void OnClickAdd()
        {
                this.dealingDay++;
                this.DayNum.text = this.dealingDay.ToString();
            
        }
        public void OnClickConfirm()
        {
            if(this.dealingDay > 0)
            {
                SupportManager.Instance.MakeDeail(curSefira, curPinnedSupporter, dealingDay);
                this.dealingDay = 0;
                this.DayNum.text = this.dealingDay.ToString();
            }
        }
        public void AddCost(CostData cost)
        {

            GameObject gameObject2 = GameObject.Instantiate(this.costPrefab);
            gameObject2.GetComponent<Text>().text = LocalizeTextDataModel.instance.GetText("SupportMoney") + cost.money;
            gameObject2.GetComponent<ContentSizeFitter>().SetLayoutHorizontal();
            this.AddcostItem(gameObject2);
            GameObject gameObject3 = GameObject.Instantiate(this.costPrefab);
            gameObject3.GetComponent<Text>().text = LocalizeTextDataModel.instance.GetText("SupportEnergy") + cost.energy;
            gameObject3.GetComponent<ContentSizeFitter>().SetLayoutHorizontal();
            this.AddcostItem(gameObject3);
        }
        public void AddcostItem(GameObject gameObject)
        {
            if (this.cost.GetChild(0).childCount<= this.cost.GetChild(1).childCount)
            {
                gameObject.transform.SetParent(this.cost.GetChild(0));
                gameObject.transform.localScale = new Vector3(1, 1, 1);
                //gameObject.transform.position = new Vector3(0, 0, 0);

            }
            else
            {
                gameObject.transform.SetParent(this.cost.GetChild(1));
                gameObject.transform.localScale = new Vector3(1, 1, 1);
                //gameObject.transform.position = new Vector3(0, 0, 0);
            }
        }
        public void AddrewardItem(GameObject gameObject)
        {
            //File.WriteAllText(Harmony_Patch.path + "/Count.txt", this.reward.GetChild(0).childCount.ToString()+"   "+ this.reward.GetChild(1).childCount.ToString());
            if (this.reward.GetChild(0).childCount <= this.reward.GetChild(1).childCount)
            {
                gameObject.transform.SetParent(this.reward.GetChild(0));
                gameObject.transform.localScale = new Vector3(1, 1, 1);

            }
            else
            {
                gameObject.transform.SetParent(this.reward.GetChild(1));
                gameObject.transform.localScale = new Vector3(1, 1, 1);
            }
        }
        private void Awake()
        {
            this.OnOpenPanel();
        }
        public void OnOpenPanel()
        {
            this.num =0;
            this.curType = 0;
            this.index = SefiraManager.instance.GetActivatedSefiras()[0].sefiraEnum;
            this.UpdateSupporterMain();
            this.UpdateSefiraContract();
            this.OnClickSwichButton(0, this.SwitchButton1.gameObject);
        }
        public void SetSefira(SefiraEnum sefira)
        {
            //File.WriteAllText(Harmony_Patch.path + "/Sefira.txt",sefira.ToString());
            this.curSefira = sefira;
            foreach (MaskableGraphic maskableGraphic in graphic)
            {
                maskableGraphic.color = UIColorManager.instance.GetSefiraColor(this.curSefira).ui_1;
            }
        }
        public void UpdateSupporterMain()
        {
            int n = 0;
            try { 
            for (int i = 0; i < this.supporterSlots.Length; i++)
            {
                    n++;
                supporterSlots[i].InitSupporter(SupportManager.Instance.GetSupporter(num + i, this.curType));
            }n++;
            this.OnSupporterClick(supporterSlots[0].curtSupporter);
                n++;

                if (SupportManager.Instance.GetSupporter(num - 6, this.curType) != null)
                {
                    this.nextpage.gameObject.transform.Find("Image (1)").gameObject.SetActive(true);
                }
                else
                {
                    this.nextpage.gameObject.transform.Find("Image (1)").gameObject.SetActive(false);
                }
                if (SupportManager.Instance.GetSupporter(num - 6, this.curType) != null)
                {
                    this.lastpage.gameObject.transform.Find("Image (1)").gameObject.SetActive(true);
                }
                else
                {
                    this.lastpage.gameObject.transform.Find("Image (1)").gameObject.SetActive(false);
                }
                this.pageSet.text = (Mathf.CeilToInt((num+1) / 6f)).ToString() + "/" + (Mathf.CeilToInt(SupportManager.Instance.GetSupporterDatas(this.curType).Count / 6f)).ToString();
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/UpdateSupporterMain.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
    }));
            }
        }
        public void OnClickSwichButton(int num,GameObject gameObject)
        {
            this.switchSelect.transform.position = gameObject.transform.position;
            this.curType = num;
            this.num = 0;
            this.UpdateSupporterMain();
        }
        public void OnNextPageClick()
        {
            if(SupportManager.Instance.GetSupporter(num + 6,this.curType) != null)
            {
                num += 6;
            }
            this.UpdateSupporterMain();
        }
        public void OnLastPageClick()
        {
            if (SupportManager.Instance.GetSupporter(num -6, this.curType) != null)
            {
                num -= 6;
            }
            this.UpdateSupporterMain();
        }
        public void UpdateSefiraContract()
        {
            //index = SefiraManager.instance.GetActivatedSefiras()[0].sefiraEnum;
            for (int i = 0; i < this.sefiraSupportUnits.Length; i++)
            {
                if (this.sefiraSupportUnits[i] == null)
                {
                    return;
                }
                this.sefiraSupportUnits[i].Init(index+i);
            }
        }
        public void ClearcostItem()
        {
            for (int i = this.cost.GetChild(0).transform.childCount - 1; i >= 0; i--)
            {
                Transform child = this.cost.GetChild(0).transform.GetChild(i);
                GameObject.DestroyImmediate(child.gameObject);
            }
            for (int i = this.cost.GetChild(1).transform.childCount - 1; i >= 0; i--)
            {
                Transform child = this.cost.GetChild(1).transform.GetChild(i);
                GameObject.DestroyImmediate(child.gameObject);
            }
        }
        public void ClearewardItem()
        {
            for (int i = this.reward.GetChild(0).transform.childCount - 1; i >= 0; i--)
            {
                Transform child = this.reward.GetChild(0).transform.GetChild(i);
                GameObject.DestroyImmediate(child.gameObject);
            }
            for (int i = this.reward.GetChild(1).transform.childCount - 1; i >= 0; i--)
            {
                Transform child = this.reward.GetChild(1).transform.GetChild(i);
                GameObject.DestroyImmediate(child.gameObject);
            }
        }
        public void OnClickSefiraRight()
        {
            this.index += 3;
            if (!SefiraManager.instance.GetSefira(this.index).activated)
            {
                index = SefiraManager.instance.GetActivatedSefiras()[0].sefiraEnum;
            }
            this.UpdateSefiraContract();
        }
        public void OnClickSefiraLeft()
        {
            this.index -= 3;
            if (!SefiraManager.instance.GetSefira(this.index).activated)
            {
                index = SefiraManager.instance.GetActivatedSefiras()[0].sefiraEnum;
            }
            this.UpdateSefiraContract();
        }
        public List<MaskableGraphic> graphic = new List<MaskableGraphic>();
        public ItemPanel itemPanel;
        public SefiraEnum curSefira;
        public int dealingDay;
        public SupporterData curPinnedSupporter;
        public SefiraEnum index;//右上角UI的第一个Sefira的
        public int num;//支援的第一个的序号
        public int curType;
        private global::SefiraUIColor _sefiraUIColor;

        public Text Switch1;
        public Text Switch2;
        public Text Switch3;
        public Text Switch4;
        public Text Switch5;
        public Button SwitchButton1;
        public Button SwitchButton2;
        public Button SwitchButton3;
        public Button SwitchButton4;
        public Button SwitchButton5;
        
        public Image switchSelect; 
        public Text SupportSelection;
        public Text SupportEnergy;
        public Text SupportEnergyNum;
        public Text SupportMoney;
        public Text SupportMoneyNum;
        public Text SefiraSupport;
        public Text LastPage;
        public Text NextPage;
        public Button lastpage;
        public Button nextpage;
        public Text confirm;
        public Button confirmButton;
        public Button Sub;
        public Button Add;
        public Text pageSet;
        public Image SupporterImage;
        public Text supporterDesc;
        public Text supporterName;
        public Button supporterUpgrade;
        public Button supportItemSelect;
        public GameObject costPrefab =BlackPassage.AssetLoader.Support.LoadAsset<GameObject>("CostUnit");
        public GameObject supportPrefab = BlackPassage.AssetLoader.Support.LoadAsset<GameObject>("SupportUnit");
        public Text SupportCost;
        public Image costLeft;
        public Image costRight;
        public Text SupportReward;
        public Image rewardLeft;
        public Image rewardRight;

        public Text SupportAgent;//后面改成AgentSlot
        public Text SupportAgentNum;
        public Button agentLeft;
        public Button agentRight;

        public Text SupportLast;
        public Text Day;
        public Text DayNum;
        public RectTransform cost;
        public RectTransform reward;
        public SupporterSlot[] supporterSlots = new SupporterSlot[6];
        public SefiraSupportUnit[] sefiraSupportUnits = new SefiraSupportUnit[3];
        public class MoverButton :MonoBehaviour
        {
            public bool OnPressed;
            public int direction;
            public void OnPress(BaseEventData bData)
            {
                float min = (mover.transform.parent as RectTransform).sizeDelta.x - ((mover.transform as RectTransform).sizeDelta.x * (mover.transform as RectTransform).localScale.x);
                File.WriteAllText(Harmony_Patch.path + "/OnPressMin.txt", min.ToString()); ;
                //File.WriteAllText(Harmony_Patch.path + "/OnPress.txt", "");
                this.OnPressed =true;
             
            }
            public GameObject mover;
            public void Update()
            {
                if (this.OnPressed)
                {
                        //float max = (mover.transform.parent as RectTransform).rect.xMax - ((mover.transform as RectTransform).rect.width * (mover.transform as RectTransform).localScale.x);
                        float min = (mover.transform.parent as RectTransform).sizeDelta.x - ((mover.transform as RectTransform).sizeDelta.x * (mover.transform as RectTransform).localScale.x);
                        if (min < 0)
                        {
                            //+ (this.reward as RectTransform).rect.width * (this.reward as RectTransform).localScale.x;
                            if (direction == 1)
                            {
                                (mover.transform as RectTransform).anchoredPosition = new Vector2(Mathf.Min((mover.transform as RectTransform).anchoredPosition.x + 1, 0), 0);
                            }
                            else
                            {
                                (mover.transform as RectTransform).anchoredPosition = new Vector2(Mathf.Max((mover.transform as RectTransform).anchoredPosition.x - 1, min), 0);

                            }
                        }
                 }
            }
            public void OnPointerUp(BaseEventData bData)
            {
                //File.WriteAllText(Harmony_Patch.path + "/OnPointerUp.txt", "");
                if (this.OnPressed)
                {
                    this.OnPressed = false;
                }
            }
        }
        public class UpgradePanel
        {
            public UpgradePanel(Transform transform) 
            {
                this.titleText = transform.Find("Text").GetComponent<Text>();
                this.requireText = transform.Find("RequirePanel").Find("Text").GetComponent<Text>();
                this.levelSwitchLeft = transform.Find("RequirePanel").Find("Image").Find("Left").GetComponent<Button>();
                this.levelSwitchRight = transform.Find("RequirePanel").Find("Image").Find("Right").GetComponent<Button>();
                this.level = transform.Find("RequirePanel").Find("Image").Find("curLevel").GetComponent<Text>();
                this.curtText = transform.Find("CurrntPanel").Find("Text").GetComponent<Text>();
                this.upLeft = transform.Find("RequirePanel").Find("Left").GetComponent<Button>();
                this.upRight = transform.Find("RequirePanel").Find("Right").GetComponent<Button>();
                this.Require1 = transform.Find("RequirePanel").Find("Require1").GetComponent<Text>();
                this.Require2 = transform.Find("RequirePanel").Find("Require2").GetComponent<Text>();
                this.Require3 = transform.Find("RequirePanel").Find("Require3").GetComponent<Text>();
                this.UpgradeButton = transform.Find("CurrntPanel").Find("LevelUpButton").GetComponent<Button>();
                this.downLeft = transform.Find("CurrntPanel").Find("Left").GetComponent<Button>(); 
                this.downRight = transform.Find("CurrntPanel").Find("Right").GetComponent<Button>();
                this.curt1 = transform.Find("CurrntPanel").Find("Require1").GetComponent<Text>();
                this.curt2 = transform.Find("CurrntPanel").Find("Require2").GetComponent<Text>();
                this.curt3 = transform.Find("CurrntPanel").Find("Require3").GetComponent<Text>();
            }
            public Text titleText;
            public Text requireText;
            public Text curtText;
            public Button levelSwitchRight;
            public Button levelSwitchLeft;
            public Text Require1;
            public Text Require2;
            public Text Require3;
            public Button upRight;
            public Button upLeft;
            public Button downRight;
            public Button downLeft;
            public Text curt1;
            public Text curt2;
            public Text curt3;
            public Button UpgradeButton;
            public Text level;
        }
        public class SupporterSlot
        {
            public SupporterSlot(Transform transform)
            {
               this.Icon = transform.Find("Icon").GetComponent<Image>();
                this.button = this.Icon.GetComponent<Button>();
                this.Name = transform.Find("AbledSupport").Find("Name").GetComponent<Text>();
                this.CanBeSupportedTimeInACycle = transform.Find("AbledSupport").Find("Text").GetComponent<Text>();
                this.Type = transform.Find("AbledSupport").Find("TypeName").GetComponent<Text>();
                this.LockedSupport = transform.Find("LockedSupport");
            }
            public void InitSupporter(SupporterData supporter)
            {
                if(supporter == null)
                {
                    this.LockedSupport.gameObject.SetActive(true);

                    return;
                }
                this.curtSupporter = supporter;
                this.LockedSupport.gameObject.SetActive(false);
                this._supporter = supporter;
                this.Name.text =LocalizeTextDataModel.instance.GetText("Supporter_"+this._supporter.id.ToString()+"_Name");
                this.CanBeSupportedTimeInACycle.text = LocalizeTextDataModel.instance.GetText("CanBeSupportedTimeInACycle").Replace("#0",supporter.canBeSupportedTimeInACycle.ToString());
                if (supporter.icon.bounds.size.x > supporter.icon.bounds.size.y)
                {
                    this.Icon.rectTransform.sizeDelta = new Vector2(70f, 70f* supporter.icon.bounds.size.y / supporter.icon.bounds.size.x);
                }
                else
                {
                    this.Icon.rectTransform.sizeDelta = new Vector2(70f * supporter.icon.bounds.size.x / supporter.icon.bounds.size.y, 70f);

                }
                this.Icon.sprite = supporter.icon;
                this.Type.text = LocalizeTextDataModel.instance.GetText("Support_" + supporter.type.ToString().ToLower());
            }
            public SupporterData curtSupporter;
            public Button button;
            private SupporterData _supporter;
            public Text Name; 
            public Text CanBeSupportedTimeInACycle;
            public Text Type;
            public Image Icon;
            public Transform LockedSupport;
            public Transform AbledSupport;
        }
        public class SefiraSupportUnit
        {
            public SefiraSupportUnit(Transform transform)
            {
                this.sefiraName = transform.Find("Text").GetComponent<Text>();
                this.Icon = transform.Find("Icon").GetComponent<Image>();
                this.EndDay = transform.Find("Text (1)").GetComponent<Text>();
                this.EndDayNum = transform.Find("DayText").GetComponent<Text>();
                this.NoneText = transform.Find("NoneText").GetComponent<Text>();
            }
            public void InitStaicText()
            {
                this.EndDay.text = LocalizeTextDataModel.instance.GetText("SupportEndDay");
                this.NoneText.text = LocalizeTextDataModel.instance.GetText("SupportNoneText");
            }
            public void Init(SefiraEnum sefira)
            {
                if (SefiraManager.instance.GetSefira(sefira)==null||! SefiraManager.instance.GetSefira(sefira).activated)
                {
                    this.sefiraName.gameObject.SetActive(false);
                    this.NoneText.gameObject.SetActive(false);
                    this.EndDayNum.gameObject.SetActive(false);
                    this.EndDay.gameObject.SetActive(false);
                    this.Icon.sprite = this.banned;
                    return;
                }
                this.sefiraName.gameObject.SetActive(true);
                this.sefiraName.text = LocalizeTextDataModel.instance.GetTextAppend(new string[]
                {   
                    SefiraName.GetSefiraByEnum(sefira),
                    "Name"
                });
                Supporter supporter = SupportManager.Instance.GetActiveSupporter(sefira);
                if (supporter != null)
                {
                    this.NoneText.gameObject.SetActive(false);
                    this.EndDayNum.gameObject.SetActive(true);
                    this.EndDay.gameObject.SetActive(true);
                    this.Icon.sprite = supporter.data.icon;
                    this.EndDayNum.text = LocalizeTextDataModel.instance.GetText("SupportEndDayNumber").Replace("#0",(PlayerModel.instance.GetDay()+ supporter.remainTime).ToString());
                }
                else
                {
                    this.NoneText.gameObject.SetActive(true);
                    this.EndDayNum.gameObject.SetActive(false);
                    this.EndDay.gameObject.SetActive(false);
                    this.Icon.sprite = this.banned;
                }
            }
            public Text sefiraName;
            public Image Icon;
            public Text EndDay;
            public Text EndDayNum;
            public Text NoneText;
            public SefiraEnum sefira;
            public Sprite banned
            {
                get 
                { 
                    if(SupportUI.SefiraSupportUnit.ban == null)
                    {
                        if (Harmony_Patch.textures.TryGetValue("ban", out Texture2D texture2))
                        {
                            SupportUI.SefiraSupportUnit.ban = Sprite.Create(texture2, new Rect(0f, 0f, (float)texture2.width, (float)texture2.height), new Vector2(0.5f, 0.5f));
                        }
                    }
                    return SupportUI.SefiraSupportUnit.ban; 
                }
            }
            public static Sprite ban;
        }
        public class ItemPanel
        {
            public ItemPanel(Transform transform)
            {
                this.curPanel = transform.gameObject;
                this.ItemSelect = transform.Find("Text").GetComponent<Text>();
                this.rectTransform = transform.Find("Scroll View").Find("Viewport").Find("Content").GetComponent<RectTransform>();
            }
            public GameObject curPanel;
            public void InitStaicText()
            {
                this.ItemSelect.text = LocalizeTextDataModel.instance.GetText("SupportItemSelect");
            }
            public void ClearItem()
            {
                itemUnitPanels.Clear();
                for (int i = this.rectTransform.childCount - 1; i >= 0; i--)
                {
                    Transform child = this.rectTransform.GetChild(i);
                    GameObject.Destroy(child.gameObject);
                }
            }
            public void OnOpenPanel()
            {
                this.curPanel.SetActive(true);
                this.ClearItem();
                foreach (HoldingItem item in ItemGlobalPakage.curtPakage.items)
                {
                    this.AddItem(item);
                }
            }
            public void AddItem(HoldingItem holdingItem)
            {
                GameObject gameObject = GameObject.Instantiate(this.prefab);
                gameObject.transform.SetParent(this.rectTransform);
                gameObject.transform.localScale = Vector3.one;
                ItemUnitPanel panel = new ItemUnitPanel(gameObject.transform);
                panel.Initdata(holdingItem);
            }
            public List<ItemUnitPanel> itemUnitPanels = new List<ItemUnitPanel>();
            public Text ItemSelect;
            public RectTransform rectTransform;
            public GameObject prefab = BlackPassage.AssetLoader.Support.LoadAsset<GameObject>("Item");
            public class ItemUnitPanel
            { 
                public ItemUnitPanel(Transform transform)
                {
                    this.Icon = transform.Find("Vertical").Find("Image").GetComponent<Image>();
                    this.Name = transform.Find("Vertical").Find("ItemName").GetComponent<Text>();
                    this.effectText = transform.Find("Vertical").Find("Text").GetComponent<Text>();
                    this.Desc = transform.Find("Desc").GetComponent<Text>();
                    this.SpecialDesc = transform.Find("DetailDesc").GetComponent<Text>();
                    this.cannotcost = transform.Find("GameObject").Find("Text").GetComponent<Text>();
                    this.button = transform.Find("GameObject").Find("Image").GetComponent<Button>();
                    this.last = transform.Find("GameObject").Find("Line2").Find("Last").GetComponent<Text>();
                    this.num = transform.Find("GameObject").Find("Line2").Find("Num").GetComponent<Text>();
                    this.InitStaicText();
                }
                public void InitStaicText()
                {
                    this.effectText.text = LocalizeTextDataModel.instance.GetText("SupportItemEffect");
                    this.last.text = LocalizeTextDataModel.instance.GetText("SupportItemLast");
                    this.cannotcost.text = LocalizeTextDataModel.instance.GetText("SupportItemCannotCost");
                }
                public void Initdata(HoldingItem itemData)
                {
                    this.data = itemData.info;
                    this.Icon.sprite = this.data.Icon;
                    this.Name.text =LocalizeTextDataModel.instance.GetText(this.data.name);
                    this.Desc.text = LocalizeTextDataModel.instance.GetText(this.data.desc);
                    //this.SpecialDesc.text =itemData.specialDesc;
                    this.num.text = itemData.num.ToString();
                }
                public HoldingItemInfo data;
                public Image Icon;
                public Text Name;
                public Text effectText;
                public Text Desc;
                public Text SpecialDesc;
                public Text cannotcost;
                public Text last;
                public Text num;
                public Button button;
            }
        }
        public static SupportUI curUI
        {
            get
            {
                if (SupportUI._instance == null)
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(BlackPassage.AssetLoader.Support.LoadAsset<GameObject>("SupportUI"));
                    SupportUI._instance = gameObject.AddComponent<SupportUI>();
                    SupportUI._instance.InitStaticText();
                    SupportUI._instance.EnableButtons();
                    gameObject.transform.SetParent(DeployUI.instance.sefiraList.sefiraPanels[0].script.transform.parent);
                    gameObject.transform.localPosition = new Vector3(0, 0, 0);
                }
                return SupportUI._instance;
            }
        }
        private static SupportUI _instance;
    }
    public class SupportManager
    {
        public void MakeDeail(SefiraEnum sefiraEnum,SupporterData data,int day)
        {
            Supporter supporter = this.GetActiveSupporter(sefiraEnum);
            if (supporter!=null)
            {
                supporter.ActiveSefiraSupport(sefiraEnum, day);
            }
            else
            {
                supporter = new Supporter();
                supporter.Init(data);
                supporter.ActiveSefiraSupport(sefiraEnum, day);
                this.contracts.Add(sefiraEnum,supporter);
            }
            SupportUI.curUI.UpdateSefiraContract();
        }
        public SupporterData GetSupporter(int num,int index=0)
        {
            if (this.GetSupporterDatas(index)==null||num >= this.GetSupporterDatas(index).Count|| num<0)
            {
                return null;
            }
            return this.GetSupporterDatas(index)[num];
        }
        public List<SupporterData> GetSupporterDatas(int n=0)
        {
            if(n== 0)
            {
                return this.supporterDatas;
            }
            else
            {
                List<SupporterData> list = new List<SupporterData>();
                foreach (var item in this.supporterDatas)
                {
                    if(item.type == (SupporterType)n)
                    {
                        list.Add(item);
                    }
                }
                return list;
            }
        }
        public Supporter GetActiveSupporter(SefiraEnum sefiraEnum)
        { 
            if (contracts.TryGetValue(sefiraEnum, out var supporter))
            {
                return supporter;
            }
            return null;
        }
        public void ReadSupporterData()
        {
            int i = 0;
            try
            {
                this.ReadSupportData();
                bool flag = File.Exists(Harmony_Patch.path + "/MapGraphBuild/BaseSupporterData.txt");
                if (flag)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    string xml = File.ReadAllText(Harmony_Patch.path + "/MapGraphBuild/BaseSupporterData.txt");
                    xmlDocument.LoadXml(xml);
                    IEnumerator enumerator = xmlDocument.SelectSingleNode("Supporter_list").SelectNodes("supporter").GetEnumerator();
                    i = 1;
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        SupporterData supporter = new SupporterData();
                        XmlAttributeCollection attributes = xmlNode.Attributes;
                        i = 2;
                        if (attributes.GetNamedItem("id") != null)
                        {
                            supporter.id = int.Parse(attributes.GetNamedItem("id").InnerText);
                        }
                        if (attributes.GetNamedItem("type") != null)
                        {
                            supporter.type = SupportManager.GetSupporterType(attributes.GetNamedItem("type").InnerText);
                        }
                        if (xmlNode.SelectSingleNode("maxLevel") != null)
                        {

                            supporter.maxLevel = int.Parse(xmlNode.SelectSingleNode("maxLevel").InnerText);
                        }
                        if (xmlNode.SelectSingleNode("canBeSupportedTimeInACycle") != null)
                        {

                            supporter.canBeSupportedTimeInACycle = int.Parse(xmlNode.SelectSingleNode("canBeSupportedTimeInACycle").InnerText);
                        }
                        if (xmlNode.SelectSingleNode("Icon") != null)
                        {
                            if (Harmony_Patch.textures.TryGetValue(xmlNode.SelectSingleNode("Icon").InnerText, out Texture2D texture2))
                            {
                                supporter.icon = Sprite.Create(texture2, new Rect(0f, 0f, (float)texture2.width, (float)texture2.height), new Vector2(0.5f, 0.5f));
                            }
                        }
                        XmlNodeList xmlNodeList = xmlNode.SelectNodes("Level");
                        if (xmlNodeList != null && xmlNodeList.Count > 0)
                        {
                            IEnumerator enumerator2 = xmlNodeList.GetEnumerator();
                            try
                            {
                                while (enumerator2.MoveNext())
                                {
                                    object obj4 = enumerator2.Current;
                                    XmlNode xmlNode2 = (XmlNode)obj4;
                                    SupporterData.LevelData levelData = new SupporterData.LevelData();
                                    int id = int.Parse(xmlNode2.Attributes.GetNamedItem("num").InnerText);
                                    levelData.level = id;
                                    XmlNode xmlNode3 = xmlNode2.SelectSingleNode("Require");
                                    if(xmlNode3!= null)
                                    {
                                        SupporterData.Require require = new SupporterData.Require();
                                        if (xmlNode3.SelectSingleNode("trust") != null)
                                        {
                                            require.trust = int.Parse(xmlNode3.SelectSingleNode("trust").InnerText);
                                        }
                                        if (xmlNode3.SelectSingleNode("sefira") != null)
                                        {
                                            require.sefira = int.Parse(xmlNode3.SelectSingleNode("sefira").InnerText);
                                        }
                                        if (xmlNode3.SelectSingleNode("money") != null)
                                        {
                                            require.money = int.Parse(xmlNode3.SelectSingleNode("money").InnerText);
                                        }
                                        if (xmlNode3.SelectSingleNode("requireScript") != null)
                                        {
                                            require.requireScript = xmlNode3.SelectSingleNode("requireScript").InnerText;
                                        }
                                        levelData.require = require;
                                    }
                                    XmlNode xmlNode4 = xmlNode2.SelectSingleNode("CostData");
                                    if (xmlNode4 != null)
                                    {
                                        SupporterData.CostData cost = this.GetCostData(xmlNode4);
                                        levelData.dailycost = cost;
                                    }
                                    XmlNode xmlNode5 = xmlNode2.SelectSingleNode("SupportDataList");
                                    if (xmlNode5 != null)
                                    {
                                        XmlNodeList xmlNodeList2 = xmlNode5.SelectNodes("SupportData");
                                        if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
                                        {
                                            IEnumerator enumerator3 = xmlNodeList2.GetEnumerator();
                                            try
                                            {
                                                while (enumerator3.MoveNext())
                                                {
                                                    object obj5 = enumerator3.Current;
                                                    XmlNode xmlNode6 = (XmlNode)obj5;
                                                    SupportData supportData = this.GetSupportdata(int.Parse(xmlNode6.Attributes.GetNamedItem("id").InnerText));
                                                    if(supportData != null)
                                                    levelData.list.Add(supportData);
                                                }

                                            }
                                            finally
                                            {
                                                IDisposable disposable;
                                                if ((disposable = (enumerator3 as IDisposable)) != null)
                                                {
                                                    disposable.Dispose();
                                                }
                                            }
                                        }
                                    }
                                    supporter.levels.Add(levelData);
                                }

                            }
                            finally
                            {
                                IDisposable disposable;
                                if ((disposable = (enumerator2 as IDisposable)) != null)
                                {
                                    disposable.Dispose();
                                }
                            }
                        }
                        this.supporterDatas.Add(supporter);
                       
                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/ReadSupporterDataError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
        }
        public void ReadSupportData()
        {
            int i = 0;
            try
            {
                bool flag = File.Exists(Harmony_Patch.path + "/MapGraphBuild/BaseSupportData.txt");
                if (flag)
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    string xml = File.ReadAllText(Harmony_Patch.path + "/MapGraphBuild/BaseSupportData.txt");
                    xmlDocument.LoadXml(xml);
                    IEnumerator enumerator = xmlDocument.SelectSingleNode("Support_list").SelectNodes("support").GetEnumerator();
                    i = 1;
                    while (enumerator.MoveNext())
                    {
                        object obj = enumerator.Current;
                        XmlNode xmlNode = (XmlNode)obj;
                        SupportData support = new SupportData();
                        XmlAttributeCollection attributes = xmlNode.Attributes;
                        i = 2;
                        if (attributes.GetNamedItem("id") != null)
                        {
                            support.id = int.Parse(attributes.GetNamedItem("id").InnerText);
                        }
                        if (xmlNode.SelectSingleNode("desc_effect") != null)
                        {
                            support.desc_effect = xmlNode.SelectSingleNode("desc_effect").InnerText;
                        }
                        if (xmlNode.SelectSingleNode("desc_long") != null)
                        {
                            support.desc_long = xmlNode.SelectSingleNode("desc_long").InnerText;
                        }
                        if (xmlNode.SelectSingleNode("desc") != null)
                        {
                            support.desc = xmlNode.SelectSingleNode("desc").InnerText;
                        }
                        if (xmlNode.SelectSingleNode("script") != null)
                        {
                            support.script = xmlNode.SelectSingleNode("script").InnerText;
                        }
                        this.supportDatas.Add(support);

                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/ReadSupportDataError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            i.ToString()
                }));
            }
        }
        public SupporterData.CostData GetCostData(XmlNode xmlNode)
        {
            if(xmlNode == null)
            {
                return null;
            }
            SupporterData.CostData costData = new SupporterData.CostData();
            if (xmlNode.SelectSingleNode("energy") != null)
            {
                costData.energy = int.Parse(xmlNode.SelectSingleNode("energy").InnerText);
            }
            if (xmlNode.SelectSingleNode("money") != null)
            {
                costData.money = int.Parse(xmlNode.SelectSingleNode("money").InnerText);
            }
            if (xmlNode.SelectSingleNode("necessaryItem") != null)
            {
                costData.necessaryItem = int.Parse(xmlNode.SelectSingleNode("necessaryItem").Attributes.GetNamedItem("id").InnerText);
            }
            if (xmlNode.SelectSingleNode("OutCost") != null)
            {
                costData.outcost = this.GetCostData(xmlNode.SelectSingleNode("OutCost"));
            }
            return costData;
        }
        public SupportData GetSupportdata(int id) 
        {
            SupportData result = this.supportDatas.Find(x => x.id == id);
            return result;
        }
        public static SupporterType GetSupporterType(string str)
        {
            string text = str.ToLower();
            switch (text)
            {
                case "company": return SupporterType.COMPANY;
                case "association": return SupporterType.ASSOCIATION;
                case "firm": return SupporterType.FIRM;
                case "gang": return SupporterType.GANG;
                case "creature": return SupporterType.CREATURE;
                default: return SupporterType.NONE;
            }
        }
        public static Support GetSupport(string name)
        {
            Support __result;
            if (name != null)
            {
                object obj = null;
                foreach (Assembly assembly in Add_On.instance.AssemList)
                {
                    foreach (Type type in assembly.GetTypes())
                    {
                        bool flag = type.Name == name;
                        if (flag)
                        {
                            obj = Activator.CreateInstance(type);
                            return (Support)((object)obj);
                        }
                    }

                }
            }
            __result = new Support();
            return __result;
        }
        public static SupportManager Instance
        {
            get
            {
                if (SupportManager._instance == null)
                {
                    SupportManager._instance = new SupportManager();
                }
                return SupportManager._instance;
            }
        }
        private static SupportManager _instance = new SupportManager();
        public Dictionary<SefiraEnum, Supporter> contracts = new Dictionary<SefiraEnum, Supporter>();
        //public List<Supporter> supporters = new List<Supporter>();
        public List<SupporterData> supporterDatas = new List<SupporterData>();
        public List<SupportData> supportDatas = new List<SupportData>();
    }
    public class Supporter
    {

        public void Init(SupporterData data)
        {
            int n = 0;
            try
            {
                this.data = data;
                this.level = 1;
                n = 1;
                for (int i = 0; i < data.levels.Count; i++)
                {
                    n++;
                    List<Support> list = new List<Support>();
                    for (int j = 0; j < data.levels[i].list.Count; j++)
                    {
                        SupportData supportData = data.levels[i].list[j];
                        Support support = SupportManager.GetSupport(supportData.script);
                        support.data = supportData;
                        list.Add(support);
                    }
                    n++;
                    this.supports.Add(data.levels[i].level, list);
                }
            }
            catch (Exception ex)
            {

                File.WriteAllText(Harmony_Patch.path + "/SupportInitError.txt", string.Concat(new string[]
                {
            ex.Message,
            Environment.NewLine,
            ex.StackTrace,
            Environment.NewLine,
            n.ToString()
                }));
            }
        }
        public void ActiveSefiraSupport(SefiraEnum curSefira,int remainTime)
        {
            if (curSefira != this.curSefira)
            {
                this.curSefira = curSefira;
                this.remainTime = remainTime;
                this.EnableSupport();
            }
            else
            {
                this.remainTime += remainTime;
            }
        }
        public void EnableSupport()
        {
            List<Support> supports = this.supports[this.level];
            foreach (var support in supports)
            {
                 this.activatedSupports.Add(support);
            }
        }
        public void Cost()
        {

        }
        public int Level
        {
            get
            {
                return this.level;
            }
        }
        private int level;
        public int remainTime;
        public SefiraEnum curSefira;
        public SupporterData data;
        public List<Support> activatedSupports = new List<Support>();
        public Dictionary<int, List<Support>> supports = new Dictionary<int, List<Support>>();
    }
    public class SupporterRequire
    {
        public virtual bool Check()
        {
            return false;
        }
    }
    public class Support_K_Bullet : Support
    {
        public override void OnStageStart()
        {
            base.OnStageStart();
            //GlobalBullet.GlobalBulletManager.instance.currentBullet++;
            this.num = 1;
        }
        public override void OnFixedUpdate()
        {
            if (num > 0)
            {
                if (Input.GetMouseButtonDown(0) && UnitMouseEventManager.instance.isPointerEntered && GlobalBullet.GlobalBulletWindow.CurrentWindow.CurrentSelectedBullet == GlobalBullet.GlobalBulletType.RECOVER_HP)
                {
                    num--;
                    GlobalBullet.GlobalBulletManager.instance.currentBullet++;
                }
            }
        }
        public int num;
    }
    public class Support
    {
        public virtual void OnStageStart() 
        {

        }
        public virtual void OnFixedUpdate()
        {

        }
        public SupportData data;

    }
    public class SupportData
    {
        public int id;
        public string desc_effect;
        public string desc_long;
        public string desc;
        public string script;
    }
    public class SupporterData
    {
        public int id;
        public int maxLevel;
        public Sprite icon;
        public int canBeSupportedTimeInACycle;
        public SupporterType type;
        public List<LevelData> levels = new List<LevelData>();
        public class LevelData
        {
            public int level;
            public Require require;
            public CostData dailycost;
            public List<SupportData> list = new List<SupportData>();
        }
        public class Require
        {
            public int trust;
            public int sefira;
            public int money;
            public string requireScript;
        }
        public class CostData
        {
            public int energy;
            public int money;
            public int necessaryItem;
            public CostData outcost;
        }
    }
      
    public enum SupporterType
    {
        NONE,
        COMPANY,
        ASSOCIATION,
        GANG, 
        FIRM,
        CREATURE
    }
}
namespace Item
{
    public class HoldingItem
    {
        public HoldingItemInfo info;
        public int num;
    }
    public class ItemGlobalPakage
    {
        public static ItemGlobalPakage curtPakage = new ItemGlobalPakage();
        public List<HoldingItem> items = new List<HoldingItem>()
        {
            new HoldingItem()
            {
                info = HoldingItemInfo.GetTestItem() 
            }
        };
    }
    public class ItemDataManager
    {
        public Dictionary<string, HoldingItemInfo> itemInfos = new Dictionary<string, HoldingItemInfo>();
    }
    public class HoldingItemInfo
    {
        public string name;
        public bool costable;
        public string desc;
        public string specialDesc;
        public Sprite Icon;
        public int maxNum;
        public string script;
        public static HoldingItemInfo GetTestItem()
        {
            if (Harmony_Patch.textures.TryGetValue("EnergyBox", out Texture2D texture2))
            {
            }
            return new HoldingItemInfo()
            {
                name = "test_name",
                desc = "test_desc",
                specialDesc = "test_special",
                Icon = Sprite.Create(texture2, new Rect(0f, 0f, (float)texture2.width, (float)texture2.height), new Vector2(0.5f, 0.5f)),
                maxNum = 999,
                costable = true,
                script = "testitem"
            };
        }
    }
}
/*
namespace Conversation
{
    public class ConversationManager { }

    public class Conversation
    {
        public virtual bool CanStartConversation()
        {
            return true;
        }
        public virtual void StartConversation()
        {

        }
        public void Destory()
        {

        }
        public virtual void ContinueConversationLyrics()
        {
            if(this.conversationLyrics.Count <= 0)
            {
                return;
            }
            ConversationLyrics lyrics = this.GetCurrentLyrics();
            lyrics.remainTime -= Time.deltaTime;
            if(lyrics.remainTime < 0)
            {
                this.conversationLyrics.Remove(lyrics);
            }
        }
        public ConversationLyrics GetCurrentLyrics()
        {
            return conversationLyrics[0];
        }
        public List<ConversationLyrics> conversationLyrics =new List<ConversationLyrics>();
        public AgentModel agent1;
        public AgentModel agent2;
        public ConversationInfo metaInfo;
    }
    public class ConversationInfo
    {
        public List<string> lyrics;
        public bool movable;
        public bool interruptable;
        public CONVERSATIONTYPE type;
        public string agentName1;
        public string agentName2;

    }
    
    public enum CONVERSATIONTYPE
    {
        NONE,
        ENCOUNTER,
        SPECIAL

    }
    public class ConversationLyrics
    {
        public void Destroy()
        {

        }
        public AgentModel agent;
        public AgentLyrics agentLyrics;
        public ConversationLyricsInfo metoInfo;
        public float remainTime;
    }
    public class ConversationLyricsInfo 
    {
        public string text;
        public string id;
        public float remainTime;
        public string nextid;
        public LYRICSCHANGETYPE type;
        public List<ConversationLyricsChangeInfo> changeInfos;
        public class ConversationLyricsChangeInfo
        {
            public int Priority;
            public string Name;
            public LYRICSCHECKTYPE change;
            public int changelevel;
            public int titleid;
            public bool upcheck;

        }
    }
   
    public enum LYRICSCHANGETYPE
    {
        NONE,
        CHOICE, 
        BRANCHES

    }

    public enum LYRICSCHECKTYPE 
    {
        NONE,
        LEVEL,
        FROMTITLE,
        LASTTITLE,
        SPECIAL

    }


}
*/
namespace BulletExtra
{
    public class BulletExtraManager 
    {
        public static GlobalBullet.GlobalBulletUISlot newBulletSlot;
        public void SetNewBulletSlot()
        {
            BulletExtraManager.newBulletSlot = UnityEngine.Object.Instantiate<GlobalBulletUISlot>(GlobalBulletWindow.CurrentWindow.slots[0], GlobalBulletWindow.CurrentWindow.slots[0].transform.parent);
            BulletExtraManager.newBulletSlot.transform.position = GlobalBulletWindow.CurrentWindow.slots[GlobalBulletWindow.CurrentWindow.slots.Count - 1].transform.position + (GlobalBulletWindow.CurrentWindow.slots[1].transform.position - GlobalBulletWindow.CurrentWindow.slots[0].transform.position);
            BulletExtraManager.newBulletSlot.SlotType = (GlobalBulletType)24;
            string path = Harmony_Patch.path + "/CustomEffect/XianJingBullet.png";
            if (Harmony_Patch.textures.TryGetValue("XianJingBullet", out Texture2D texture2D))
            {
                BulletExtraManager.newBulletSlot.transform.Find("Icon").GetComponent<Image>().sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f));
            }
            BulletExtraManager.newBulletSlot.AlterDisabledColor = new Color(0.18431373f, 0.75686276f, 0.88235295f);
            BulletExtraManager.newBulletSlot.transform.Find("SlotName").GetComponent<Text>().text = LocalizeTextDataModel.instance.GetText("slot-xj-name");
            BulletExtraManager.newBulletSlot.transform.Find("Index").GetComponent<Text>().text = "9";
            BulletExtraManager.newBulletSlot.GetComponentInChildren<TooltipMouseOver>().ID = "slot-xj-effect";
            BulletExtraManager.newBulletSlot.name = "Slot_X_XJ";
            BulletExtraManager.newBulletSlot.SetAcitve(true);
            GlobalBulletWindow.CurrentWindow.slots.Add(BulletExtraManager.newBulletSlot);
        }
        public void MakeNewBulletSlot()
        {
            if (BulletExtraManager.newBulletSlot != null)
            {
                return;
            }
            try
            {
                if (GlobalBulletWindow.CurrentWindow != null)
                {
                    Transform transform = GlobalBulletWindow.CurrentWindow.transform.Find("Canvas/ActiveControl/Pivot/Frame");
                    Vector3 vector = transform.localScale;
                    vector *= 1.12f;
                    transform.localScale = vector;
                    transform.localPosition += Vector3.left * 40f;
                    GlobalBulletWindow.CurrentWindow.transform.Find("Canvas/ActiveControl/Pivot/InnerPivot_LayoutController").localPosition += Vector3.left * 65f;
                    this.SetNewBulletSlot();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(Application.dataPath + "/BaseMods/ArkModerror.txt", ex.Message + Environment.NewLine + ex.StackTrace);
            }
        }
        public static BulletExtraManager Instance
        {
            get
            {
                if (BulletExtraManager._instance == null)
                {
                    BulletExtraManager._instance = new BulletExtraManager();
                }
                return BulletExtraManager._instance;
            }
        }
        private static BulletExtraManager _instance = new BulletExtraManager();
    }
    public class BulletExtraData
    {
        public string AimImage;

        public string BulletImage;

        public bool IndependentBulletCount;
    }
}
