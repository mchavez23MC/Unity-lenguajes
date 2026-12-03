using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Prueba reproducible del jugador compilado: se ejecuta solo con --verify-game.
public class AdventureVerification : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(),"--verify-game")>=0 && FindFirstObjectByType<AdventureVerification>()==null)
        {var go=new GameObject("Verificacion");DontDestroyOnLoad(go);go.AddComponent<AdventureVerification>();}
    }
    int failures;
    void Check(bool ok,string label) {Debug.Log("VERIFY "+(ok?"PASS ":"FAIL ")+label);if(!ok)failures++;}
    void Move(Vector2 pos, float vy=0)
    {
        var p=PlatformAdventure.Instance.player;p.Body.position=pos;p.transform.position=pos;p.Body.linearVelocity=new Vector2(0,vy);Physics2D.SyncTransforms();
    }
    IEnumerator Start()
    {
        yield return new WaitForSeconds(1);
        var g=PlatformAdventure.Instance;
        Check(g!=null && g.player!=null,"scene starts without menu");
        Check(g.player.transform.position.y>.4f && g.player.transform.position.y<.8f,"player lands on solid terrain");
        Check(GameObject.Find("Bandera meta")!=null,"finish flag exists");
        var screenshot = Environment.GetEnvironmentVariable("ADVENTURE_SCREENSHOT");
        if (!string.IsNullOrEmpty(screenshot)) ScreenCapture.CaptureScreenshot(screenshot);
        yield return null;
        g.player.QueueJump();yield return new WaitForSeconds(.22f);
        Check(g.player.transform.position.y>1.3f,"player jump");
        yield return new WaitForSeconds(.9f);
        Check(g.player.transform.position.y>.4f && g.player.transform.position.y<.8f,"landing after jump");
        Move(new Vector2(4,1.1f));yield return new WaitForSeconds(.08f);
        Check(g.coins==1,"coin collection");
        var enemy=GameObject.Find("Bicho");Move((Vector2)enemy.transform.position+Vector2.up*.75f,-2);
        yield return new WaitForSeconds(.08f);
        Check(g.coins==4,"enemy defeated by stomp");
        Check(g.player.Body.linearVelocity.y>0,"stomp bounce");
        Move(new Vector2(40.2f,1));yield return new WaitForSeconds(.08f);
        Check(g.checkpoint.x==40,"checkpoint activation");
        enemy=GameObject.Find("Bicho");Move((Vector2)enemy.transform.position+Vector2.up*.2f);
        yield return new WaitForSeconds(.08f);
        Check(g.hearts==2 && Mathf.Abs(g.player.transform.position.x-40)<.5f,"enemy side hit and checkpoint respawn");
        g.Damage(false);Check(g.hearts==2,"temporary invulnerability");
        Move(new Vector2(36,-6));yield return new WaitForSeconds(.08f);
        Check(g.hearts==1 && Mathf.Abs(g.player.transform.position.x-40)<.5f,"pit respawn");
        Move(new Vector2(79,1));yield return new WaitForSeconds(.08f);
        Check(g.finished && !g.lost,"level completion");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);yield return null;yield return new WaitForSeconds(.15f);
        g=PlatformAdventure.Instance;
        Check(!g.finished && !g.lost && g.coins==0 && g.hearts==3,"restart resets game");
        for(int i=0;i<3;i++){Move(new Vector2(18,-6));yield return new WaitForSeconds(.08f);}
        Check(g.lost && g.hearts==0,"game over at zero lives");
        Debug.Log("VERIFY RESULT: "+failures+" failures");
        Application.Quit(failures==0?0:1);
    }
}
