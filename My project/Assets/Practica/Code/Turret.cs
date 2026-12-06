using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Turret : MonoBehaviour
{
    [Header("Laser")]
    public LineRenderer m_Laser;
    public float m_MaxDistance = 30.0f;
    public LayerMask m_LaserLeyerMask;

    [Header("Turret")]
    public float m_AngleToFall = 30.0f;
    public float m_MinImpactSpeed = 3.0f;

    Rigidbody m_Rigidbody;
    bool m_IsDisabled = false;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (m_IsDisabled)
            return;

        bool l_IsGrabbed = m_Rigidbody.isKinematic;

        bool l_Fallen =
            !l_IsGrabbed &&
            Vector3.Dot(transform.up, Vector3.up) <
            Mathf.Cos(m_AngleToFall * Mathf.Deg2Rad);

        if (l_Fallen)
        {
            DisableTurret();
            return;
        }

        UpdateLaser();
    }

    void UpdateLaser()
    {
        m_Laser.gameObject.SetActive(true);

        Vector3 l_Position =
            Vector3.forward * m_MaxDistance;

        Ray l_Ray = new Ray(
            m_Laser.transform.position,
            m_Laser.transform.forward
        );

        if (Physics.Raycast(
            l_Ray,
            out RaycastHit l_RaycastHit,
            m_MaxDistance,
            m_LaserLeyerMask.value,
            QueryTriggerInteraction.Ignore))
        {
            l_Position =
                Vector3.forward * l_RaycastHit.distance;

            FPSController l_Player =
                l_RaycastHit.collider
                    .GetComponentInParent<FPSController>();

            if (l_RaycastHit.collider.CompareTag("Player")
                && l_Player != null)
            {
                l_Player.Kill();
            }
            else
            {
                Turret l_OtherTurret =
                    l_RaycastHit.collider
                        .GetComponentInParent<Turret>();

                if (l_OtherTurret != null &&
                    l_OtherTurret != this)
                {
                    l_OtherTurret.Kill();
                }

                RefractionCube l_RefractionCube =
                    l_RaycastHit.collider
                        .GetComponentInParent<RefractionCube>();

                if (l_RefractionCube != null)
                {
                    l_RefractionCube.Refract();
                }
            }
        }

        m_Laser.SetPosition(1, l_Position);
    }

    private void OnCollisionEnter(Collision _Collision)
    {
        if (m_IsDisabled || m_Rigidbody.isKinematic)
            return;

        CompanionCube l_Cube =
            _Collision.collider
                .GetComponentInParent<CompanionCube>();

        Turret l_Turret =
            _Collision.collider
                .GetComponentInParent<Turret>();

        bool l_ValidObject =
            l_Cube != null ||
            (l_Turret != null && l_Turret != this);

        if (l_ValidObject &&
            _Collision.relativeVelocity.magnitude >=
            m_MinImpactSpeed)
        {
            DisableTurret();
        }
    }

    public void DisableTurret()
    {
        if (m_IsDisabled)
            return;

        m_IsDisabled = true;
        m_Laser.gameObject.SetActive(false);
    }

    public void Kill()
    {
        if(m_Rigidbody.isKinematic)
            return;

        DisableTurret();
        Destroy(gameObject);
    }
}