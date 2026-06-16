using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class ControlJugador : MonoBehaviourPun
{
    [Header("Movimiento")]
    public float velocidad = 5f;

    [Header("Colores por jugador")]
    public Color[] coloresJugador = {
        Color.red,
        Color.blue,
        Color.yellow,
        Color.green
    };

    private Rigidbody rb;
    private Renderer render;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        render = GetComponent<Renderer>();

        // Asignar color según el número de actor (jugador 1, 2, 3 o 4)
        int indice = PhotonNetwork.LocalPlayer.ActorNumber - 1;
        if (indice >= 0 && indice < coloresJugador.Length)
        {
            render.material.color = coloresJugador[indice];
        }

        // Si este jugador NO es el nuestro, desactivar la cámara
        if (!photonView.IsMine)
        {
            return;
        }

        // Seguir al jugador con la cámara
        Camera.main.transform.SetParent(transform);
        Camera.main.transform.localPosition = new Vector3(0, 6, -6);
        Camera.main.transform.localRotation = Quaternion.Euler(35, 0, 0);
    }

    void FixedUpdate()
    {
        if (!photonView.IsMine) return;

        float horizontal = 0f;
        float vertical = 0f;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) vertical = 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) vertical = -1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal = -1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal = 1f;

        Vector3 movimiento = new Vector3(horizontal, 0f, vertical);
        rb.MovePosition(rb.position + movimiento * velocidad * Time.fixedDeltaTime);

        if (movimiento != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(movimiento),
                0.15f
            );
        }
    }
}