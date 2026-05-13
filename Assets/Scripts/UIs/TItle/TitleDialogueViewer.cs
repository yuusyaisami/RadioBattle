using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Sirenix.Utilities;
using Unity.VisualScripting;
using DG.Tweening;

public class TitleDialogueViewer : MonoBehaviour
{
    public AdvanceTextTypewriter dialogueText;
    public Image dialogueBackground;
    private string currentDialogue;
    private Tween dialogueImageTween;
    private RectTransform rectTransform;

    public SpriteAnimation makiAnim;
    public AnimationData talkAnimation;
    public AnimationData idleAnimation;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        dialogueText.SetTextInAction(" ", null, null);
        dialogueBackground.color = new Color(0, 0, 0, 0f);

        makiAnim.PlayAnimationDirect(idleAnimation);
    }

    public void ShowDialogue(string text)
    {
        if (text != currentDialogue)
        {
            currentDialogue = text;

            if (text == "" || text == null)
            {
                dialogueText.SetTextInAction(" ", null, null);
                if (dialogueImageTween != null) dialogueImageTween.Kill();
                dialogueImageTween = dialogueBackground.DOFade(0f, 0.5f);
                makiAnim.PlayAnimationDirect(idleAnimation);
            }
            else
            {
                makiAnim.PlayAnimationDirect(talkAnimation);
                dialogueText.SetTextInAction(" ", null, null);
                StartCoroutine(Easing.DelayFrameAction(1, () =>
                {
                    dialogueText.SetTextInAction(text, () => { makiAnim.PlayAnimationDirect(idleAnimation); }, () => { SoundManager.Instance.PlayVoice(EntityType.Sae); });
                    if (dialogueImageTween != null) dialogueImageTween.Kill();
                    dialogueImageTween = dialogueBackground.DOFade(0.7f, 0.5f);
                }));
            }
        }
    }
}
