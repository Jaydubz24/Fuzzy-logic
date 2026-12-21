using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Fuzzy : MonoBehaviour
{
    //Make 3 curves, genin, chunin, jonin
    //Average event total to evaluate- Naru, sasu, sak all diff values
    //Create empty list when a triggered event happens
    //when time to evaluate, loop through elements in list and total and divide
    [SerializeField]
    private AnimationCurve jonin;
    [SerializeField]
    private AnimationCurve chunin;
    [SerializeField]
    private AnimationCurve genin;

    public List<int> startEvents;
    public float startEventsTotal = 0;
    public float startAverage;// avg on curves


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            startEvents.Add(200);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            startEvents.Add(100);
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            startEvents.Add(50);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            startEvents.Add(75);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            startEvents.Add(30);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            startEvents.Add(0);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FuzzyEval();
        }


    }

    private void FuzzyEval()
    {
        foreach (var evValue in startEvents)
        {
            startEventsTotal = startEventsTotal + evValue;
        }
        startAverage = startEventsTotal / startEvents.Count;

        float joninValue = jonin.Evaluate(startAverage);
        float chuninValue = chunin.Evaluate(startAverage);
        float geninValue = genin.Evaluate(startAverage);
        Debug.Log("jonin: " + joninValue);
        Debug.Log("chunin: " + chuninValue);
        Debug.Log("genin: " + geninValue);
    }




}
