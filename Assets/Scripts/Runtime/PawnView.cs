using LudoCombat.Core;
using UnityEngine;

namespace LudoCombat
{
    public sealed class PawnView : MonoBehaviour
    {
        public Pawn Pawn;
        public Transform Model;
        public Transform Highlight;
        public Transform RightArm;
        public Transform LeftArm;
        public Transform Head;
        public Vector3 BaseScale;

        public void Pose(float amount)
        {
            if (RightArm) RightArm.localRotation = Quaternion.Euler(amount * 40, 0, 0);
            if (LeftArm) LeftArm.localRotation = Quaternion.Euler(-amount * 40, 0, 0);
        }
    }
}
