using System;
using System.Security.Cryptography;
using UnityEngine;

public class BluePrint : MonoBehaviour
{
    private string itemName;

    private string Req1;
    private string Req2;

    private int Req1amount;
    private int Req2amount;

    public int numOfReq;

    public BluePrint(string name, int reqNum, string R1, int R1num, string R2, int R2num)
    {
        itemName = name;
        numOfReq = reqNum;

        Req1 = R1;
        Req1amount = R1num;

        Req2 = R2;
        Req2amount = R2num;
    }
    public string R1 => Req1;
    
    public string R2 => Req2;
    public string Name => itemName;

    public int R1num => Req1amount;

    public int R2num => Req2amount;
    public int reqNum => numOfReq;
}
