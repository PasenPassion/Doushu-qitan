using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class startButton : MonoBehaviour
{
    public int num;
    public startScene start;
    // Start is called before the first frame update
    private void Awake()
    {
        //start = transform.parent.GetComponent<startScene>();
        start = transform.parent.parent.GetComponent<startScene>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Enter()
    {
        //IsEnter = true;
        start.Enter(num);
    }
    public void Exit()
    {
        //IsEnter = true;
        start.Exit(num);
    }
}
