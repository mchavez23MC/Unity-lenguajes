using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Nivel adicional independiente: conserva intacta la escena de clase.
public class PlatformAdventure : MonoBehaviour
{
    public Sprite idle, walk1, walk2, jump, grass, dirt, cloud;
    public AudioClip jumpSound, coinSound, hurtSound;
    public static PlatformAdventure Instance;
    public AdventurePlayer player;
    public int coins, hearts = 3;
    public bool finished, lost;
    public Vector2 checkpoint = new Vector2(1, 2);
    public float invulnerable;
    Sprite square, disc;
    AudioSource audioSource;
    Camera cam;
    Transform level;
    float finishX = 78;
    string notice = "Llega a la bandera. ¡Salta encima de los enemigos!";
    float noticeUntil = 7;
    readonly List<Pickup> pickups = new List<Pickup>();
    readonly List<Enemy> enemies = new List<Enemy>();
    class Pickup { public Transform t; public Vector2 pos; }
    class Enemy { public Transform t; public float min, max, direction = -1; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1;
        audioSource = gameObject.AddComponent<AudioSource>();
        square = MakeSprite(false); disc = MakeSprite(true);
        level = new GameObject("Nivel de plataformas").transform;
        cam = Camera.main;
        if (cam == null) cam = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
        cam.orthographic = true; cam.orthographicSize = 5.3f;
        cam.backgroundColor = new Color(.40f, .77f, .91f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.transform.position = new Vector3(7, 3.1f, -10);
        BuildLevel();
        var go = new GameObject("Aventurero", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D));
        go.transform.position = checkpoint;
        var sr = go.GetComponent<SpriteRenderer>(); sr.sprite = idle; sr.sortingOrder = 8;
        float height = idle != null ? idle.bounds.size.y : 1;
        go.transform.localScale = Vector3.one * (1.15f / height);
        var box = go.GetComponent<BoxCollider2D>();
        box.size = new Vector2(.58f, 1.08f) / go.transform.localScale.x;
        var rb = go.GetComponent<Rigidbody2D>(); rb.gravityScale = 2.8f; rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var mat = new PhysicsMaterial2D("Sin friccion") { friction = 0, bounciness = 0 }; box.sharedMaterial = mat;
        player = go.AddComponent<AdventurePlayer>();
    }

