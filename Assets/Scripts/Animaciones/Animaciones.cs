using UnityEngine;
using UnityEngine.InputSystem;


public class Animaciones : MonoBehaviour
{
    [Header("Sprite Sheets")]
    [SerializeField] private Texture2D idle;
    [SerializeField] private Texture2D walk;
    [SerializeField] private Texture2D run;
    [SerializeField] private Texture2D jump;
    [SerializeField] private Texture2D hurt;
    [SerializeField] private Texture2D death;
    [SerializeField] private Texture2D attack;

    [Header("Configuracion")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private int frameWidth = 80;
    [SerializeField] private int frameHeight = 80;
    [SerializeField] private float pixelsPerUnit = 16f;

    [Header("Tamaño de cuadro automatico")]
    [SerializeField] private bool cuadrosCuadrados = true;
    [SerializeField] private int filasDeLaHoja = 4;

    [Header("Entrada(opcional)")]
    [SerializeField] private bool leerTecladoDirecto = true;

    [Header("Velocidad de animaciones")]
    [SerializeField] private float idleFPS = 5f;
    [SerializeField] private float walkFPS = 10f;
    [SerializeField] private float runFPS = 14f;
    [SerializeField] private float jumpFPS = 10f;
    [SerializeField] private float hurtFPS = 10f;
    [SerializeField] private float deathFPS = 8f;
    [SerializeField] private float attackFPS = 10f;

    [Header("Filas de direccion (desde arriba, empienza en 0)")]
    [SerializeField] private int filaAbajo = 0;
    [SerializeField] private int filaArriba = 3;
    [SerializeField] private int filaIzquierda = 1;
    [SerializeField] private int filaDerecha = 2;


    private Sprite[][] idleFrames, walkFrames, runFrames, jumpFrames, hurtFrames, deathFrames, attackFrames;

    private Vector2 moveInput;
    private bool running;

    private string currentAnimation = "";
    private int currentFrame;
    private float timer;

    private int currentRow = 0;

    private bool playingAction;
    private bool isDead;
    private float velocidadAnim = 1f;
    public void SetVelocidadAnimacion(float v) { velocidadAnim = Mathf.Max(0.05f, v); }

    private void Awake()
    {
        filaAbajo = 0;
        filaIzquierda = 1;
        filaDerecha = 2;
        filaArriba = 3;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("Animaciones: no hay SpriteRenderer en " + name + "ni en sus hijos.", this);
            return;
        }

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = false;

        idleFrames = LoadFrames(idle);
        walkFrames = LoadFrames(walk);
        runFrames = LoadFrames(run);
        jumpFrames = LoadFrames(jump);
        hurtFrames = LoadFrames(hurt);
        deathFrames = LoadFrames(death);
        attackFrames = LoadFrames(attack);

        Resumen(idle, "idle");
        Resumen(walk, "walk");
        Resumen(run, "run");

        PlayAnimation("idle");
    }
    private void Update()
    {
        if (spriteRenderer == null || UIState.PausaAbierta) return;

        if (leerTecladoDirecto && !isDead)
        {
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            running = Input.GetKey(KeyCode.LeftShift);
        }

        if (playingAction)
        {
            UpdateDirection();
            UpdateAnimation();
            return;
        }

        if (isDead)
        {
            UpdateAnimation();
            return;
        }

        UpdateDirection();
        SelectAnimation();
        UpdateAnimation();
    }
    public void SetMoveInput(Vector2 direction, bool isRunning = false)
    {
        moveInput = direction;
        running = isRunning;
    }

    private void UpdateDirection()
    {
        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            currentRow = moveInput.x < 0f ? filaIzquierda : filaDerecha;
        else if (moveInput.y > 0.01f)
            currentRow = filaArriba;
        else if (moveInput.y < -0.01f)
            currentRow = filaAbajo;

        spriteRenderer.flipX = false;
    }

