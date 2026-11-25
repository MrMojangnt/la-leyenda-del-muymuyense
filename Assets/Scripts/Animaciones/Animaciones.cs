using UnityEngine;


public class Animaciones : MonoBehaviour
{
    [Header("Sprite Sheets")]
    [SerializeField] private Texture2D idle;
    [SerializeField] private Texture2D walk;
    [SerializeField] private Texture2D run;
    [SerializeField] private Texture2D jump;
    [SerializeField] private Texture2D hurt;
    [SerializeField] private Texture2D death;

    [Header("Configuracion")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private int frameWidth = 80;
    [SerializeField] private int frameHeight = 80;
    [SerializeField] private float pixelsPerUnit = 16f;

    [Header("Velocidad de animaciones")]
    [SerializeField] private float idleFPS = 5f;
    [SerializeField] private float walkFPS = 10f;
    [SerializeField] private float runFPS = 14f;
    [SerializeField] private float jumpFPS = 10f;
    [SerializeField] private float hurtFPS = 10f;
    [SerializeField] private float deathFPS = 8f;

    [Header("Filas de direccion (desde arriba)")]
    [SerializeField] private int upRow = 0;
    [SerializeField] private int sideRow = 1;
    [SerializeField] private int downRow = 2;

    private Sprite[][] idleFrames;
    private Sprite[][] walkFrames;
    private Sprite[][] runFrames;
    private Sprite[][] jumpFrames;
    private Sprite[][] hurtFrames;
    private Sprite[][] deathFrames;

    private Vector2 moveInput;
    private bool running;

    private string currentAnimation = "";
    private int currentFrame;
    private float timer;

    private int currentRow = 2;
    private bool facingLeft;

    private bool playingAction;
    private bool isDead;

    private void Awake()
    {
        if(spriteRenderer == null)
           spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        idleFrames = LoadFrames(idle);
        walkFrames = LoadFrames(walk);
        runFrames = LoadFrames(run);
        jumpFrames = LoadFrames(jump);
        hurtFrames = LoadFrames(hurt);
        deathFrames = LoadFrames(death);

        PlayAnimation("idle");
    }
    private void Update()
    {
       if (spriteRenderer == null)
           return;

        if(isDead)
        {
            if(playingAction)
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
        if(Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            currentRow = sideRow;
            facingLeft = moveInput.x < 0f;
        }
        else if (moveInput.y > 0.01f)
        {
            currentRow = upRow;
            facingLeft = false;
        }
        else if (moveInput.y < -0.01f)
        {
            currentRow = downRow;
            facingLeft = false;
        }
        spriteRenderer.flipX = facingLeft;
    }

    private void SelectAnimation()
    {
        if (moveInput.sqrMagnitude < 0.01f)
        {
            PlayAnimation("idle");
        }
        else if (running)
        {
            PlayAnimation("run");
        }
        else
        {
            PlayAnimation("walk");
        }
    }
    private Sprite [][] LoadFrames(Texture2D texture)
    {
        if (texture == null)
        return null;

        int columns = texture.width / frameWidth;
        int rows = texture.height / frameHeight;

        if (columns <= 0 || rows <= 0)
        return null;

        Sprite [][] frames = new Sprite[rows][];

        for (int row = 0; row < rows; row++)
        {
            frames[row] = new Sprite[columns];

            for (int col = 0; col < columns; col++)
            {
                Rect rect = new Rect(
                    col * frameWidth,
                    texture.height - (row + 1) * frameHeight,
                    frameWidth,
                    frameHeight
                );

                frames[row][col] = Sprite.Create(
                    texture,
                    rect,
                    new Vector2(0.5f, 0.5f),
                    pixelsPerUnit
                );
            }
        }
        return frames;
    }

    private Sprite[] GetCurrentFrames()
    {
        Sprite[][] animation = null;

        switch (currentAnimation)
        {
            case "idle":
            animation = idleFrames;
            break;

            case "walk":
            animation = walkFrames;
            break;

            case "run":
            animation = runFrames;
            break;

            case "jump":
            animation = jumpFrames;
            break;

            case "hurt":
            animation = hurtFrames;
            break;

            case "death":
            animation = deathFrames;
            break;
        }

        if (animation == null || animation.Length == 0)
            return null;
        int row = Mathf.Clamp(currentRow, 0, animation.Length - 1);
        return animation[row]; 
        
   
    }
    private float GetFPS()
    {
        switch(currentAnimation)
        {
            case "idle": return idleFPS;
            case "walk": return walkFPS;
            case "run" : return runFPS;
            case "jump": return jumpFPS;
            case "death": return deathFPS;
            default: return 10f;
        }
    }

    private void PlayAnimation(string animation)
    {
        
        if(currentAnimation == animation)
            return;

        currentAnimation = animation;
        currentFrame = 0;
        timer = 0f;

        Sprite[] frames = GetCurrentFrames();
            
        if(frames != null && frames.Length > 0)
           spriteRenderer.sprite = frames[0];
        
    }
    private void UpdateAnimation()
    {
        Sprite[] frames = GetCurrentFrames();

        if (frames == null || frames.Length == 0)
           return;

        timer += Time.deltaTime;

        float frameDuration = 1f/ Mathf.Max(GetFPS(), 0.01f);

        if (timer >= frames.Length)
        {
            timer -= frameDuration;
            currentFrame++;

            if (currentFrame >= frames.Length)
            {
                if (playingAction)
                {
                    currentFrame = frames.Length - 1;
                    playingAction = false;
                    return;
                }
                currentFrame = 0;
            }
            spriteRenderer.sprite = frames[currentFrame];
        }
    }
    public void PlayJump()
    {
        PlayAction("jump");
    }

    public void PlayHurt()
    {
        if (!isDead)
         return;

        isDead = true;
        PlayAction("death");
    }

    private void PlayAction(string animation)
    {
        if (GetFramesForAnimation(animation) == null)
            return;

        playingAction = true;
        currentAnimation = "";
        PlayAnimation(animation);
    }

    private Sprite[][] GetFramesForAnimation(string animation)
    {
        switch (animation)
        {
            case "jump": return jumpFrames;
            case "hurt": return hurtFrames;
            case "death": return deathFrames;
            default: return null;
        }
    }
}


