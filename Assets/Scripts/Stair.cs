using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EscalatorPro2
{
    public class Stair : MonoBehaviour
    {
        [HideInInspector]
        public Rigidbody body; //Rigid body asociado al peldaño
        [HideInInspector]
        public Stair connectedStair; //Hace referencia al siguiente peldaño
        [HideInInspector]
        public EscalatorPro.Destination nextDestination; //Representa destino del peldaño: Esta en EscalatorPro
        private EscalatorPro escalator;
        private MeshRenderer mesh;
        private Collider col;

        private Vector3 targetPos; //Posicion objetivo a la que el peldaño se esta moviendo

        void Start()
        {
            body = GetComponent<Rigidbody>();
            escalator = transform.parent.GetComponent<EscalatorPro>();
            mesh = GetComponent<MeshRenderer>();
            col = GetComponent<Collider>();

            if (escalator.reversed)
            {
                ReverseDirection();
            }

            BeginTween();
        }

        private void HandleVisibility()
        {
            if (!escalator.reversed)
            {
                if (nextDestination == EscalatorPro.Destination.ToSlopeEndPointReturn ||
                            nextDestination == EscalatorPro.Destination.ToSlopeStartPointReturn)
                {
                    if (escalator.disableMesh && mesh)
                        mesh.enabled = false;

                    if (escalator.disableCollider && col)
                        col.enabled = false;
                }

                if (nextDestination == EscalatorPro.Destination.ToStartPointDown ||
                nextDestination == EscalatorPro.Destination.ToStartPoint)
                {
                    if (escalator.disableMesh && mesh)
                        mesh.enabled = true;

                    if (escalator.disableCollider && col)
                        col.enabled = true;
                }
            }
            else
            {
                if (nextDestination == EscalatorPro.Destination.ToSlopeEndPointReturn ||
                nextDestination == EscalatorPro.Destination.ToSlopeEndPointReturn)
                {
                    if (escalator.disableMesh && mesh)
                        mesh.enabled = false;

                    if (escalator.disableCollider && col)
                        col.enabled = false;
                }

                if (nextDestination == EscalatorPro.Destination.ToEndPointDown ||
                nextDestination == EscalatorPro.Destination.ToEndPoint)
                {
                    if (escalator.disableMesh && mesh)
                        mesh.enabled = true;

                    if (escalator.disableCollider && col)
                        col.enabled = true;
                }
            }
        }

        void FixedUpdate()
        {
            HandleVisibility();
            if (escalator.GetTargetPointFromDestination(nextDestination) == transform.localPosition)
            {
                if (!escalator.reversed)
                {
                    if ((int)nextDestination < 7)
                        nextDestination = (EscalatorPro.Destination)((int)nextDestination + 1);
                    else
                        nextDestination = (EscalatorPro.Destination)0;
                }
                else
                {
                    //The escalator is reversed!
                    ReverseDirection();
                }

                BeginTween();
            }

            if (escalator.stopped) return;

            var calculatedPos = transform.parent.TransformPoint(Vector3.MoveTowards(body.transform.localPosition, targetPos, escalator.speed * Time.deltaTime * 3));
            body.MovePosition(calculatedPos);
        }

        private void BeginTween()
        {
            targetPos = escalator.GetTargetPointFromDestination(nextDestination);
        }

        public void ReverseDirection()
        {
            if ((int)nextDestination > 0)
                nextDestination = (EscalatorPro.Destination)((int)nextDestination - 1);
            else
                nextDestination = (EscalatorPro.Destination)7;
        }
    }
}