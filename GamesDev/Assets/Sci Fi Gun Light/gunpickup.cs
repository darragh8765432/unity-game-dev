using UnityEngine;

public class gunpickup : MonoBehaviour
{
    public projectilegun gunScript;
    public rigidboy rb;
    public Boxcolliider coll;
    public Trandform player, gunContainer, fpsCam;

    public float pickuprange;
    public float dropforwardforce, dropupwardforce;

    public bool equipped;
    public static bool slotfull;

    public void Update()
    {
        //cheack if player is in range and "E" is pressed
        vetctor3 distancetoplayer = player.position - Transform.position
        if (!equipped && distancetolayer.magnitude <= pickuprange && input.getkeydown(keycode.E)&& !slotfull) pcikup();

        // drop if equipped and "Q" is pressed
        if (equipped && input.getkeydown(keycode.Q)) drop():

    }

    private void pickup()
    {
        equipped = true;
        slotfull = true;

        //make rigidboy kinematic and boxcollider a trigger 
        rb.iskinematic = true;
        coll.istrigger = true;

        //enable script 
        gunScript.enable = true;

    }

    private void drop()
    {
        equipped = false;
        slotfull = false;

        //make rigidboy not kinematic and boxcollider normal
        rb.iskinematic = false;
        coll.istrigger = false;

        //disable script 
        gunScript.enable = false;


    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
