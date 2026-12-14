using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DG.Tweening;
using Core.Character;
public class triggerPlayer : MonoBehaviour
{
    [SerializeField] private Animator fadeImage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.GetComponent<PlayerController>())
        {
            fadeImage.Play("FadeIn");
        }
     
    }

}
