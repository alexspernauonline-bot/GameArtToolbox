using System.Collections;
using UnityEngine;

public class PlayIntroButton : MonoBehaviour
{
    //Refs for the Panels
    public GameObject gameObject1;
    public GameObject gameObject2;
    public GameObject gameObject3;
    public GameObject gameObject4;
    public GameObject gameObject5;
    //Refs for the Animation Component of the Panels
    public Animator panelAnimator;
    public Animator secondPanelAnimator;
    public Animator thirdPanelAnimator;
    public Animator fourthPanelAnimator;
    public Animator fithPanelAnimator;
   

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panelAnimator = gameObject1.GetComponent<Animator>();
        Animator secondPanelAnimator = gameObject2.GetComponent<Animator>();
        Animator thirdPanelAnimator = gameObject3.GetComponent<Animator>();
        thirdPanelAnimator.SetBool("isHidden", true);
        Animator fourthPanelAnimator = gameObject4.GetComponent<Animator>();
        Animator fithPanelAnimator = gameObject5.GetComponent<Animator>();
        fithPanelAnimator.SetBool("isHidden", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Wrapper()
    {
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        panelAnimator.SetBool("hasTurn",true);
        //yield WaitForSeconds(1);
        yield return new WaitForSeconds(1f);
        Debug.Log("FirstPanelAnimated");
        secondPanelAnimator.SetBool("hasTurn", true);
        yield return new WaitForSeconds(1f);
        Debug.Log("secondPanelAnimated");
        thirdPanelAnimator.SetBool("isHidden", false);
        yield return new WaitForSeconds(1f);
        thirdPanelAnimator.SetBool("isPoppin", true);
        yield return new WaitForSeconds(1f);
        fourthPanelAnimator.SetBool("hasTurn", true);
        yield return new WaitForSeconds(1.2f);
        fithPanelAnimator.SetBool("isHidden", false);
        fithPanelAnimator.SetBool("hasWiggle", true);
        yield return new WaitForSeconds(2f);
        panelAnimator.SetBool("triggerSlideOut", true);
        secondPanelAnimator.SetBool("triggerSlideOut", true);
        thirdPanelAnimator.SetBool("triggerSlideOut", true);
        fourthPanelAnimator.SetBool("triggerSlideOut", true);
        fithPanelAnimator.SetBool("triggerSlideOut", true);
    }
    
}
