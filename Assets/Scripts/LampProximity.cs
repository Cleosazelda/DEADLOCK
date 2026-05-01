using UnityEngine;

public class LampProximity : MonoBehaviour
{
    [Header("Referensi")]
    public Light myLight;
    private Transform playerTransform;
    private DayNightManager dayNightManager;

    [Header("Pengaturan Jarak")]
    public float jarakMerah = 2f; 
    public float jarakPutih = 7f; 

    void Start()
    {
        if (myLight == null) myLight = GetComponent<Light>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        // Mencari manager di scene
        dayNightManager = Object.FindFirstObjectByType<DayNightManager>();
    }

    void Update()
    {
        if (playerTransform != null && myLight != null && dayNightManager != null)
        {
            // Jika di manager isDay adalah TRUE, maka matikan lampu dan berhenti
            if (dayNightManager.isDay)
            {
                if (myLight.enabled) myLight.enabled = false;
                return; 
            }

            // JIKA MALAM (isDay = false), jalankan logika ini:
            if (!myLight.enabled) myLight.enabled = true;

            Vector3 posLampu = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 posPlayer = new Vector3(playerTransform.position.x, 0, playerTransform.position.z);
            float distance = Vector3.Distance(posLampu, posPlayer);

            float t = Mathf.InverseLerp(jarakMerah, jarakPutih, distance);
            myLight.color = Color.Lerp(Color.red, Color.white, t);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, jarakMerah);
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, jarakPutih);
    }
}