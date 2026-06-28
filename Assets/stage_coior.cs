using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    private tetris tetrisScript; // ← 追加
    private Renderer myRenderer;

    void Start()
    {
        // シーン上のtetrisスクリプトを自動で探して取得
        tetrisScript = FindAnyObjectByType<tetris>();
        // 1. オブジェクトについている Renderer コンポーネントを取得
        myRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        if (this.name != "Square")
        {
            if (tetrisScript.gameover_checker == false)
            {
                string[] states = this.name.Split(" ");

                //Debug.Log($"name={this.name}, states数={states.Length}");

                int shurui = int.Parse(states[0]);



                if (shurui == 0)
                {
                    int y = int.Parse(states[1]) + 3;
                    int x = int.Parse(states[2]) + 3;
                    // 2. マテリアルの色を変更
                    if (tetrisScript.stage[y][x] == 0) myRenderer.material.color = Color.black;
                    else if (tetrisScript.stage[y][x] == 2) myRenderer.material.color = Color.red;
                    else if (tetrisScript.stage[y][x] == 1) myRenderer.material.color = Color.white;
                }
                else if (shurui == 1)
                {
                    int y = int.Parse(states[1]);
                    int x = int.Parse(states[2]);
                    if (tetrisScript.hold[y][x] == 0 || tetrisScript.hold[y][x] == 9) myRenderer.material.color = Color.blue;
                    else if ((tetrisScript.hold[y][x] == 2) && tetrisScript.holdlock == true) myRenderer.material.color = Color.black;
                    else if ((tetrisScript.hold[y][x] == 2) && tetrisScript.holdlock == false) myRenderer.material.color = Color.red;
                    else if (tetrisScript.hold[y][x] == 1) myRenderer.material.color = Color.white;
                }
                else if (shurui == 2)
                {
                    int y = int.Parse(states[1]);
                    int x = int.Parse(states[2]);
                    if (tetrisScript.next_mino[y][x] == 0 || tetrisScript.next_mino[y][x] == 9) myRenderer.material.color = Color.blue;
                    else if ((tetrisScript.next_mino[y][x] == 2)) myRenderer.material.color = Color.red;
                    else if (tetrisScript.next_mino[y][x] == 1) myRenderer.material.color = Color.white;
                }
            }
            else
            {
                float ran=Random.Range(0f, 1f);
                if (ran >= 0.98)
                {
                    Color color = myRenderer.material.color;
                    color.a = 0f;
                    myRenderer.material.color = color;
                }
            }
        }
    }
}