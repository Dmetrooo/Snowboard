using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class CrashDetector : MonoBehaviour
{
    [SerializeField] float RestartScene = 0.3f;
    [SerializeField] ParticleSystem crashEffect;
    [SerializeField] AudioClip crashSFX;
    bool crash = false;
  void OnTriggerEnter2D(Collider2D other) 
{
    if(other.tag == "Ground" && !crash)
    crash = true;
    FindObjectOfType<Rotate>().DisableControls();
    Debug.Log("fuck");
    crashEffect.Play();
    GetComponent<AudioSource>().PlayOneShot(crashSFX);
    Invoke ("ReloadScene1",RestartScene);
    
}
void ReloadScene1()
{
    SceneManager.LoadScene(0);
}
}
