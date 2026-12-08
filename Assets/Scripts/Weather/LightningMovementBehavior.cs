
using System;
using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;
using Assets.Scripts;



public class LightningMovementBehavior : WeatherMovementBehavior
{

    public Collider2D collider_2D;

    public SpriteRenderer spriteRenderer;

    public override void Start()
    {
        //keep the hitbox off while the strike is dim.
        collider_2D = GetComponent<Collider2D>();
        collider_2D.enabled = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        Color tempColor = spriteRenderer.color;
        tempColor.a = .2f;
        spriteRenderer.color = tempColor;


    }

    public override void MakeWeatherMove(float weatherActionLeftSpeed, float weatherActionFallSpeed)
    {
        //lightning uses its timed strike instead of the shared movement speeds.
        StartCoroutine(MakeLightningStrike());
    }

    //wait through the warning, then turn on the flash and hitbox.
    public IEnumerator MakeLightningStrike()
    {

        yield return new WaitForSeconds(Config.config.timeBetweenLightningStrikes);

        Color tempColor = spriteRenderer.color;
        tempColor.a = 1f;
        spriteRenderer.color = tempColor;


        collider_2D.enabled = true;
        //leave the hitbox active for its configured window, then remove the strike.
        yield return new WaitForSeconds(Config.config.timeToDestroyLightningStrike);
        Destroy(gameObject);

    }


}
