using UnityEngine;

public class Parallaxing : MonoBehaviour
{
    [SerializeField] private float timeUntilMove = 5f;// used if need the object moving to have a delay
    [SerializeField] private float speed; // the speed to move at, set negative to move from right to left
    [SerializeField] private float startX; // the point to teleport to when the cloud loops back (startingpoint after animation)
    [SerializeField] private float minX; // setting the position that the cloud teleports to the startX
   

    void Update()
    {
        if (transform.position.x <= minX)
        {
            transform.position = new Vector3(startX, transform.position.y, transform.position.z);
            //Debug.Log("looping at x: " + transform.position.x);
        }
        if (Time.time > timeUntilMove)
        {
            MoveObject();
        }
        //Debug.Log("X Pos: " + transform.position.x);
    }

    private void MoveObject()
    {
        Vector3 moveDir = new Vector3(speed, 0, 0); // create a vector to add to the position
        transform.position += moveDir * Time.deltaTime; // add the move direction vector to the position multiplied by deltatime
    }

}
