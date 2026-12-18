using Unity.U2D.Physics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class checkcollisionwall : MonoBehaviour
{
    public string walltouching;
    Rigidbody2D body;
    Rigidbody2D body2;


    Camera cam;
    camerazoom livecam;
    public int playertouched = 0;

    [SerializeField] HealthComponent dmgsrc;
    HealthComponent dmgsrc2;
    [SerializeField] GameObject camera;

    [SerializeField] GameObject otherplayer;

    //= GetComponent<Rigidbody2D>(); 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = camera.GetComponent<Camera>();
        livecam = camera.GetComponent<camerazoom>();
        dmgsrc2 = otherplayer.GetComponent<HealthComponent>();
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body2 = otherplayer.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        playertouched--;
        Vector3 parentPosition = transform.position;
        Collider2D hit = Physics2D.OverlapBox(
        parentPosition + new Vector3(-0.8f, 0, 0),  // Center of the box
        new Vector2(0.5f, 0.8f), // Width and height
        0f                   // Rotation angle
        );
        walltouching = "";
        if (hit != null)
        {
            if (hit.gameObject.layer == 3)
            {
                walltouching = "left";
            }
        }

        Collider2D hit2 = Physics2D.OverlapBox(
        parentPosition + new Vector3(0.8f, 0, 0),  // Center of the box
        new Vector2(0.5f, 0.8f), // Width and height
        0f                   // Rotation angle
        );

        if (hit2 != null)
        {
            if (hit2.gameObject.layer == 3)
            {
                if (walltouching != "left" && walltouching != "both")
                {
                    walltouching = "right";
                }
                else
                {
                    walltouching = "both";
                }
            }


        }

        var layerIdx = LayerMask.NameToLayer("player");
        if (layerIdx == gameObject.layer)
        {
            layerIdx = LayerMask.NameToLayer("player2");
        }
        Collider2D hitplr = Physics2D.OverlapBox(
            parentPosition + new Vector3(0, 0, 0),  // Center of the box
            new Vector2(1.3f, 1.3f), // Width and height
            0f,                   // Rotation angle
            1 << layerIdx
            );
        if (hitplr != null)
        {
            if (playertouched <= 0)
            {
                playertouched = 5;
                var damagetoother = (int)Mathf.Round(Mathf.Pow(body2.linearVelocity.magnitude,1.2f))*2;
                var damagetoself = (int)Mathf.Round(Mathf.Pow(body2.linearVelocity.magnitude,1.2f))*2;
                if (damagetoother > 30 || damagetoself > 30)
                {
                    if (damagetoother > damagetoself)
                    {
                        damagetoself = (int)((float)damagetoself * 0.3f);
                    }
                    else
                    {
                        damagetoother = (int)((float)damagetoself * 0.3f);
                    }
                    livecam.Shake(0.1f, 0.2f);
                    if (damagetoother > 100)
                    {
                         livecam.Stop(0.4f);
                    }
                    dmgsrc.TakeDamage(damagetoself);
                    dmgsrc2.TakeDamage(damagetoother);
                }
            }
        }
    }
}
