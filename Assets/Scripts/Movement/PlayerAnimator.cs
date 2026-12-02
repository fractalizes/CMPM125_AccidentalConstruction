using UnityEngine;
//astronaut animaotr 
//https://docs.unity3d.com/Manual/AnimatorControllers.html
//// Animation controller + parameter "AnimationPar" from Stylized Astronaut asset pack
public class PlayerAnimator : MonoBehaviour
{   [SerializeField] private Animator animator; //this models animaotr
    [SerializeField] private Rigidbody playerBody;
    [SerializeField] private string parameterName = "AnimationPar"; //from animator
    [SerializeField] private bool parameterIsInt = true;
    [SerializeField] private float turnSpeed = 12f;
    private void Update()
    {   if (animator == null || playerBody == null) return;
        Vector3 flatVelocity = new Vector3(playerBody.linearVelocity.x, 0f, playerBody.linearVelocity.z);
        // jump isnt run
        float speed = flatVelocity.magnitude;

        if (parameterIsInt)
        {
            int moving = 0;//idle
            if (speed > 0.1f) moving = 1;
            animator.SetInteger(parameterName, moving); //https://docs.unity3d.com/ScriptReference/Animator.SetInteger.html
            // animator.SetInteger(parameterName, speed > 0.1f ? 1 : 0);
        }
        else
        {
            animator.SetFloat(parameterName, speed); // https://docs.unity3d.com/ScriptReference/Animator.SetFloat.html
        }

        if (speed > 0.1f)
        {
            Quaternion faceDirection = Quaternion.LookRotation(flatVelocity); //https://docs.unity3d.com/ScriptReference/Quaternion.LookRotation.html
            transform.rotation = Quaternion.Slerp(transform.rotation, faceDirection, turnSpeed * Time.deltaTime);
        }
    }
}