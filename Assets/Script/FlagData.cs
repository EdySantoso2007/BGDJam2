using UnityEngine;

// Ini biar kita bisa bikin file datanya lewat klik kanan
[CreateAssetMenu(fileName = "NewFlagData", menuName = "Flag Game/Flag Data")]
public class FlagData : ScriptableObject
{
    public string countryName;   // Jawaban benar (misal: "Indonesia")
    public Sprite flagSprite;    // Aset gambar asli (kosongin dulu)
    //public Color placeholderColor = Color.white; // Buat ngetes sekarang
    public string region;       // Harus sama persis: "Asia" atau "Eropa"
}