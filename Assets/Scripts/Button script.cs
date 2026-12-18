using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Buttonscript : MonoBehaviour
{
    public TMP_Text text;

    public void ClickCanteen()
    {
        text.text = "The IIT canteen can be found on the 2nd floor! Take the stairs that are opposite the lift lobby to reach it";
    }

    public void ClickLiftLobby()
    {
        text.text = "The lift lobby is located after Pixel Garden X! It has hedges, chairs and tables outside of it. It is where our lecture theatres and classrooms are!";
    }

    public void ClickGardenX()
    {
        text.text = "Pixel Garden X is located on both sides of the Data Science Hub! It has chairs and tables for people to sit in";
    }

    public void ClickGardenY()
    {
        text.text = "Pixel Garden Y is located on both sides of the App Experience Hub! It has chairs and tables for people to sit in"; 
    }

    public void ClickDataHub()
    {
        text.text = "The Data Science Hub is located to the left of the lift lobby and in the middle of Pixel Garden X!";
    }

    public void ClickAppHub()
    {
        text.text = "The App Experience Hub is located to the right of the lift lobby and in the middle of Pixel Garden Y!";
    }
}
