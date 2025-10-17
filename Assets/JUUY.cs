using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JUUY : MonoBehaviour
{
    public TMP_Text scoreText;
    public int score;
    public int reroll;
    public float ranNum;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = score.ToString();
    }

    public void RanNumber(int thres){
        ranNum = Random.Range(1,10);
        while(reroll > 0 || ranNum < thres){
            ranNum = Random.Range(1,10);
            Debug.Log("DD");
        }
    }

    public void douNot(){
        RanNumber(5);
        if(ranNum > 6){
            score *= 2;
        }else{
            score = 0;
        }
    }

    public void twenty(){
        RanNumber(7);
        if(ranNum > 4){
            score += 20;
        }else{
            score -= 20;
        }
    }

    public void ten(){
        RanNumber(9);
        if(ranNum > 2){
            score += 10;
        }else{
            score -= 40;
        }
    }

    public void Roll(){
        score -= 10;
        reroll++;
    }
}
