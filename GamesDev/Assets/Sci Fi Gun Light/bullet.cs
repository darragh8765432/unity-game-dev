using UnityEngine;

public class bullet : MonoBehaviour
{
    //bullet
    public GameObject bullet;

    //bullet force 
    pblic float o, upwardforce;

    //gun stats 
    pblic float timebetweenshooting, spread, reloadtime, timebetweenshots;
    public int magazinesize, bulletspertap;
    pblic bool allowbuttonhold;

    int bullestsleft, bullestsshot;

    //bolls
    bool shooting readytoshoot, reloading;

    //refrence
    public camera fpsCam;
    public Trandform attackpoint;

    //graphics
    public GameObject muzzleflash;
    public text meshproUGUI ammunitiondisplay;

    
    //bug fixing 
    public bool allowinvoke =true;

    private void awake()
    {
        //make sure magazine is full
        bulletsleft = magazinesize;
        readytoshoot = true;

    }

    private void update()
    {
        myinput();
    }

    private void myinput()
    {
        //check if allowed to hold down button and take corresponding input 
        if (allowbuttionhold) shooting = input.getkey(keycode.mouse0);
        else shooting = input.getkeydown(keycode.mouse0);

        //reload
        if (input.getkeydown(keycode.r) && bulletsleft < magazinesize && !reloading) reload();
        //reload automatically when trying to shoot without bullets
        if (readytoshoot && shooting && !reloading && bullestsleft <= 0) reload();

        //shooting
        if (readytoshoot && shooting && !reloading && bullestsleft > 0)
        {
            //set bullest shot to 0 
            bullestsshot = 0;

            shot();
        }

    }

    private void shoot()
    {
        readytoshoot = false;

        //find the exact hit position using raycast 
        ray ray = fpsCam.viewportpointtoray(new vector3(0.5f, 0.5f, 0))
        raycast hit;

        //check if ray hits something 
        vector3 targetpoint;
        if (physics.raycast(ray, out hit))
            targetpoint = hit.point;
        else
            targetpoint = ray.getpoint(75);
        
        //calculate direction from attackpoint to targetpoint
        vector3 directionwithoutspread = targetpoint - attackpoint.position;

        //calculate spread
        float X = random.range(-spread, spread)
        float Y = random.range(-spread, spread)

        //calculate new direction with spread 
        vector3 directionwithoutspread = directionwithoutspread + new vector3(X, Y, 0)

        //instantiate bullet 
        GameObject currentbullet = instantiate(bullet, attackpoint.position, quaternion.identity);

        //rotate bullet to shoot direction 
        currentbullet.Trandform.forward = directionwithoutspread.normalized;

        //add forces to bullet 
        currentbullet.getcomponent<rigidboy>().addforce(directionwithoutspread.normalized * shootforce, forceMode.Impulse);
         currentbullet.getcomponent<rigidboy>().addforce(fpscam.transform.up * upwardforce, forceMode.Impulse);



        bullestsleft--;
        bullestsshot++;

        //invoke resetshot function (if not already invoked)
        if (allowinvoke)
        {
            invoke("resetshot", timebetweenshots);
            allowinvoke = false;
        }

        //if more than one bullets per tap make sure to repeat shoot function
        if (bullestsshot < bulletspertap && bullestsleft > 0)
        {
            invoke("shoot", timebetweenshots);
        }
    }

    private void resetshot()
    {
        //allow shooting and invoking again
        readytoshoot = true;
        allowinvoke = true;
    }

    private void reload()
    {
        reloading = true;
        invoke("reloadfinished", reloadtime);
    }

    private void reloadfinished()
    {
        //fill magazine 
        bullestsleft = magazinesize;
        reloading = false;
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
