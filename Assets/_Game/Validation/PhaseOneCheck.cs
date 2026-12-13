#if M1_VALIDATION
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class PhaseOneCheck : MonoBehaviour
    {
        Rigidbody2D body;
        PlayerInputReader input;
        Text prompt;
        int failed;
        int total;
        int activations;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartChecks()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-validateM1") >= 0)
                new GameObject("M1 validation").AddComponent<PhaseOneCheck>();
        }

        static Vector2 Point(int x, int y) => new Vector2((x-320)/16f, (180-y)/16f);

        void Check(string name, bool pass)
        {
            total++;
            if (!pass) failed++;
            Debug.Log((pass ? "PASS " : "FAIL ") + name);
        }

        void Place(int x, int y)
        {
            body.position = Point(x,y);
            body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
        }

        IEnumerator Move(int x, int y, bool horizontal)
        {
            Place(x,y);
            input.ReadControls(false,horizontal,!horizontal,false,false);
            yield return new WaitForSeconds(1.0f);
            input.ReadControls(false,false,false,false,false);
            yield return new WaitForFixedUpdate();
        }

        IEnumerator Start()
        {
            Application.targetFrameRate = 60;
            var player = FindFirstObjectByType<PlayerController>();
            body = player.GetComponent<Rigidbody2D>();
            input = player.GetComponent<PlayerInputReader>();
            input.enabled = false;
            prompt = FindFirstObjectByType<InteractionPrompt>().GetComponent<Text>();
            player.GetComponent<PlayerInteractor>().Activated += action => activations++;
            yield return new WaitForSeconds(0.35f);
            var view = Camera.main;
            Check("camera 16:9 / 640x360", Mathf.Abs(view.pixelWidth/(float)view.pixelHeight - 16f/9) < .005f
                  && view.orthographicSize == 11.25f);
            Check("spawn next to register", Vector2.Distance(body.position,Point(268,280)) < .01f
                  && prompt.text.Contains("register"));
            int width = view.pixelWidth;
            int height = view.pixelHeight;
            var target = RenderTexture.GetTemporary(width,height,24);
            var previous = RenderTexture.active;
            view.targetTexture = target;
            view.Render();
            RenderTexture.active = target;
            var screen = new Texture2D(width,height,TextureFormat.RGB24,false);
            screen.ReadPixels(new Rect(0,0,width,height),0,0);
            screen.Apply();
            view.targetTexture = null;
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Check("dining and kitchen rendered", screen.GetPixel(width/4,height/2).r > .5f
                  && screen.GetPixel(3*width/4,height/2).g > .5f);
            File.WriteAllBytes(Path.Combine(Application.dataPath,"..","M1-" + Screen.width + ".png"),screen.EncodeToPNG());
            Destroy(screen);

            input.ReadControls(false,true,true,false,false);
            yield return new WaitForFixedUpdate();
            Check("normalized diagonal speed", Mathf.Abs(body.linearVelocity.magnitude-6.5f)<.01f);
            yield return Move(268,272,true);
            Check("lower passage crosses divider", body.position.x > Point(320,272).x);
            yield return Move(268,180,true);
            Check("divider blocks movement", Mathf.Abs(body.position.x-Point(294,180).x)<.1f);
            yield return Move(100,160,false);
            Check("table collision", Mathf.Abs(body.position.y-Point(100,124).y)<.12f);
            yield return Move(590,210,true);
            Check("east wall collision", Mathf.Abs(body.position.x-Point(618,210).x)<.12f);
            yield return Move(560,205,false);
            Check("fryer collision", Mathf.Abs(body.position.y-Point(560,160).y)<.12f);
            var stations = FindObjectsByType<StationPlaceholder>(FindObjectsSortMode.None);
            Check("six interactive stations", stations.Length==6);
            foreach (var station in stations)
            {
                body.position = station.InteractionPoint;
                yield return new WaitForSeconds(.1f);
                Check(station.Prompt + " prompt", prompt.text.Contains(station.Prompt));
                int before = activations;
                input.ReadControls(false,false,false,false,true);
                yield return null;
                input.ReadControls(false,false,false,false,false);
                Check(station.Prompt + " single action", activations==before+1 && prompt.text.StartsWith("OK"));
                if (station.service) station.service.Close();
            }
            Place(170,200);
            yield return new WaitForSeconds(.15f);
            Check("leaving hides prompt", string.IsNullOrEmpty(prompt.text));
            // Overlap two interaction zones in this disposable test run.
            stations[0].transform.position = Point(155,200);
            stations[1].transform.position = Point(175,200);
            yield return new WaitForSeconds(.1f);
            Check("nearest wins", prompt.text.Contains(stations[1].Prompt));
            stations[0].transform.position = Point(170,195);
            stations[1].transform.position = Point(170,205);
            yield return new WaitForSeconds(.1f);
            Check("facing up breaks distance tie", prompt.text.Contains(stations[0].Prompt));
            Debug.Log("M1 RESULTS " + (total-failed) + "/" + total);
            Application.Quit(failed==0 ? 0 : 1);
        }
    }
}
#endif
