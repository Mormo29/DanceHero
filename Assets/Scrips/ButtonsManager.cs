using UnityEngine;
using System.Collections;
public class ButtonsManager : MonoBehaviour
{
    [SerializeField]
    private Animator[] songButtons;
    [SerializeField]
    private Animator closeButton;
    [SerializeField]
    private float timeBetweenButtons = 0.1f;
    [SerializeField]
    private string showAnimationName = "Show";
    [SerializeField]
    private string hideAnimationName = "Hide";

    public void ShowSongButton()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateButtons(hideAnimationName));
    }
    public void HideSongButtons()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateButtons(hideAnimationName));
    }
    private IEnumerator AnimateButtons(string animationName)
    {
        foreach (Animator button in songButtons)
        {
            button.Play(animationName);
            yield return new WaitForSeconds(timeBetweenButtons);
        }
    }
    public void ShowCloseButton()
    {
        closeButton.Play(showAnimationName);
    }
    public void HideCloseButton()
    {
        closeButton.Play(hideAnimationName);
    }
}

