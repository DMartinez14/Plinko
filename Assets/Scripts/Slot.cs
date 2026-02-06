using UnityEngine;

public class Slot : MonoBehaviour
{
    public int slotNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  void OnTrigger(Collider other)
    {
        Debug.Log("Ball entered slot " + slotNumber);
    } 
}
