using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using ColliderEventSystem;

public class DoorController : MonoBehaviour
{
    [Header("Portes")]
    public List<Transform> doors = new List<Transform>();

    [Header("Clé du cimetière")]
    public BoolVariable cleCimetiere;

    [Header("Paramètres d'ouverture")]
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpen = false;

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (cleCimetiere != null && cleCimetiere.RuntimeValue)
            {
                OpenDoors();
            }
            else
            {
                Debug.Log("La porte est verrouillée. Il vous faut la clé du cimetière.");
            }
        }
    }

    public void OpenDoors()
    {
        if (!isOpen)
        {
            StartCoroutine(OpenDoorsCoroutine());
            isOpen = true;
        }
    }

    private IEnumerator OpenDoorsCoroutine()
    {
        List<Quaternion> startRotations = new List<Quaternion>();
        List<Quaternion> targetRotations = new List<Quaternion>();

        for (int i = 0; i < doors.Count; i++)
        {
            startRotations.Add(doors[i].rotation);

            float direction = (i % 2 == 0) ? -1f : 1f;

            targetRotations.Add(
                doors[i].rotation *
                Quaternion.Euler(0f, openAngle * direction, 0f)
            );
        }

        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime * openSpeed;

            for (int i = 0; i < doors.Count; i++)
            {
                doors[i].rotation = Quaternion.Slerp(
                    startRotations[i],
                    targetRotations[i],
                    time
                );
            }

            yield return null;
        }
    }
}