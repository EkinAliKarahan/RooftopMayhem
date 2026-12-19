using System.Collections.Generic;
using UnityEngine;

// Creates a random weapon at a random free point every few seconds.
public class WeaponSpawner : MonoBehaviour
{
    public WeaponPickup[] weaponPrefabs;    // arena 1 only has the pistol
    public Transform[] spawnPoints;
    public float spawnInterval = 8f;
    public int maxWeapons = 2;

    WeaponPickup[] weapons;     // the weapon currently lying at each point

    void Start()
    {
        weapons = new WeaponPickup[spawnPoints.Length];
        InvokeRepeating(nameof(SpawnWeapon), spawnInterval, spawnInterval);
    }

    void SpawnWeapon()
    {
        List<int> freePoints = new List<int>();
        for (int i = 0; i < weapons.Length; i++)
            if (weapons[i] == null) freePoints.Add(i);

        int weaponCount = weapons.Length - freePoints.Count;
        if (weaponCount >= maxWeapons || freePoints.Count == 0) return;

        int point = freePoints[Random.Range(0, freePoints.Count)];
        WeaponPickup prefab = weaponPrefabs[Random.Range(0, weaponPrefabs.Length)];
        weapons[point] = Instantiate(prefab, spawnPoints[point].position, Quaternion.identity);
    }
}