    private void SelectAnimation()
    {
        if (moveInput.sqrMagnitude < 0.01f)
            PlayAnimation("idle");
        else if (running)
            PlayAnimation("run");
        else
            PlayAnimation("walk");

    }
    private Sprite[][] LoadFrames(Texture2D texture)
    {
        if (texture == null) return null;

        int fw, fh;
        TamanoCuadro(texture, out fw, out fh);

        int columns = texture.width / fw;
        int rows = texture.height / fh;
        if (columns <= 0 || rows <= 0) return null;

        Sprite[][] frames = new Sprite[rows][];
        for (int row = 0; row < rows; row++)
        {
            frames[row] = new Sprite[columns];
            for (int col = 0; col < columns; col++)
            {
                Rect rect = new Rect(col * fw, texture.height - (row + 1) * fh, fw, fh);
                frames[row][col] = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), pixelsPerUnit);
            }
        }
        return frames;
    }
    private void TamanoCuadro(Texture2D t, out int fw, out int fh)
    {
        fw = frameWidth;
        fh = frameHeight;
        if (cuadrosCuadrados && filasDeLaHoja > 0)
        {
            fh = t.height / filasDeLaHoja;
            fw = fh;
        }
    }
    private void Resumen(Texture2D t, string nombre)
    {
        if (t == null) return;
        int fw, fh;
        TamanoCuadro(t, out fw, out fh);
        Debug.Log($"{nombre}: {t.width}x{t.height} -> cuadro {fw}x{fh},columnas {t.width / fw},  filas {t.height / fh}");
    }

    private Sprite[][] GetFramesForAnimation(string animation)
    {
        switch (animation)
        {
            case "idle": return idleFrames;
            case "walk": return walkFrames;
            case "run": return runFrames;
            case "jump": return jumpFrames;
            case "hurt": return hurtFrames;
            case "death": return deathFrames;
            case "attack": return attackFrames;
            default: return null;
        }
    }

    private Sprite[] GetCurrentFrames()
    {
        Sprite[][] animation = GetFramesForAnimation(currentAnimation);

        if (animation == null || animation.Length == 0)
            return null;
        int row;

        if (currentAnimation != "attack")
        {
            row = Mathf.Clamp(currentRow, 0, animation.Length -1);
            return animation[row];
        }
        else
        {
            row = Mathf.Clamp(CambiarDireccionParaAnimacionAtaque(), 0, animation.Length - 1);
            return animation[row];
        }

    }
    private float GetFPS()
    {
        switch (currentAnimation)
        {
            case "idle": return idleFPS;
            case "walk": return walkFPS;
            case "run": return runFPS;
            case "jump": return jumpFPS;
            case "hurt": return hurtFPS;
            case "death": return deathFPS;
            case "attack": return attackFPS;
            default: return 10f;
        }
    }
    private void PlayAnimation(string animation)
    {
        if (currentAnimation == animation)
            return;

        currentAnimation = animation;
        currentFrame = 0;
        timer = 0f;

        Sprite[] frames = GetCurrentFrames();
        if (frames != null && frames.Length > 0)
        {
            int maxFrames = GetFrameCount(frames);
            if (currentFrame >= maxFrames) currentFrame = 0;
            spriteRenderer.sprite = frames[currentFrame];
        }
    }

    private void UpdateAnimation()
    {
        Sprite[] frames = GetCurrentFrames();
        if (frames == null || frames.Length == 0) return;

        int maxFrames = GetFrameCount(frames);
        if (currentFrame >= maxFrames) currentFrame = 0;
        spriteRenderer.sprite = frames[currentFrame];

        timer += Time.deltaTime * velocidadAnim;
        float frameDuration = 1f / Mathf.Max(GetFPS(), 0.01f);

        while (timer >= frameDuration)
        {
            timer -= frameDuration;
            currentFrame++;

            if (currentFrame >= maxFrames)
            {
                if (playingAction)
                {
                    currentFrame = maxFrames - 1;
                    playingAction = false;
                    spriteRenderer.sprite = frames[currentFrame];
                    return;
                }
                currentFrame = 0;
            }
            spriteRenderer.sprite = frames[currentFrame];
        }
    }
    public void PlayJump() { if (!isDead) PlayAction("jump"); }
    public void PlayHurt() { if (!isDead) PlayAction("hurt"); }
    public void PlayDeath() { if (isDead) return; isDead = true; PlayAction("death"); }
    public void PlayAttack() {if (!isDead) PlayAction("attack");}

    private void PlayAction(string animation)
    {
        if (GetFramesForAnimation(animation) == null) return;
        playingAction = true;
        currentAnimation = "";
        PlayAnimation(animation);
    }
    private int GetFrameCount(Sprite[] frames)
    {
        int total = frames.Length;
        if (currentAnimation == "idle" && currentRow == filaArriba)
            total = Mathf.Max(1, total - 8);
        return total;
    }

    private int CambiarDireccionParaAnimacionAtaque() //para que cambie segun a donde apunta
    {
        var mousePosWorld = mainCharacter.GetPointerInput();
        var dir = mousePosWorld - (Vector2)transform.position;
        
        Debug.Log($"Mouse Pos.x : {dir.x}; Mouse Pos y: {dir.y}");
        int rowsito;//mejor nombre no habia
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            rowsito = dir.x < 0f  ? filaIzquierda : filaDerecha;//no re
        }
        else if (dir.y > 0.01f)
        {
            rowsito = filaArriba;
        }
        else if (dir.y < -0.01f)
        {
            rowsito = filaAbajo;
        }
        else
        {
            UpdateDirection();
            rowsito = currentRow;//es practicamente imposible que llegue aqui
        }

        spriteRenderer.flipX = false;

        return rowsito;
    }
}