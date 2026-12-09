using UnityEngine;

namespace TheNorth
{
    public class CombanAnimController : MonoBehaviour
    {
        public Animator animator;
        private bool isAttacking = false;
        void Update()
        {

            // БЛОК (ПКМ - зажатие)
            bool isBlocking = Input.GetMouseButton(1);
            animator.SetBool("Block", isBlocking);


            // АТАКА (ЛКМ)
            if (Input.GetMouseButtonDown(0) && !isBlocking)
            {
                animator.SetTrigger("Attack");
            }

        }
        //активируется в конце анимации
        public void EndAttack()
        {
            isAttacking = false;
        }
    }
}
