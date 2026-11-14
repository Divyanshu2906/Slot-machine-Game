using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    private const int SlotCount = 5;
    private const float WrapThreshold = 2.5f; 

    [Header("Setup")]
    [SerializeField] private Image[] slotImages = new Image[SlotCount]; 
    [SerializeField] private float symbolHeight = 71.3f;   
    [SerializeField] private float symbolPadding = 8f;

    [Header("Animation")]
    [SerializeField] private float spinSpeed = 1800f;     
    [SerializeField] private float settleDuration = 0.45f; 

    private enum ReelState { Idle, Spinning, Stopping, Settling }

    public event Action<Reel> Stopped;

    public bool IsSpinning => state != ReelState.Idle;

    private ReelState state = ReelState.Idle;
    private RectTransform[] slotRects;
    private SymbolRandomizer randomizer;
    private readonly Queue<SymbolData> stopQueue = new Queue<SymbolData>();
    private int lastQueuedSlot = -1;

    public void Initialize(SymbolRandomizer symbolRandomizer)
    {
        randomizer = symbolRandomizer;
        float width = ((RectTransform)transform).rect.width - symbolPadding;
        slotRects = new RectTransform[SlotCount];

        for (int i = 0; i < SlotCount; i++)
        {
            RectTransform rect = slotImages[i].rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, symbolHeight);
            rect.anchoredPosition = new Vector2(0f, (2 - i) * symbolHeight);

            slotImages[i].preserveAspect = true;
            slotImages[i].raycastTarget = false;
            slotImages[i].sprite = randomizer.Next().Sprite;
            slotRects[i] = rect;
        }
    }

    public void StartSpin()
    {
        if (state != ReelState.Idle) return;
        stopQueue.Clear();
        state = ReelState.Spinning;
    }

    public void StopOn(SymbolData top, SymbolData middle, SymbolData bottom)
    {
        if (state != ReelState.Spinning) return;

        stopQueue.Clear();
        stopQueue.Enqueue(bottom);
        stopQueue.Enqueue(middle);
        stopQueue.Enqueue(top);
        state = ReelState.Stopping;
    }

    private void Update()
    {
        if (state != ReelState.Spinning && state != ReelState.Stopping) return;

        float move = spinSpeed * Time.deltaTime;

        for (int i = 0; i < SlotCount; i++)
        {
            Vector2 pos = slotRects[i].anchoredPosition;
            pos.y -= move;

            while (pos.y < -WrapThreshold * symbolHeight)
            {
                pos.y += SlotCount * symbolHeight;
                OnSlotWrapped(i);
            }
            slotRects[i].anchoredPosition = pos;
        }

        if (lastQueuedSlot >= 0)
        {
            int anchorSlot = lastQueuedSlot;
            lastQueuedSlot = -1;
            StartCoroutine(Settle(anchorSlot));
        }
    }

    private void OnSlotWrapped(int slotIndex)
    {
        SymbolData next;

        if (state == ReelState.Stopping && stopQueue.Count > 0)
        {
            next = stopQueue.Dequeue();
            if (stopQueue.Count == 0)
                lastQueuedSlot = slotIndex; 
        }
        else
        {
            next = randomizer.Next();
        }

        slotImages[slotIndex].sprite = next.Sprite;
    }

    private IEnumerator Settle(int anchorSlot)
    {
        state = ReelState.Settling;

        float distance = slotRects[anchorSlot].anchoredPosition.y - symbolHeight;
        float[] startY = new float[SlotCount];
        for (int i = 0; i < SlotCount; i++)
            startY[i] = slotRects[i].anchoredPosition.y;

        float elapsed = 0f;
        while (elapsed < settleDuration)
        {
            elapsed += Time.deltaTime;
            float eased = EaseOutBack(Mathf.Clamp01(elapsed / settleDuration));
            for (int i = 0; i < SlotCount; i++)
                slotRects[i].anchoredPosition = new Vector2(0f, startY[i] - distance * eased);
            yield return null;
        }

        for (int i = 0; i < SlotCount; i++)  
            slotRects[i].anchoredPosition = new Vector2(0f, startY[i] - distance);

        state = ReelState.Idle;
        Stopped?.Invoke(this);
    }

    public IEnumerator PulseMiddleSymbol(float duration, float maxScale = 1.3f)
    {
        RectTransform target = GetMiddleSlot();
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float pulse = Mathf.Abs(Mathf.Sin(elapsed / duration * Mathf.PI * 3f)); 
            target.localScale = Vector3.one * Mathf.Lerp(1f, maxScale, pulse);
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    private RectTransform GetMiddleSlot()
    {
        RectTransform best = slotRects[0];
        foreach (RectTransform rect in slotRects)
            if (Mathf.Abs(rect.anchoredPosition.y) < Mathf.Abs(best.anchoredPosition.y))
                best = rect;
        return best;
    }

    private static float EaseOutBack(float t)
    {
        const float c1 = 1.2f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
}