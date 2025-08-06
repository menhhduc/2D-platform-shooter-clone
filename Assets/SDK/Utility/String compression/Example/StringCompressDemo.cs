using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringCompressDemo : MonoBehaviour
{
    public TextAsset txt1, txt2;

    void Start()
    {
        byte[] compress1 = StringCompression.Compress(txt1.text);
        string txtCompressed1 = Convert.ToBase64String(compress1);

        Debug.Log("Txt1 Bytes: " + compress1.Length + " Text: " + txtCompressed1);

        byte[] compress2 = StringCompression.Compress(txt2.text);
        string txtCompressed2 = Convert.ToBase64String(compress2);

        Debug.Log("Txt2 Bytes: " + compress2.Length + " Text: " + txtCompressed2);


        string decompress1 = StringCompression.DeCompress(compress1);
        string decompress2 = StringCompression.DeCompress(compress2);

        Debug.Log("Compare txt1 vs decompress1 " + (string.CompareOrdinal(txt1.text, decompress1))); // 0 is equal
        Debug.Log("Compare txt2 vs decompress2 " + (string.CompareOrdinal(txt2.text, decompress2))); // 0 is equal
    }
}