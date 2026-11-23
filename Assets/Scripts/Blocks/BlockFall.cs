// BlockFall.cs
// Kevin
using UnityEngine;

public class BlockFall : MonoBehaviour
{
    public BlockStats blockStats;
    public float fallSpeed = 3f;
    private bool isLocked = false;
    [SerializeField]private ParticleSystem blockPlacedParticles;

    void Update()
    {
        if (isLocked) return;

        float step = fallSpeed * Time.deltaTime;
        // Detect floor or other blocks below while ignoring adjacent side blocks
        // Credit: AI helped
        if (Physics.BoxCast
            (transform.position, 
            new Vector3(0.45f, 0.45f, 0.45f), 
            Vector3.down, 
            out RaycastHit hit, 
            Quaternion.identity, 
            step + 0.05f))
        {
            float snapY = hit.point.y + 0.5f;
            transform.position = new Vector3(
                transform.position.x,
                snapY,
                transform.position.z
            );
            isLocked = true;
            Debug.Log("Updating stats");
            BlockStats.Instance.UpdateExisting(1);
            /* TODO
             * if placement == correctSpot
             *  then blockStats.UpdateCorrect(1)
             * else
             *  then blockStats.UpdateWrong(1)
            */
            //Instantiate(blockPlacedParticles,transform.position,Quaternion.identity); //11/19 trying to add particle effects for when the blocks land
            return;
            

            
        }
        transform.Translate(Vector3.down * step, Space.World); // Fall
    }

    public void Unlock()
    {
        isLocked = false;
    }
}