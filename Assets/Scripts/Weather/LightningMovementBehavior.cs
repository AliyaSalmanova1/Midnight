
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
        collider_2D = GetComponent<Collider2D>();
        collider_2D.enabled = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        Color tempColor = spriteRenderer.color;
        tempColor.a = .2f;
        spriteRenderer.color = tempColor;


    }

    public override void MakeWeatherMove(float weatherActionLeftSpeed, float weatherActionFallSpeed)
    {
        StartCoroutine(MakeLightningStrike());
    }

    public IEnumerator MakeLightningStrike()
    {

        yield return new WaitForSeconds(Config.config.timeBetweenLightningStrikes);

        Color tempColor = spriteRenderer.color;
        tempColor.a = 1f;
        spriteRenderer.color = tempColor;


        collider_2D.enabled = true;
        yield return new WaitForSeconds(Config.config.timeToDestroyLightningStrike);
        Destroy(gameObject);

    }


}