    Sprite MakeSprite(bool circle)
    {
        var tex = new Texture2D(32, 32); tex.filterMode = FilterMode.Point;
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            tex.SetPixel(x,y, !circle || Vector2.Distance(new Vector2(x,y),new Vector2(15.5f,15.5f)) < 15.5f ? Color.white : Color.clear);
        tex.Apply(); return Sprite.Create(tex,new Rect(0,0,32,32),Vector2.one*.5f,32);
    }
    Transform Shape(string name, Vector2 pos, Vector2 size, Color color, int order = 0, bool circle = false)
    {
        var go = new GameObject(name); go.transform.SetParent(level); go.transform.position = pos;
        go.transform.localScale = size;
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = circle ? disc : square; sr.color = color; sr.sortingOrder = order;
        return go.transform;
    }
    void Tile(Sprite sprite, Vector2 pos, Vector2 size, int order)
    {
        if (sprite == null) return;
        var go = new GameObject("Decoracion"); go.transform.SetParent(level); go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.sortingOrder = order;
    }
    void Ground(float left, float right, float top = 0)
    {
        var t = Shape("Suelo", new Vector2((left+right)/2,top-2),new Vector2(right-left,4),new Color(.48f,.29f,.18f));
        t.gameObject.layer = 6; t.gameObject.AddComponent<BoxCollider2D>();
        for (float x = left+.5f; x < right; x++)
        {
            Tile(grass,new Vector2(x,top-.5f),Vector2.one,2);
            for (int y = 1; y < 4; y++) Tile(dirt,new Vector2(x,top-.5f-y),Vector2.one,1);
        }
        Shape("Cesped",new Vector2((left+right)/2,top-.07f),new Vector2(right-left,.14f),new Color(.32f,.66f,.22f),3);
    }
    void Platform(float x, float y, float width)
    {
        var t = Shape("Plataforma",new Vector2(x,y),new Vector2(width,.45f),new Color(.64f,.37f,.20f),2);
        t.gameObject.layer = 6; t.gameObject.AddComponent<BoxCollider2D>();
        Shape("Borde verde",new Vector2(x,y+.19f),new Vector2(width,.14f),new Color(.43f,.76f,.25f),3);
    }
    void Coin(float x,float y)
    {
        var t = Shape("Moneda",new Vector2(x,y),new Vector2(.4f,.52f),new Color(1,.73f,.12f),5,true);
        var shine = Shape("Brillo",new Vector2(x-.07f,y+.06f),new Vector2(.07f,.25f),new Color(1,.94f,.58f),6);
        shine.SetParent(t,true);
        pickups.Add(new Pickup {t=t,pos=new Vector2(x,y)});
    }
    void AddEnemy(float x, float min, float max)
    {
        var t = Shape("Bicho",new Vector2(x,.32f),new Vector2(.8f,.64f),new Color(.73f,.22f,.31f),5,true);
        foreach (float dx in new[] {-.17f,.17f})
        {
            var eye = Shape("Ojo",new Vector2(x+dx,.43f),new Vector2(.16f,.20f),Color.white,6,true); eye.SetParent(t,true);
            var pupil = Shape("Pupila",new Vector2(x+dx-.025f,.43f),new Vector2(.07f,.10f),new Color(.12f,.13f,.22f),7,true); pupil.SetParent(t,true);
        }
        enemies.Add(new Enemy {t=t,min=min,max=max});
    }
    void BuildLevel()
    {
        for(int i=0;i<15;i++)
        {
            float x = i*6-5;
            Shape("Colina lejana",new Vector2(x,1),new Vector2(10,6),new Color(.31f,.64f,.61f),-5,true);
            Shape("Colina",new Vector2(x+3,.1f),new Vector2(7,4),new Color(.35f,.70f,.48f),-4,true);
            Tile(cloud,new Vector2(x+1,6.3f+(i%3)*.4f),new Vector2(2.8f,1),-3);
        }
        Ground(-5,17); Ground(20,35); Ground(38,54); Ground(57,84);
        Platform(8,1.7f,3); Platform(13,3,3); Platform(24,1.7f,3); Platform(29,3.1f,3);
        Platform(43,1.6f,3); Platform(48,2.9f,3); Platform(61,1.7f,3); Platform(66,3,3);
        // Plataformas pequeñas en los huecos: rutas de salto legibles.
        Platform(18.5f,-.2f,1.2f); Platform(36.5f,-.2f,1.2f); Platform(55.5f,-.2f,1.2f);
        foreach(float x in new[]{4f,5,6,8,9,12,13,14,21,22,24,25,28,29,30,39,40,43,44,47,48,49,58,59,61,62,65,66,67,72,73,74})
        {
            float y=1.1f;
            if ((x>=8&&x<=9)||(x>=24&&x<=25)||(x>=43&&x<=44)||(x>=61&&x<=62)) y=2.6f;
            if ((x>=12&&x<=14)||(x>=28&&x<=30)||(x>=47&&x<=49)||(x>=65&&x<=67)) y=4;
            Coin(x,y);
        }
        AddEnemy(11,10,16); AddEnemy(27,26,33); AddEnemy(46,44,52); AddEnemy(69,68,75);
        Shape("Poste checkpoint",new Vector2(40,1.1f),new Vector2(.1f,2.2f),new Color(.92f,.91f,.78f),3);
        Shape("Bandera checkpoint",new Vector2(40.55f,1.9f),new Vector2(1,.5f),new Color(1,.73f,.12f),4);
        Shape("Poste meta",new Vector2(finishX,2),new Vector2(.13f,4),Color.white,4);
        Shape("Bandera meta",new Vector2(finishX+.65f,3.5f),new Vector2(1.3f,.7f),new Color(.95f,.30f,.30f),5);
        Shape("Base meta",new Vector2(finishX,-.05f),new Vector2(1,.4f),new Color(.30f,.38f,.44f),4);
    }
    public void Play(AudioClip clip) { if(clip!=null) audioSource.PlayOneShot(clip,.45f); }
    public void Damage(bool fall)
    {
        if (finished || lost || (!fall && invulnerable>0)) return;
        hearts--; Play(hurtSound);
        if(hearts<=0) { lost=true; player.Body.linearVelocity=Vector2.zero; player.Body.simulated=false; return; }
        invulnerable=2;
        player.transform.position=checkpoint; player.Body.linearVelocity=Vector2.zero;
        notice="¡Otra oportunidad!"; noticeUntil=Time.time+2;
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
        if(Input.GetKeyDown(KeyCode.R)) { SceneManager.LoadScene(SceneManager.GetActiveScene().name); return; }
        if(finished||lost) return;
        invulnerable-=Time.deltaTime;
        var pos=(Vector2)player.transform.position;
        if(pos.y < -5) { Damage(true); return; }
        if(pos.x>40 && checkpoint.x<40) { checkpoint=new Vector2(40,1); notice="Punto de control activado"; noticeUntil=Time.time+3; }
        foreach(var p in pickups)
        {
            if(p.t==null) continue;
            p.t.position=p.pos+Vector2.up*Mathf.Sin(Time.time*3+p.pos.x)*.07f;
            if(Vector2.Distance(pos,p.pos)<.75f) { Destroy(p.t.gameObject); coins++; Play(coinSound); }
        }
        foreach(var e in enemies)
        {
            if(e.t==null) continue;
            var ep=e.t.position; ep.x+=e.direction*1.4f*Time.deltaTime;
            if(ep.x<e.min) {ep.x=e.min;e.direction=1;} if(ep.x>e.max) {ep.x=e.max;e.direction=-1;}
            e.t.position=ep;
            if(Mathf.Abs(pos.x-ep.x)<.65f && Mathf.Abs(pos.y-ep.y)<.87f)
            {
                if(player.Body.linearVelocity.y<-.2f && pos.y>ep.y+.4f)
                { Destroy(e.t.gameObject); player.Body.linearVelocity=new Vector2(player.Body.linearVelocity.x,8); coins+=3; Play(coinSound); }
                else Damage(false);
            }
        }
        if(pos.x>=finishX) { finished=true; player.Body.linearVelocity=Vector2.zero; player.Body.simulated=false; Play(coinSound); }
    }
    void LateUpdate()
    {
        if(player==null) return;
        float half=cam.orthographicSize*cam.aspect;
        float x=Mathf.Clamp(player.transform.position.x+3,half-4,84-half);
        cam.transform.position=Vector3.Lerp(cam.transform.position,new Vector3(x,3.1f,-10),1-Mathf.Exp(-5*Time.deltaTime));
    }
    void OnGUI()
    {
        GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
        var style=new GUIStyle(GUI.skin.label) {fontSize=22,fontStyle=FontStyle.Bold};
        GUI.color=new Color(.09f,.17f,.23f,.94f); GUI.DrawTexture(new Rect(22,20,1236,58),Texture2D.whiteTexture); GUI.color=Color.white;
        GUI.Label(new Rect(42,33,420,36),"AVENTURA  /  PRADERA",style);
        GUI.Label(new Rect(550,33,320,36),"MONEDAS  "+coins.ToString("00"),style);
        GUI.Label(new Rect(1020,33,230,36),"VIDAS  "+hearts+" / 3",style);
        style.fontSize=18;
        GUI.color=new Color(.09f,.17f,.23f,.88f); GUI.DrawTexture(new Rect(22,660,1236,40),Texture2D.whiteTexture); GUI.color=Color.white;
        GUI.Label(new Rect(40,667,1200,32),"A / D o flechas: mover     •     Espacio: saltar     •     Mayús: correr     •     R: reiniciar     •     Esc: salir",style);
        if(Time.time<noticeUntil && !finished && !lost) {GUI.color=new Color(.09f,.17f,.23f,.9f); GUI.DrawTexture(new Rect(245,90,790,40),Texture2D.whiteTexture); GUI.color=Color.white; style.alignment=TextAnchor.MiddleCenter; GUI.Label(new Rect(220,90,840,40),notice,style);}
        if(finished||lost)
        {
            GUI.color=new Color(.06f,.13f,.20f,.95f); GUI.DrawTexture(new Rect(350,240,580,220),Texture2D.whiteTexture); GUI.color=Color.white;
            style.alignment=TextAnchor.MiddleCenter; style.fontSize=40;
            GUI.Label(new Rect(370,265,540,65),finished?"¡NIVEL COMPLETADO!":"¡INTÉNTALO OTRA VEZ!",style);
            style.fontSize=22; GUI.Label(new Rect(370,340,540,85),"Monedas: "+coins+"\nPulsa R para volver a jugar",style);
        }
    }
}

