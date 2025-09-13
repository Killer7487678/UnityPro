using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class portalButtonHandler : MonoBehaviour, IClickable
{
    [SerializeField] private GameObject _obgectToActivate;
    public void OnClick()
    {
        _obgectToActivate.SetActive(true);
    }
}
