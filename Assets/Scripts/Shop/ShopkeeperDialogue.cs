
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class ShopkeeperDialogue : MonoBehaviour
{
    [Header("UI References")]
    public GameObject speechBubble;
    public TMP_Text dialogueText;

    [Header("Shop Interaction")]
    public CanvasGroup merchandiseGroup;
    public CanvasGroup checkoutGroup;

    [Header("Lore")]
    public LoreManager loreManager;
    public ShopCart shopCart;
    public GameObject yesButton;
    public GameObject noButton;

    [TextArea(2, 4)]
    public string loreOffer =
        "Interested in a little knowledge? That'll be {price} Mons!";

    [TextArea(2, 4)]
    public string loreDeclined =
        "Maybe another time, then!";

    [TextArea(2, 4)]
    public string loreSoldOut =
        "You've read everything I have!";

    [Header("First Visit")]
    [TextArea(2, 5)]
    public string[] firstVisitLines;

    [Header("Farewell")]
    [TextArea(2, 4)]
    public string[] farewellLines;

    public UnityEvent onFarewellCompleted;

    [Header("Voice Settings")]
    public AudioSource audioSource;
    public AudioClip voiceSound;

    public float characterDelay = 0.04f;
    public float minPitch = 1.1f;
    public float maxPitch = 1.3f;

    [Min(1)]
    public int soundEveryCharacters = 2;

    [Header("Dialogue")]
    [TextArea(2, 4)]
    public string[] greetings;

    [TextArea(2, 4)]
    public string[] itemAddedLines;

    [TextArea(2, 4)]
    public string[] itemRemovedLines;

    [TextArea(2, 4)]
    public string[] purchaseLines;

    [TextArea(2, 4)]
    public string[] insufficientFundsLines;

    [TextArea(2, 4)]
    public string[] casualLines;

    private const string VisitKey =
        "MeowenIntroductionCompleted";

    private bool isIntroduction;
    private bool isFarewell;
    private bool isTyping;
    private bool isLoreOffer;
    private bool isReadingLore;

    private int introductionIndex;
    private Coroutine typingRoutine;

    private bool IsBusy
    {
        get
        {
            return isIntroduction ||
                   isFarewell ||
                   isLoreOffer ||
                   isReadingLore;
        }
    }

    private void OnEnable()
    {
        UnlockShop();
        HideChoices();

        if (PlayerPrefs.GetInt(VisitKey, 0) == 0 &&
            firstVisitLines != null &&
            firstVisitLines.Length > 0)
        {
            StartIntroduction();
        }
        else
        {
            Greet();
        }
    }

    private void StartIntroduction()
    {
        isIntroduction = true;
        introductionIndex = 0;

        LockShop();
        ShowLine(firstVisitLines[0]);
    }

    public void AdvanceDialogue()
    {
        if (isTyping)
        {
            StopTyping();

            dialogueText.maxVisibleCharacters =
                int.MaxValue;

            if (isLoreOffer)
                ShowChoices();

            return;
        }

        if (isLoreOffer)
            return;

        if (isReadingLore)
        {
            isReadingLore = false;

            UnlockShop();
            speechBubble.SetActive(false);

            return;
        }

        if (isFarewell)
        {
            FinishFarewell();
            return;
        }

        if (!isIntroduction)
        {
            HideDialogue();
            return;
        }

        introductionIndex++;

        if (introductionIndex >= firstVisitLines.Length)
        {
            FinishIntroduction();
            return;
        }

        ShowLine(firstVisitLines[introductionIndex]);
    }

    private void FinishIntroduction()
    {
        isIntroduction = false;

        PlayerPrefs.SetInt(VisitKey, 1);
        PlayerPrefs.Save();

        UnlockShop();
        speechBubble.SetActive(false);
    }

    // ---------------- LORE ----------------

    public void OfferLore()
    {
        if (IsBusy || loreManager == null)
            return;

        if (!loreManager.HasMoreLore())
        {
            ShowLine(loreSoldOut);
            return;
        }

        LoreManager.LoreEntry entry =
            loreManager.GetNextEntry();

        isLoreOffer = true;

        LockShop();
        HideChoices();

        string offer = loreOffer.Replace(
            "{price}",
            entry.price.ToString()
        );

        ShowLine(offer);
    }

    public void AcceptLore()
    {
        if (!isLoreOffer || isTyping)
            return;

        isLoreOffer = false;
        HideChoices();

        LoreManager.LoreEntry purchased;

        if (loreManager.PurchaseNextEntry(out purchased))
        {
            if (shopCart != null)
                shopCart.RefreshUI();

            isReadingLore = true;

            ShowLine(purchased.content);
        }
        else
        {
            UnlockShop();

            if (insufficientFundsLines != null &&
                insufficientFundsLines.Length > 0)
            {
                InsufficientFunds();
            }
            else
            {
                ShowLine("You don't have enough Mons!");
            }
        }
    }

    public void DeclineLore()
    {
        if (!isLoreOffer)
            return;

        isLoreOffer = false;

        HideChoices();
        UnlockShop();

        ShowLine(loreDeclined);
    }

    private void ShowChoices()
    {
        if (yesButton != null)
            yesButton.SetActive(true);

        if (noButton != null)
            noButton.SetActive(true);
    }

    private void HideChoices()
    {
        if (yesButton != null)
            yesButton.SetActive(false);

        if (noButton != null)
            noButton.SetActive(false);
    }

    // ---------------- FAREWELL ----------------

    public void Farewell()
    {
        if (IsBusy)
            return;

        isFarewell = true;

        LockShop();

        if (farewellLines == null ||
            farewellLines.Length == 0)
        {
            ShowLine("See you next time!");
        }
        else
        {
            ShowLine(
                farewellLines[
                    Random.Range(0, farewellLines.Length)
                ]
            );
        }
    }

    private void FinishFarewell()
    {
        isFarewell = false;

        UnlockShop();
        speechBubble.SetActive(false);

        onFarewellCompleted?.Invoke();
    }

    // ---------------- SHOP LOCKS ----------------

    private void LockShop()
    {
        SetGroupInteraction(merchandiseGroup, false);
        SetGroupInteraction(checkoutGroup, false);
    }

    private void UnlockShop()
    {
        SetGroupInteraction(merchandiseGroup, true);
        SetGroupInteraction(checkoutGroup, true);
    }

    private void SetGroupInteraction(
        CanvasGroup group, bool enabled)
    {
        if (group == null)
            return;

        group.interactable = enabled;
        group.blocksRaycasts = enabled;
    }

    // ---------------- NORMAL DIALOGUE ----------------

    public void Greet()
    {
        Speak(greetings);
    }

    public void ItemAdded()
    {
        Speak(itemAddedLines);
    }

    public void ItemRemoved()
    {
        Speak(itemRemovedLines);
    }

    public void PurchaseCompleted()
    {
        Speak(purchaseLines);
    }

    public void InsufficientFunds()
    {
        Speak(insufficientFundsLines);
    }

    public void CasualTalk()
    {
        if (IsBusy)
            AdvanceDialogue();
        else
            Speak(casualLines);
    }

    private void Speak(string[] lines)
    {
        if (IsBusy)
            return;

        if (lines == null || lines.Length == 0)
            return;

        ShowLine(
            lines[Random.Range(0, lines.Length)]
        );
    }

    private void ShowLine(string line)
    {
        StopTyping();
        HideChoices();

        speechBubble.SetActive(true);
        isTyping = true;

        typingRoutine = StartCoroutine(
            TypeDialogue(line)
        );
    }

    // ---------------- TYPEWRITER ----------------

    private IEnumerator TypeDialogue(string line)
    {
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int characterCount =
            dialogueText.textInfo.characterCount;

        int spokenCharacters = 0;

        for (int i = 0; i < characterCount; i++)
        {
            dialogueText.maxVisibleCharacters = i + 1;

            char character =
                dialogueText.textInfo.characterInfo[i].character;

            if (char.IsWhiteSpace(character))
                continue;

            if (char.IsLetterOrDigit(character))
            {
                spokenCharacters++;

                if ((spokenCharacters - 1) %
                    Mathf.Max(1, soundEveryCharacters) == 0)
                {
                    PlayVoice();
                }
            }

            float delay = characterDelay;

            if (character == '.' ||
                character == '!' ||
                character == '?')
            {
                delay *= 5f;
            }
            else if (character == ',')
            {
                delay *= 3f;
            }

            yield return new WaitForSecondsRealtime(delay);
        }

        isTyping = false;
        typingRoutine = null;

        if (isLoreOffer)
            ShowChoices();
    }

    private void PlayVoice()
    {
        if (audioSource == null || voiceSound == null)
            return;

        audioSource.pitch =
            Random.Range(minPitch, maxPitch);

        audioSource.PlayOneShot(voiceSound);
    }

    private void StopTyping()
    {
        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
            typingRoutine = null;
        }

        isTyping = false;

        if (audioSource != null)
            audioSource.Stop();
    }

    public void HideDialogue()
    {
        if (IsBusy)
            return;

        StopTyping();
        HideChoices();

        speechBubble.SetActive(false);
    }

    private void OnDisable()
    {
        StopTyping();
        HideChoices();

        isIntroduction = false;
        isFarewell = false;
        isLoreOffer = false;
        isReadingLore = false;

        UnlockShop();
    }

    [ContextMenu("Reset First Visit")]
    public void ResetFirstVisit()
    {
        PlayerPrefs.DeleteKey(VisitKey);
        PlayerPrefs.Save();

        Debug.Log("Meowen's introduction reset.");
    }
}
