using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class UIAnimationEvents : MonoBehaviour
{
    public Button startButton;
    public Image popupPanel;
    public Slider slider;
    
    private RectTransform startButtonRectTransform;
    private RectTransform popupPanelRectTransform;
    private RectTransform sliderRectTransform;
    
    private Animator sliderAnimator;
    

    private void Awake()
    {
        DOTween.Init();
        
        startButtonRectTransform = startButton.GetComponent<RectTransform>();
        popupPanelRectTransform = popupPanel.GetComponent<RectTransform>();
        sliderRectTransform = slider.GetComponent<RectTransform>();
        
        sliderAnimator = slider.GetComponent<Animator>();
    }
    
    public void StartButtonAnimation()
    {
        startButtonRectTransform.DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.5f, 1, 0f)
            .OnComplete(() => startButtonRectTransform.DOScale(new Vector3(0, 0, 0), 0.5f)
                .OnComplete(() => sliderRectTransform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.5f)
                    .OnComplete(() => StartUILoading() )));
    }
    
    private void StartUILoading()
    {
        startButton.gameObject.SetActive(false);
        sliderAnimator.SetBool("StartLoading", true);
        StartCoroutine(ActivePanel());
    }

    private IEnumerator ActivePanel()
    {
        while (slider.value > 1f)
        {
            yield return null;
        }
        sliderRectTransform.DOMoveX(sliderRectTransform.rect.width, 0.5f)
            .OnComplete(() => popupPanelRectTransform.DOScale(new Vector3(1, 1, 1), 1f));
        ;
        
    }
    
}
