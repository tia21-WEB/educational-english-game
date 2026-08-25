using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class gameplay : MonoBehaviour
{
    public Sprite[] soal; 
    public string[] jawaban;  
    public Image image_soal;    
    public Text text_skor;
    public InputField input_jawaban;
    public GameObject feed_benar, feed_salah, selesai, bank_soal;
    int urutan_soal = -1, skor = 0;

    void Start()
    {
        tampil_soal();
    }

    void tampil_soal()
    {
        urutan_soal++;
        if (urutan_soal < soal.Length)
        {
            image_soal.sprite = soal[urutan_soal]; 
        }
        else
        {
            selesai.SetActive(true);
            bank_soal.SetActive(false);
        }
    }

    public void jawab()
{
    if (urutan_soal < soal.Length) // Tetap periksa apakah soal masih ada
    {
        // Cek apakah jawaban benar
        if (input_jawaban.text == jawaban[urutan_soal])
        {
            feed_benar.SetActive(false);
            feed_benar.SetActive(true);
            feed_salah.SetActive(false);
            skor += 20; // Tambah skor untuk jawaban yang benar
        }
        else
        {
            feed_benar.SetActive(false);
            feed_salah.SetActive(false);
            feed_salah.SetActive(true);
        }

        // Kosongkan input field setelah menjawab
        input_jawaban.text = "";

        // Tampilkan soal berikutnya jika ada
        tampil_soal();
    }

    // Jika sudah selesai menjawab semua soal, tampilkan layar selesai
    if (urutan_soal >= soal.Length)
    {
        selesai.SetActive(true);
        bank_soal.SetActive(false);
    }
}


    // Update is called once per frame
    void Update()
    {
        text_skor.text = skor.ToString();
    }
}
