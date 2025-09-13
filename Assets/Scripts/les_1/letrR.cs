using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class letrR : MonoBehaviour, IClickable
{
    private MeshRenderer _MeshRenderer;
    private Material _Material;

    private void Awake()
    {
        _MeshRenderer = GetComponent<MeshRenderer>();
        _Material = _MeshRenderer.material;
    }

    public void OnClick()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_Material.DOColor(Color.red, 2.0f));
        sequence.AppendInterval(2.0f);
        sequence.Append(_Material.DOColor(Color.white, 2.0f));
        sequence.Play();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
