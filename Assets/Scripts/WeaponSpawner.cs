using System.Collections.Generic;
using UnityEngine;

// Birkaç saniyede bir, boş bir noktada rastgele bir silah çıkarıyor.
public class WeaponSpawner : MonoBehaviour
{
    public WeaponPickup[] weaponPrefabs;   // 1. arenada sadece tabanca var
    public Transform[] spawnPoints;
    public float spawnInterval = 8f;
    public int maxWeapons = 2;

    WeaponPickup[] weapons;   // her noktada şu an duran silah

    // Oyun başlayınca her 8 saniyede bir SpawnWeapon'ı çalıştıracak şekilde ayarlıyor
    void Start()
    {
        weapons = new WeaponPickup[spawnPoints.Length];
        InvokeRepeating(nameof(SpawnWeapon), spawnInterval, spawnInterval);
    }

    // Yeni silah çıkaran kısım
    void SpawnWeapon()
    {
        // Önce üzerinde silah olmayan noktaları buluyor
        List<int> freePoints = new List<int>();
        for (int i = 0; i < weapons.Length; i++)
            if (weapons[i] == null) freePoints.Add(i);

        // Yerde zaten 2 silah varsa yenisini çıkarmıyor
        int weaponCount = weapons.Length - freePoints.Count;
        if (weaponCount >= maxWeapons || freePoints.Count == 0) return;

        // Boş noktalardan birini ve silahlardan birini rastgele seçip oluşturuyor
        int point = freePoints[Random.Range(0, freePoints.Count)];
        WeaponPickup prefab = weaponPrefabs[Random.Range(0, weaponPrefabs.Length)];
        weapons[point] = Instantiate(prefab, spawnPoints[point].position, Quaternion.identity);
    }
}
