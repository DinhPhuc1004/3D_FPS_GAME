using UnityEngine;

public class ShotgunRaycaster : MonoBehaviour
{
    public Transform firePoint;               
    public int pelletCount = 12;              
    public float baseSpreadAngle = 10f;
    public float aimedSpreadAngle = 6f;           
    public float range = 50f;                
    public LayerMask hitMask;                 
    public GameObject hitEffectPrefab;      
    public float fireRate=1f;
    private float nextFireTime = 0f;
    private bool isAiming = false;
    void Update()
    {
         if (GameManager.instance.isGameOver) return;
         isAiming = Input.GetButton("Fire2");
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;   
            ShootShotgun();
        }
    }

    void ShootShotgun()
    {
        float spread = isAiming ? aimedSpreadAngle : baseSpreadAngle;

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 direction = GetSpreadDirection(spread);
            Vector3 endPoint = firePoint.position + direction * range;

            if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, range, hitMask))
            {
                endPoint = hit.point;
                 EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                     enemy.TakeDamage(5);                      
    }
                if (hitEffectPrefab != null)
                {
                    GameObject impact = Instantiate(hitEffectPrefab, hit.point, Quaternion.identity);
                    Destroy(impact, 1f);
                }

                Debug.Log("Hit: " + hit.collider.name);
            }

            DrawShotLine(firePoint.position, endPoint);
        }
    }

    Vector3 GetSpreadDirection(float spreadAngle)
    {
        float angle = Random.Range(0f, spreadAngle);
        float azimuth = Random.Range(0f, 360f);
        Quaternion rotation = Quaternion.AngleAxis(angle, Quaternion.AngleAxis(azimuth, firePoint.forward) * Vector3.up);
        return rotation * firePoint.forward;
    }

    void DrawShotLine(Vector3 start, Vector3 end)
    {
        GameObject lineObj = new GameObject("ShotLine");
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();

        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        lr.startWidth = 0.02f;
        lr.endWidth = 0.02f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lr.endColor = Color.red;

        Destroy(lineObj, 0.1f);
    }
}
