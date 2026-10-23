using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Scripting;

public class WeaponSoundController : MonoBehaviour
{
    [Header("Аудио Сорсы")]
    [SerializeField] AudioSource fireSound;
    [SerializeField] AudioSource hitSound;
    [SerializeField] AudioSource reloadSound;

    [Header("Тайминги")]
    [SerializeField] float hitDelay = 1.0f;
    [SerializeField] float reloadDelay = 1.0f;

    public event Action OnFire;
    public event Action OnHit;

    bool isReloading;
    public bool IsReloading => isReloading;

    private void Awake()
    {
        OnFire += () => fireSound.Play();
        OnHit += () => hitSound.Play();
    }

    public void Fire()
    {
        if(isReloading) return;

        OnFire?.Invoke();
        StartCoroutine(PlayHit());
    }

    public void Reload()
    {
        if (isReloading) return;
        StartCoroutine(PlayReload());
    }

    IEnumerator PlayHit()
    {
        yield return new WaitForSeconds(hitDelay);
        OnHit?.Invoke();
    }

    IEnumerator PlayReload()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadDelay);   
        reloadSound.Play();
        isReloading = false;
    }

    private void OnDisable()
    {
        isReloading = false;
        StopAllCoroutines();
    }
}
