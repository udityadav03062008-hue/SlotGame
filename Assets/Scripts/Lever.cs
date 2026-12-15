using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Two-frame lever animation using the supplied sprites.</summary>
public class Lever : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Sprite up, down;
    [SerializeField] private float holdTime = 0.3f;

    public IEnumerator Pull()
    {
        image.sprite = down;
        yield return new WaitForSeconds(holdTime);
        image.sprite = up;
    }
}
