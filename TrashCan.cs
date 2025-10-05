using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCan : MonoBehaviour
{
    public ParticleSystem hitParticle;
    public Score score;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("ThrownTrash"))
        {
            hitParticle.Play();
            GetComponent<AudioSource>().volume = PlayerPrefs.GetFloat("Volume", 0.5f);
            GetComponent<AudioSource>().Play();
            score.SetJump(transform.position, other.GetComponent<ScoreCalc>().getDistance());
            GameManager.instance.UpdateScore(other.GetComponent<ScoreCalc>().getDistance());
            Destroy(other.gameObject);
        }
    }
}
