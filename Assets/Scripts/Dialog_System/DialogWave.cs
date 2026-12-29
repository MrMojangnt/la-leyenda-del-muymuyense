using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Va en el jugador, igual que InteractuablePlayer.
public class DialogWave : MonoBehaviour
{
    [Header("Panel de dialogo")]
    public GameObject PanelDeDialogo;
    public TMP_Text TextoDeDialogo;
    public RawImage ImagenNPC;
    [Tooltip("Opcional. Déjalo vacío si el panel no muestra el nombre.")]
    public TMP_Text NombreNPCTXT;
    [SerializeField, Min(0f)] private float segundosPorLetra = 0.04f;

    [Header("Jugador")]
    public Movimiento MovimientoDelJugador;
    [SerializeField] private int velocidadNormal = 6;

    [Header("Camara")]
    public MovimientoCamaraCD MovimientoCamara;

    public bool CanInteract { get; private set; } = true;

    // El NPC al alcance. Lo usa CursorChangeOnPass.
    public Interactuador ObjetoInteractuador => npcCercano;

    private Interactuador npcCercano;   // el que está al alcance
    private Interactuador npcHablando;  // el del diálogo abierto
    private CursorChangeOnPass cursorNPC;
    private int indexDialogo;
    private Coroutine escritura;
    private Coroutine movimientoCamara;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Interactuador interactuador)) npcCercano = interactuador;
        if (collision.TryGetComponent(out CursorChangeOnPass cursor)) cursorNPC = cursor;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Solo se olvida si el que se aleja es el actual, por si hay dos NPC juntos.
        if (collision.TryGetComponent(out Interactuador interactuador) && interactuador == npcCercano) npcCercano = null;
        if (collision.TryGetComponent(out CursorChangeOnPass cursor) && cursor == cursorNPC) cursorNPC = null;
    }

    private void Update()
    {
        if (!CanInteract || !Input.GetMouseButtonDown(0)) return;
        if (npcCercano == null || !npcCercano.IsDialog) return;
        if (cursorNPC == null || !cursorNPC.dentro) return;

        AbrirDialogo(npcCercano);
    }

    private void AbrirDialogo(Interactuador npc)
    {
        if (npc.Dialogos.Length == 0) return;

        npcHablando = npc;
        CanInteract = false;
        MovimientoDelJugador._speed = 0;

        Transform objetivo = npc.transform.parent != null ? npc.transform.parent : npc.transform;
        movimientoCamara = StartCoroutine(MovimientoCamara.MoverA(objetivo.position, 1f));

        PanelDeDialogo.SetActive(true);
        ImagenNPC.texture = npc.ImagenDelNpc.texture;
        if (NombreNPCTXT != null) NombreNPCTXT.text = npc.NombreDelNpc;

        indexDialogo = npc.AleatoriosDialogos ? Random.Range(0, npc.Dialogos.Length) : 0;
        MostrarLinea();
    }

    // Conectar al OnClick del botón ">".
    public void AumentarIndexDialogo()
    {
        if (npcHablando == null) return;

        indexDialogo++;

        // Los diálogos aleatorios muestran una sola línea.
        if (npcHablando.AleatoriosDialogos || indexDialogo >= npcHablando.Dialogos.Length)
            CerrarDialogo();
        else
            MostrarLinea();
    }

    private void CerrarDialogo()
    {
        if (escritura != null) StopCoroutine(escritura);

        // Suelta la cámara: SeguimientoCamara2DMundo la regresa al jugador.
        if (movimientoCamara != null) StopCoroutine(movimientoCamara);

        npcHablando = null;
        PanelDeDialogo.SetActive(false);
        MovimientoDelJugador._speed = velocidadNormal;
        CanInteract = true;
    }

    private void MostrarLinea()
    {
        // Detiene la línea anterior para que no se escriban dos a la vez.
        if (escritura != null) StopCoroutine(escritura);
        escritura = StartCoroutine(Escribir(npcHablando.Dialogos[indexDialogo]));
    }

    private IEnumerator Escribir(string mensaje)
    {
        TextoDeDialogo.text = mensaje;
        TextoDeDialogo.maxVisibleCharacters = 0;
        TextoDeDialogo.ForceMeshUpdate(); // para que textInfo tenga el conteo correcto

        int total = TextoDeDialogo.textInfo.characterCount;
        for (int i = 0; i <= total; i++)
        {
            TextoDeDialogo.maxVisibleCharacters = i;
            yield return new WaitForSeconds(segundosPorLetra);
        }
    }
}