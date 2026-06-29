using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class music_script_gameplay : MonoBehaviour
{
    public AudioClip[] songs;
    public AudioSource player;
    public int current = 0;
    public float til_next = 0;
    void Start()
    {
        if(!player) player = GetComponent<AudioSource>();

        shuffle();

        current = 0;
        til_next = UnityEngine.Random.Range(0, 180);
    }

    // Update is called once per frame
    void Update()
    {
        player.volume = 0.75f * AAA.music_vol;

        if (!player.isPlaying)
        {
            til_next -= Time.deltaTime;

            if(til_next <= 0)
            {
                til_next = UnityEngine.Random.Range(-45, 140);
                current++;
                if(current>=songs.Length) current = 0;
                player.clip = songs[current];
                player.Play();
            }
        }

        if (AAA.GAMEOVER)
        {
            Destroy(gameObject);
        }
    }

    public void shuffle()
    {
        AudioClip[] temp = new AudioClip[songs.Length];
        songs.CopyTo(temp, 0);
        songs = new AudioClip[temp.Length];

        for(int i = 0; i < temp.Length; i++)
        {
            int newpos = UnityEngine.Random.Range(0, songs.Length);
            while(songs[newpos] !=null) newpos = UnityEngine.Random.Range(0, songs.Length);

            songs[newpos] = temp[i];
        }
    }
}
