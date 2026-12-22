using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Core;
using SlotMachine.Logic;
using SlotMachine.Reels;
using SlotMachine.Audio;
namespace SlotMachine.UI {
public class SlotMachineGame : MonoBehaviour {
 [SerializeField] GameConfig config;
 WeightedSymbolPicker picker; WinEvaluator evaluator; PayoutCalculator payouts; Wallet wallet; FreeSpinCounter freeSpins;
 int betIndex=0; bool spinning; Text balanceText,betText,messageText,freeText; Text[] reelTexts=new Text[3]; Button spinButton;
 AudioFeedback audioFeedback;
 readonly string[] glyphs={"✦","7","BAR","♢","CHERRY","FREE"};
 void Start(){if(config==null)config=ScriptableObject.CreateInstance<GameConfig>();audioFeedback=gameObject.AddComponent<AudioFeedback>();picker=new WeightedSymbolPicker(config.symbols);evaluator=new WinEvaluator();payouts=new PayoutCalculator(config);wallet=new Wallet(config.startingBalance);freeSpins=new FreeSpinCounter();BuildInterface();Refresh();}
 void BuildInterface(){if(FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>()==null){new GameObject("EventSystem",typeof(UnityEngine.EventSystems.EventSystem),typeof(UnityEngine.EventSystems.StandaloneInputModule));}var canvasObject=new GameObject("Game Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
 MakePanel(canvasObject.transform,"Midnight Casino",new Vector2(0,0),new Vector2(1280,720),new Color(.055f,.075f,.14f)); MakeText(canvasObject.transform,"GOLDEN JACKPOT",new Vector2(0,275),new Vector2(650,70),48,new Color(1,.78f,.25f));MakeText(canvasObject.transform,"THREE REELS • ONE LUCKY LINE",new Vector2(0,230),new Vector2(500,30),16,new Color(.55f,.78f,.95f));
 MakePanel(canvasObject.transform,"Reel Cabinet",new Vector2(0,15),new Vector2(760,330),new Color(.13f,.18f,.27f));for(int i=0;i<3;i++){var cell=MakePanel(canvasObject.transform,"Reel "+(i+1),new Vector2((i-1)*220,25),new Vector2(190,230),new Color(.96f,.91f,.76f));reelTexts[i]=MakeText(cell.transform,"7",Vector2.zero,new Vector2(180,150),52,new Color(.12f,.13f,.18f));}
 balanceText=MakeText(canvasObject.transform,"",new Vector2(-335,-195),new Vector2(300,55),24,Color.white);betText=MakeText(canvasObject.transform,"",new Vector2(-335,-245),new Vector2(300,45),20,new Color(.8f,.85f,.95f));freeText=MakeText(canvasObject.transform,"",new Vector2(0,-195),new Vector2(260,50),18,new Color(.35f,.95f,.75f));messageText=MakeText(canvasObject.transform,"",new Vector2(0,-265),new Vector2(520,55),24,new Color(1,.8f,.25f));MakeButton(canvasObject.transform,"− BET",new Vector2(340,-210),new Vector2(110,55),()=>{if(!spinning)betIndex=Mathf.Max(0,betIndex-1);Refresh();});MakeButton(canvasObject.transform,"+ BET",new Vector2(465,-210),new Vector2(110,55),()=>{if(!spinning)betIndex=Mathf.Min(config.betSizes.Length-1,betIndex+1);Refresh();});spinButton=MakeButton(canvasObject.transform,"PULL LEVER",new Vector2(0,-315),new Vector2(240,70),()=>{if(!spinning)StartCoroutine(Spin());});}
 IEnumerator Spin(){int bet=config.betSizes[betIndex];bool free=freeSpins.Use();if(!free&&!wallet.TrySpend(bet)){messageText.text="NOT ENOUGH CREDITS";yield break;}spinning=true;spinButton.interactable=false;messageText.text="GOOD LUCK!";SlotSymbol[] result={picker.Pick(),picker.Pick(),picker.Pick()};for(int i=0;i<3;i++){audioFeedback.PlaySpinTick();yield return StartCoroutine(GetComponent<ReelSpinAnimator>()==null?gameObject.AddComponent<ReelSpinAnimator>().Spin(s=>Show(i,s),result[i],1.2f):GetComponent<ReelSpinAnimator>().Spin(s=>Show(i,s),result[i],1.2f));}int prize=payouts.Calculate(result,bet);if(prize>0){wallet.Add(prize);audioFeedback.PlayWin();messageText.text="JACKPOT! +"+prize;}else{int count=evaluator.CountFreeSymbols(result);if(count>=2){freeSpins.Award(config.freeSpinAward);messageText.text="BONUS! +"+config.freeSpinAward+" FREE SPINS";}else messageText.text="NO WIN — TRY AGAIN";}spinning=false;spinButton.interactable=true;Refresh();}
 void Show(int index,SlotSymbol symbol){reelTexts[index].text=glyphs[(int)symbol];reelTexts[index].color=symbol==SlotSymbol.Free?new Color(.05f,.55f,.4f):symbol==SlotSymbol.Wild?new Color(.7f,.35f,.05f):new Color(.12f,.13f,.18f);}
 void Refresh(){if(balanceText==null)return;balanceText.text="CREDITS  "+wallet.Balance;betText.text="BET  "+config.betSizes[betIndex];freeText.text=freeSpins.Remaining>0?"FREE SPINS  "+freeSpins.Remaining:"3 matching symbols win";}
 Text MakeText(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize,Color color){var go=new GameObject(value,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchoredPosition=pos;rt.sizeDelta=size;var text=go.GetComponent<Text>();text.text=value;text.font=Resources.GetBuiltinResource<Font>("Arial.ttf");text.fontSize=fontSize;text.color=color;text.alignment=TextAnchor.MiddleCenter;text.horizontalOverflow=HorizontalWrapMode.Overflow;return text;}
 GameObject MakePanel(Transform parent,string name,Vector2 pos,Vector2 size,Color color){var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchoredPosition=pos;rt.sizeDelta=size;go.GetComponent<Image>().color=color;return go;}
 Button MakeButton(Transform parent,string label,Vector2 pos,Vector2 size,UnityEngine.Events.UnityAction action){var go=MakePanel(parent,label,pos,size,new Color(.08f,.48f,.65f));var b=go.AddComponent<Button>();b.onClick.AddListener(action);var txt=MakeText(go.transform,label,Vector2.zero,size,20,Color.white);txt.raycastTarget=false;return b;}
}
}



