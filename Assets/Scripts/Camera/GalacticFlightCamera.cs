using UnityEngine;

/// <summary>
/// Câmera de perseguição para o módulo de viagem galáctica.
/// Mantém o veículo enquadrado sem prender a câmera à geometria da nave.
/// </summary>
public sealed class GalacticFlightCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 localOffset = new Vector3(0f, 13f, -42f);
    [Min(0.1f)] public float followSmoothness = 4.5f;
    [Min(0f)] public float lookAhead = 14f;

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.TransformPoint(localOffset);
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            1f - Mathf.Exp(-followSmoothness * Time.deltaTime));

        Vector3 lookPoint = target.position + target.forward * lookAhead;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, target.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            1f - Mathf.Exp(-followSmoothness * Time.deltaTime));
    }
}
