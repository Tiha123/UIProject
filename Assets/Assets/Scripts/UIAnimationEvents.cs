using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class UIAnimationEvents : MonoBehaviour
{
    public Button startButton;
    public Image popupPanel;
    public Slider slider;
    
    public List<Image> icons;
    
    private RectTransform startButtonRectTransform;
    private RectTransform popupPanelRectTransform;
    private RectTransform sliderRectTransform;
    
    private Animator sliderAnimator;

    private Sequence sliderFadeInSequence;
    private Sequence sliderFadeOutSequence;
    
    private CanvasGroup silderCanvasGroup;
    
    public ParticleSystem sliderCompleteParticle;
    public List<ParticleSystem> iconParticles;
    

    private void Awake()
    {
        DOTween.Init();
        sliderFadeInSequence = DOTween.Sequence();
        sliderFadeOutSequence = DOTween.Sequence();
        
        startButtonRectTransform = startButton.GetComponent<RectTransform>();
        popupPanelRectTransform = popupPanel.GetComponent<RectTransform>();
        sliderRectTransform = slider.GetComponent<RectTransform>();
        
        sliderAnimator = slider.GetComponent<Animator>();
        silderCanvasGroup = slider.GetComponent<CanvasGroup>();
    }
    
    public void StartButtonAnimation()
    {
        startButtonRectTransform.DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.5f, 1, 0f)
            .OnComplete(() => startButtonRectTransform.DOScale(new Vector3(0, 0, 0), 0.5f)
                .OnComplete(() => StartCoroutine(SliderFadeIn())));
    }

    private IEnumerator SliderFadeIn()
    {
        sliderFadeInSequence.Append(sliderRectTransform.DOLocalMoveY(0f, 1f));
        sliderFadeInSequence.Join(silderCanvasGroup.DOFade(1f, 1f));
        yield return sliderFadeInSequence.WaitForCompletion();
        StartUILoading();
    }
    
    private void StartUILoading()
    {
        startButton.gameObject.SetActive(false);
        sliderAnimator.SetBool("StartLoading", true);
        StartCoroutine(ActivePanel());
    }

    private IEnumerator ActivePanel()
    {
        yield return new WaitUntil(() => slider.value >= 1f);
        sliderCompleteParticle.Play();
        yield return new WaitUntil(()=>sliderCompleteParticle.isStopped);
        sliderFadeOutSequence.Append(sliderRectTransform.DOLocalMoveY(-40f, 1f));
        sliderFadeOutSequence.Join(silderCanvasGroup.DOFade(0f, 1f));
        yield return sliderFadeOutSequence.WaitForCompletion();

        popupPanelRectTransform.DOLocalMoveX(0f,2f).SetEase(Ease.OutBack)
            .OnComplete(() => StartCoroutine(IconArrival()));

    }

    private IEnumerator IconArrival()
    {
        
        RectTransform iconRect;
        for (int i = 0; i < icons.Count; i++)
        {
            iconParticles[i].Play();
            iconRect = icons[i].GetComponent<RectTransform>();
            iconRect.DOScale(new Vector3(1f,1f,1f), 0.4f)
                .OnComplete(()=>iconRect.DOPunchScale(new Vector3(0.2f,0.2f,0.2f), 0.1f));
            yield return new WaitUntil(()=>iconParticles[i].isStopped);
        }
    }
    
}
