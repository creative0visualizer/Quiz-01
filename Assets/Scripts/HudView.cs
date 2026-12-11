using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    static HudView instance;

    [Header("Top bar")]
    [SerializeField] Text timerText;
    [SerializeField] Text scoreText;
    [SerializeField] Image paintChip;
    [SerializeField] Text paintLabel;
    [SerializeField] CanvasGroup hint;

    [Header("End popup")]
    [SerializeField] GameObject popup;
    [SerializeField] RectTransform card;
    [SerializeField] Image cardBg;
    [SerializeField] Text titleText;
    [SerializeField] Text detailText;
    [SerializeField] Button runAgainButton;

    [Header("Floating text")]
    [SerializeField] Font floaterFont;

    RectTransform canvasRect;
    int lastSecond = -1;

    void Awake()
    {
        instance = this;
        canvasRect = GetComponent<RectTransform>();
        popup.SetActive(false);
    }

    void Start()
    {
        var gm = GameManager.Instance;
        gm.ScoreChanged += OnScore;
        gm.RoundEnded += OnRoundEnded;
        if (PlayerBox.Current != null) PlayerBox.Current.PaintChanged += OnPaint;

        runAgainButton.onClick.AddListener(() => gm.RunAgain());

        OnScore(0);
        OnPaint(Paint.None);
        StartCoroutine(FadeHint());
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ScoreChanged -= OnScore;
            GameManager.Instance.RoundEnded -= OnRoundEnded;
        }
        if (PlayerBox.Current != null) PlayerBox.Current.PaintChanged -= OnPaint;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        int sec = Mathf.CeilToInt(gm.TimeLeft);
        if (sec != lastSecond)
        {
            lastSecond = sec;
            timerText.text = sec.ToString();
            if (sec <= 10 && !gm.IsOver)
            {
                timerText.color = new Color(1f, 0.35f, 0.35f);
                StartCoroutine(Punch(timerText.rectTransform, 1.35f));
            }
        }
    }

    void OnScore(int score)
    {
        scoreText.text = score.ToString();
        if (score > 0) StartCoroutine(Punch(scoreText.rectTransform, 1.3f));
    }

    void OnPaint(Paint p)
    {
        paintChip.color = PaintColors.Get(p);
        paintLabel.text = PaintColors.Name(p);
        StartCoroutine(Punch(paintChip.rectTransform, 1.25f));
    }

    void OnRoundEnded(bool won)
    {
        if (won)
        {
            titleText.text = "You Did It!";
            detailText.text = "Score: " + GameManager.Instance.Score + "\n(time bonus +" + GameManager.Instance.TimeBonus + ")";
            cardBg.color = new Color32(255, 246, 214, 255);
        }
        else
        {
            titleText.text = "Time's Up!";
            detailText.text = "So close! You got " + GameManager.Instance.Score + " points.\nWanna try again?";
            cardBg.color = new Color32(255, 228, 232, 255);
        }
        StartCoroutine(ShowPopup());
    }

    IEnumerator ShowPopup()
    {
        yield return new WaitForSeconds(0.6f);
        popup.SetActive(true);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 3f;
            // overshoot a little, feels bouncier
            float s = 1f + Mathf.Sin(t * Mathf.PI) * 0.12f;
            card.localScale = Vector3.one * Mathf.Min(t, 1f) * s;
            yield return null;
        }
        card.localScale = Vector3.one;
    }

    IEnumerator FadeHint()
    {
        if (hint == null) yield break;
        yield return new WaitForSeconds(5f);
        while (hint.alpha > 0f)
        {
            hint.alpha -= Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator Punch(RectTransform rt, float amount)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 5f;
            rt.localScale = Vector3.one * Mathf.Lerp(amount, 1f, t);
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    public static void Floater(Vector3 worldPos, string msg, Color color)
    {
        if (instance == null || Camera.main == null) return;
        instance.StartCoroutine(instance.FloatUp(worldPos + Vector3.up * 1.2f, msg, color));
    }

    IEnumerator FloatUp(Vector3 worldPos, string msg, Color color)
    {
        var go = new GameObject("floater", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        var txt = go.AddComponent<Text>();
        txt.font = floaterFont;
        txt.fontSize = 44;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.text = msg;
        txt.color = color;
        txt.raycastTarget = false;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0.1f, 0.15f, 0.25f, 0.9f);
        outline.effectDistance = new Vector2(3f, -3f);

        var rt = (RectTransform)go.transform;
        float life = 0f;
        while (life < 1f)
        {
            life += Time.deltaTime * 1.1f;
            Vector2 screen = Camera.main.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out Vector2 local);
            rt.anchoredPosition = local + Vector2.up * (life * 90f);
            rt.localScale = Vector3.one * (life < 0.15f ? life / 0.15f : 1f);
            Color c = txt.color;
            c.a = life > 0.6f ? 1f - (life - 0.6f) / 0.4f : 1f;
            txt.color = c;
            yield return null;
        }
        Destroy(go);
    }
}
