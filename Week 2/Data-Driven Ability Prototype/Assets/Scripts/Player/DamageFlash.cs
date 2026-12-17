using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DamageFlash : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float flashDuration = 0.12f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damagedSound;
    [SerializeField] [Range(0f, 1f)] private float damagedVolume = 1f;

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

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void Flash()
    {
        PlayDamagedSound();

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

    private void PlayDamagedSound()
    {
        if (audioSource == null || damagedSound == null)
        {
            return;
        }
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(damagedSound, damagedVolume);
    }

    private IEnumerator FlashRoutine()
    {
        _meshRenderer.material = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        _meshRenderer.material = _originalMaterial;
        _flashCoroutine = null;
    }
}