using System.Collections;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashDuration = 0.12f;

    private MeshRenderer _meshRenderer;
    private Material _originalMaterial;
    private Coroutine _flashCoroutine;

    private void Awake()
    {
        _meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (_meshRenderer != null)
        {
            _originalMaterial = _meshRenderer.sharedMaterial;
        }
    }

    public void Flash()
    {
        if (_meshRenderer == null || flashMaterial == null)
        {
            return;
        }

        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
        }

        _flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        _meshRenderer.material = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        _meshRenderer.material = _originalMaterial;
        _flashCoroutine = null;
    }
}