using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class ConectorPUN : MonoBehaviourPunCallbacks
{
    [Header("Configuración de Sala")]
    public string nombreSala = "SalaDefault";
    public byte maxJugadores = 4;

    void Start()
    {
        Debug.Log("Conectando a Photon...");
        PhotonNetwork.ConnectUsingSettings();
    }

    // Se llama cuando nos conectamos al Master Server
    public override void OnConnectedToMaster()
    {
        Debug.Log("Conectado al Master Server. Entrando a sala...");
        RoomOptions opciones = new RoomOptions();
        opciones.MaxPlayers = maxJugadores;
        opciones.IsOpen = true;
        opciones.IsVisible = true;
        PhotonNetwork.JoinOrCreateRoom(nombreSala, opciones, TypedLobby.Default);
    }

    // Se llama cuando entramos exitosamente a una sala
    public override void OnJoinedRoom()
    {
        Debug.Log("Entraste a la sala: " + PhotonNetwork.CurrentRoom.Name);
        Debug.Log("Jugadores en sala: " + PhotonNetwork.CurrentRoom.PlayerCount);

        // Instanciar el jugador en una posición aleatoria
        Vector3 posicionAleatoria = new Vector3(
            Random.Range(-10f, 10f),
            1f,
            Random.Range(-10f, 10f)
        );
        PhotonNetwork.Instantiate("Jugador", posicionAleatoria, Quaternion.identity);
    }

    // Se llama si falla al unirse
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Error al unirse: " + message);
    }
}