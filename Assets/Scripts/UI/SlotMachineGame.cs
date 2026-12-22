using System.Collections;
using SlotMachine.Audio;
using SlotMachine.Core;
using SlotMachine.Logic;
using SlotMachine.Reels;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SlotMachine.UI
{
    /// <summary>Connects the slot rules, reel animation and player-facing controls.</summary>
    public class SlotMachineGame : MonoBehaviour
    {
        [SerializeField] GameConfig config;

        readonly string[] textSymbols = { "WILD", "7", "BAR", "BELL", "CHERRY", "FREE" };
        readonly string[] spriteNames = { "", "slot-symbol1", "slot-symbol4", "slot-symbol3", "slot-symbol2", "" };
        readonly Color gold = new Color(1f, 0.78f, 0.25f);
        readonly Color pale = new Color(0.96f, 0.91f, 0.76f);

        WeightedSymbolPicker symbolPicker;
        WinEvaluator winEvaluator;
        PayoutCalculator payoutCalculator;
        Wallet wallet;
        FreeSpinCounter freeSpins;
        AudioFeedback audioFeedback;
        SlotMachineUiFactory ui;

        readonly Text[] reelLabels = new Text[3];
        readonly Image[] reelImages = new Image[3];
        readonly Sprite[] symbolSprites = new Sprite[6];
        int betIndex;
        bool isSpinning;
        Text balanceLabel;
        Text betLabel;
        Text freeSpinLabel;
        Text messageLabel;
        Button spinButton;

        void Start()
        {
            if (config == null)
                config = ScriptableObject.CreateInstance<GameConfig>();

            symbolPicker = new WeightedSymbolPicker(config.symbols);
            winEvaluator = new WinEvaluator();
            payoutCalculator = new PayoutCalculator(config);
            wallet = new Wallet(config.startingBalance);
            freeSpins = new FreeSpinCounter();
            audioFeedback = gameObject.AddComponent<AudioFeedback>();
            ui = new SlotMachineUiFactory();

            CreateEventSystemIfNeeded();
            BuildInterface();
            RefreshHud();
            ShowSymbol(0, SlotSymbol.Seven);
            ShowSymbol(1, SlotSymbol.Bell);
            ShowSymbol(2, SlotSymbol.Cherry);
        }

        void CreateEventSystemIfNeeded()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
                return;

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        void BuildInterface()
        {
            GameObject canvasObject = new GameObject("Game Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            ui.CreatePanel(canvasObject.transform, "Background", Vector2.zero, new Vector2(1280, 720), new Color(0.055f, 0.075f, 0.14f));
            ui.CreateText(canvasObject.transform, "Title", "GOLDEN JACKPOT", new Vector2(0, 275), new Vector2(650, 70), 48, gold);
            ui.CreateText(canvasObject.transform, "Subtitle", "THREE REELS  •  ONE LUCKY LINE", new Vector2(0, 230), new Vector2(500, 30), 16, new Color(0.55f, 0.78f, 0.95f));

            GameObject cabinet = ui.CreatePanel(canvasObject.transform, "Reel Cabinet", new Vector2(0, 15), new Vector2(760, 330), new Color(0.13f, 0.18f, 0.27f));
            BuildReels(cabinet.transform);

            balanceLabel = ui.CreateText(canvasObject.transform, "Balance", "", new Vector2(-335, -195), new Vector2(300, 55), 24, Color.white);
            betLabel = ui.CreateText(canvasObject.transform, "Bet", "", new Vector2(-335, -245), new Vector2(300, 45), 20, new Color(0.8f, 0.85f, 0.95f));
            freeSpinLabel = ui.CreateText(canvasObject.transform, "Free Spins", "", new Vector2(0, -195), new Vector2(300, 45), 18, new Color(0.35f, 0.95f, 0.75f));
            messageLabel = ui.CreateText(canvasObject.transform, "Message", "", new Vector2(0, -265), new Vector2(520, 45), 22, gold);

            ui.CreateButton(canvasObject.transform, "− BET", new Vector2(340, -210), new Vector2(110, 55), DecreaseBet);
            ui.CreateButton(canvasObject.transform, "+ BET", new Vector2(465, -210), new Vector2(110, 55), IncreaseBet);
            spinButton = ui.CreateButton(canvasObject.transform, "PULL LEVER", new Vector2(0, -320), new Vector2(240, 68), StartSpin);
        }

        void BuildReels(Transform cabinet)
        {
            for (int index = 0; index < reelLabels.Length; index++)
            {
                GameObject window = ui.CreatePanel(cabinet, "Reel " + (index + 1), new Vector2((index - 1) * 220, 0), new Vector2(190, 230), pale);
                window.AddComponent<RectMask2D>();

                GameObject symbolObject = new GameObject("Symbol Image", typeof(RectTransform), typeof(Image));
                symbolObject.transform.SetParent(window.transform, false);
                RectTransform imageRect = symbolObject.GetComponent<RectTransform>();
                imageRect.anchoredPosition = new Vector2(0, 24);
                imageRect.sizeDelta = new Vector2(155, 155);
                reelImages[index] = symbolObject.GetComponent<Image>();
                reelImages[index].preserveAspect = true;

                reelLabels[index] = ui.CreateText(window.transform, "Symbol Label", "", new Vector2(0, -78), new Vector2(175, 40), 25, new Color(0.12f, 0.13f, 0.18f));
            }
        }

        void DecreaseBet()
        {
            if (isSpinning)
                return;
            betIndex = Mathf.Max(0, betIndex - 1);
            RefreshHud();
        }

        void IncreaseBet()
        {
            if (isSpinning)
                return;
            betIndex = Mathf.Min(config.betSizes.Length - 1, betIndex + 1);
            RefreshHud();
        }

        void StartSpin()
        {
            if (!isSpinning)
                StartCoroutine(SpinReels());
        }

        IEnumerator SpinReels()
        {
            int bet = config.betSizes[betIndex];
            bool usesFreeSpin = freeSpins.Use();
            if (!usesFreeSpin && !wallet.TrySpend(bet))
            {
                messageLabel.text = "NOT ENOUGH CREDITS";
                yield break;
            }

            isSpinning = true;
            spinButton.interactable = false;
            messageLabel.text = "GOOD LUCK!";
            SlotSymbol[] result = { symbolPicker.Pick(), symbolPicker.Pick(), symbolPicker.Pick() };
            ReelSpinAnimator animator = GetComponent<ReelSpinAnimator>();
            if (animator == null)
                animator = gameObject.AddComponent<ReelSpinAnimator>();

            for (int index = 0; index < result.Length; index++)
            {
                audioFeedback.PlaySpinTick();
                int reelIndex = index;
                yield return StartCoroutine(animator.Spin(symbol => ShowSymbol(reelIndex, symbol), result[index], 1.25f));
            }

            ApplySpinResult(result, bet);
            isSpinning = false;
            spinButton.interactable = true;
            RefreshHud();
        }

        void ApplySpinResult(SlotSymbol[] result, int bet)
        {
            int payout = payoutCalculator.Calculate(result, bet);
            if (payout > 0)
            {
                wallet.Add(payout);
                audioFeedback.PlayWin();
                messageLabel.text = "JACKPOT!  +" + payout;
                return;
            }

            if (winEvaluator.CountFreeSymbols(result) >= 2)
            {
                freeSpins.Award(config.freeSpinAward);
                messageLabel.text = "BONUS!  +" + config.freeSpinAward + " FREE SPINS";
                return;
            }

            messageLabel.text = "NO WIN — TRY AGAIN";
        }

        void ShowSymbol(int reelIndex, SlotSymbol symbol)
        {
            int symbolIndex = (int)symbol;
            if (symbolSprites[symbolIndex] == null && !string.IsNullOrEmpty(spriteNames[symbolIndex]))
            {
                Texture2D texture = Resources.Load<Texture2D>("Symbols/" + spriteNames[symbolIndex]);
                if (texture != null)
                    symbolSprites[symbolIndex] = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }

            bool hasSprite = symbolSprites[symbolIndex] != null;
            reelImages[reelIndex].gameObject.SetActive(hasSprite);
            reelLabels[reelIndex].gameObject.SetActive(!hasSprite);
            reelLabels[reelIndex].text = textSymbols[(int)symbol];
            reelLabels[reelIndex].color = symbol == SlotSymbol.Free
                ? new Color(0.05f, 0.55f, 0.4f)
                : new Color(0.12f, 0.13f, 0.18f);

            if (hasSprite)
                reelImages[reelIndex].sprite = symbolSprites[symbolIndex];
        }

        void RefreshHud()
        {
            if (balanceLabel == null)
                return;

            balanceLabel.text = "CREDITS  " + wallet.Balance;
            betLabel.text = "BET  " + config.betSizes[betIndex];
            freeSpinLabel.text = freeSpins.Remaining > 0
                ? "FREE SPINS  " + freeSpins.Remaining
                : "Three matching symbols win";
        }
    }
}