public class AdventurePlayer : MonoBehaviour
{
    public Rigidbody2D Body {get;private set;}
    SpriteRenderer sr;
    float axis, coyote, buffer;
    bool grounded;
    void Awake() {Body=GetComponent<Rigidbody2D>();sr=GetComponent<SpriteRenderer>();}
    void Update()
    {
        var g=PlatformAdventure.Instance;
        if(g.finished||g.lost) return;
        axis=Input.GetAxisRaw("Horizontal");
        if(Input.GetButtonDown("Jump")) QueueJump(); else buffer-=Time.deltaTime;
        if(Input.GetButtonUp("Jump") && Body.linearVelocity.y>0) Body.linearVelocity=new Vector2(Body.linearVelocity.x,Body.linearVelocity.y*.48f);
        if(axis!=0) sr.flipX=axis<0;
        sr.sprite=!grounded?g.jump:Mathf.Abs(axis)>.1f?(Mathf.Sin(Time.time*17)>0?g.walk1:g.walk2):g.idle;
        sr.color=g.invulnerable>0 && Mathf.Sin(Time.time*28)>0?new Color(1,1,1,.3f):Color.white;
    }
    public void QueueJump() { buffer=.13f; }
    void FixedUpdate()
    {
        var g=PlatformAdventure.Instance; if(g.finished||g.lost) return;
        var bounds=GetComponent<BoxCollider2D>().bounds;
        grounded=Body.linearVelocity.y<=.1f && Physics2D.BoxCast(new Vector2(bounds.center.x,bounds.min.y+.06f),new Vector2(.45f,.08f),0,Vector2.down,.15f,1<<6).collider!=null;
        coyote=grounded?.1f:coyote-Time.fixedDeltaTime;
        float speed=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)?7.5f:5.5f;
        Body.linearVelocity=new Vector2(Mathf.MoveTowards(Body.linearVelocity.x,axis*speed,45*Time.fixedDeltaTime),Body.linearVelocity.y);
        if(buffer>0&&coyote>0) {Body.linearVelocity=new Vector2(Body.linearVelocity.x,10.5f);buffer=0;coyote=0;grounded=false;g.Play(g.jumpSound);}
        if(Body.linearVelocity.y < -16) Body.linearVelocity=new Vector2(Body.linearVelocity.x,-16);
    }
}
