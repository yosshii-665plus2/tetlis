using UnityEngine;
using System;
using System.Collections;

public class tetris : MonoBehaviour
{
    int tate = 27;
    int yoko = 18;
    // Start is called once before the first execution of Update after the MonoBehaviour is create
    int time = 0;
    int dropspeed = 30;
    int droprate = 2;
    bool checker = false;
    bool drop_checker = false;
    public int[][] stage = new int[27][];
    int[][] stage_next = new int[27][];
    int[][] next_drop = new int[27][];
    bool inputlock = false;
    int x, y, next_x, next_y;
    int[][] mino = { new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 } };
    int[][] mino_temporary = { new int[4], new int[4], new int[4], new int[4] };
    int[][][] mino_sample = new int[7][][]; 
    public int[][] next_mino = { new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 } };
    int[][] remino;
    public int[][] hold = { new int[4] { 9, 9, 9, 9 }, new int[4] { 9, 9, 9, 9 }, new int[4] { 9, 9, 9, 9 }, new int[4] { 9, 9, 9, 9 } };
    int[][] hold_temporary=new int[4][];
    public bool holdlock = false;
    public bool gameover_checker = false;


    [SerializeField] private GameObject gameOverText;

    void Start()
    {

        for (int i = 0; i < tate; i++)
        {
            stage[i] = new int[yoko];
            for (int j = 0; j < yoko; j++)
            {
                if (i <= 3 || j <= 3 || j >= 14)
                {
                    stage[i][j] = 1; 
                }
                else
                {
                    stage[i][j] = 0; 
                }
            }
        }
        for (int i = 0; i < tate; i++)
            stage_next[i] = (int[])stage[i].Clone();

        mino_sample[0] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 2, 2, 2, 2 }, new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 0, 0, 0 } }; //Iミノ
        mino_sample[1] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 2, 2, 2, 0 }, new int[4] { 0, 0, 2, 0 }, new int[4] { 0, 0, 0, 0 } };//Lミノ
        mino_sample[2] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 2, 2, 2 }, new int[4] { 0, 2, 0, 0 }, new int[4] { 0, 0, 0, 0 } };//Jミノ
        mino_sample[3] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 2, 2, 2, 0 }, new int[4] { 0, 2, 0, 0 }, new int[4] { 0, 0, 0, 0 } }; //Tミノ
        mino_sample[4] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 2, 2, 0, 0 }, new int[4] { 0, 2, 2, 0 }, new int[4] { 0, 0, 0, 0 } }; //Sミノ
        mino_sample[5] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 2, 2, 0 }, new int[4] { 2, 2, 0, 0 }, new int[4] { 0, 0, 0, 0 } }; //Zミノ
        mino_sample[6] = new int[][] { new int[4] { 0, 0, 0, 0 }, new int[4] { 0, 2, 2, 0 }, new int[4] { 0, 2, 2, 0 }, new int[4] { 0, 0, 0, 0 } };//Oミノ
        int randomIndex = UnityEngine.Random.Range(0, 7);
        for (int i = 0; i < 4; i++) next_mino[i] = (int[])mino_sample[randomIndex][i].Clone();
        Newtetrimino();
    }

    void Update()
    {
        checker = true;
        next_x = x; next_y = y;
        remino = (int[][])mino.Clone();
        for (int i = 0; i < tate; i++)
            stage_next[i] = (int[])stage[i].Clone();

        if (Input.GetKeyDown(KeyCode.D) && holdlock == false) { Controltetrimino(5);return; }//ホールド
        if (Input.GetKeyDown(KeyCode.A) ) { Controltetrimino(3); }//左回転
        else if (Input.GetKeyDown(KeyCode.S) ) { Controltetrimino(4); }//右回転
        if (Input.GetKeyDown(KeyCode.UpArrow)) { Controltetrimino(2); }//ハードドロップ
        if (Input.GetKey(KeyCode.RightArrow) && inputlock == false) { Controltetrimino(0); }//右
        if (Input.GetKey(KeyCode.LeftArrow) && inputlock == false) { Controltetrimino(1); }//左

        Screan(stage_next);

        for (int i = 0; i < tate; i++)
        {
            if (Array.IndexOf(stage_next[i], 2) != -1)
            {
                for (int j = Array.IndexOf(stage_next[i], 2); j != -1; j = Array.IndexOf(stage_next[i], 2, j + 1))
                {
                    if (stage[i][j] == 1)
                    {
                        checker = false;
                    }
                }
            }
            if (checker == false) break;
        }
        if (checker == true)
        {
            for (int i = 0; i < tate; i++)
                stage[i] = (int[])stage_next[i].Clone();
            x = next_x; y = next_y;mino = remino;
        }

    }


    private void FixedUpdate()
    {
        next_x = x; next_y = y;
        time++;
        if (time >= dropspeed || Input.GetKey(KeyCode.DownArrow) && time >= dropspeed / droprate)
        {
            time = 0;
            drop_checker = true;
            for (int i = 0; i < tate; i++)
                next_drop[i] = (int[])stage[i].Clone();
            next_y = y - 1;
            Screan(next_drop);

            for (int i = 0; i < tate; i++)
            {
                if (Array.IndexOf(next_drop[i], 2) != -1)
                {
                    for (int j = Array.IndexOf(next_drop[i], 2); j != -1; j = Array.IndexOf(next_drop[i], 2, j + 1))
                    {
                        if (stage[i][j] == 1)
                        {
                            drop_checker = false;
                        }
                    }
                }
                if (drop_checker == false) break;
            }

            if (drop_checker == true)
            {
                for (int i = 0; i < tate; i++)
                    stage[i] = (int[])next_drop[i].Clone();
                x = next_x;y= next_y;
            }
            else
            {
                for (int i = 0; i < tate; i++)
                {
                    if (Array.IndexOf(stage[i], 2) != -1)
                    {
                        for (int j = Array.IndexOf(stage[i], 2); j != -1; j = Array.IndexOf(stage[i], 2, j + 1))
                        {
                            stage[i][j] = 1;
                        }
                    }
                }
                Linecheck();
                Newtetrimino();
                
            }
        }
    }


    IEnumerator Nyuuryokutaiki()
    {
        inputlock = true;
        yield return new WaitForSeconds(0.06f);
        inputlock = false;
    }

    void Newtetrimino()//2がない状態でしか呼ばない
    {
        for (int lin = 0; lin < 4; lin++) { mino[lin] = (int[])next_mino[lin].Clone(); }
        x = 8;
        y = 24;
        int randomIndex = UnityEngine.Random.Range(0, 7);
        for (int i = 0; i < 4; i++) next_mino[i] = (int[])mino_sample[randomIndex][i].Clone();
        holdlock = false;
        for (int j = 0; j < 4; j++)
        {
            for (int i = Array.IndexOf(mino[j], 2); i != -1; i = Array.IndexOf(mino[j], 2, i + 1))
            {
                if (gameover_checker = stage[y + j - 2][x + i - 1] == 1) break;
            }
            if (gameover_checker == true) 
            {
                if (gameOverText != null)
                {
                    // 2. 非表示にしていた文字を「キター！」と表示させる
                    gameOverText.SetActive(true);
                }
                break;
            }
        }   
    }
    void Controltetrimino(int action)
    {
        switch (action)
        {
            case 0: // 右
                next_x = x + 1;
                break;
            case 1: // 左
                next_x = x - 1;
                break;
            case 2:// ハードドロップ
                while (true)
                {
                    next_y = y;
                    next_y--;
                    Screan(stage_next);
                    for (int j = 0; j < tate; j++)
                    {
                        for (int i = Array.IndexOf(stage_next[j], 2); i != -1; i = Array.IndexOf(stage_next[j], 2, i + 1))
                        {
                            if (stage[j][i] == 1)
                            {
                                checker = false;
                            }
                        }
                    }
                    if (checker == true) { y = next_y; }
                    else
                    {
                        for (int i = 0; i < tate; i++) stage_next[i] = (int[])stage[i].Clone();
                        next_y = y; checker = true; break;
                    }
                }
                Screan(stage_next);
                for (int k = 0; k < tate; k++)
                {
                    for (int i = Array.IndexOf(stage_next[k], 2); i != -1; i = Array.IndexOf(stage_next[k], 2, i + 1))
                    {
                        stage_next[k][i] = 1;
                    }
                }
                for (int i = 0; i < tate; i++) stage[i] = (int[])stage_next[i].Clone();
                Linecheck();
                Newtetrimino();
                break;
            case 3:// 左回転
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        mino_temporary[3 - j][i] = mino[i][j];
                    }
                }
                for (int i = 0; i < 4; i++) remino[i] = (int[])mino_temporary[i].Clone();
                break;
            case 4:// 右回転
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        mino_temporary[j][3 - i] = mino[i][j];
                    }
                }
                for (int i = 0; i < 4; i++) remino[i] = (int[])mino_temporary[i].Clone();
                break;
            case 5:// ホールド
                if (hold[0][0] != 9)
                { 
                    for (int i = 0; i < 4; i++) hold_temporary[i] = (int[])hold[i].Clone();
                    for (int i = 0; i < 4; i++) hold[i] = (int[])mino[i].Clone();
                    for (int i = 0; i < 4; i++) mino[i] = (int[])hold_temporary[i].Clone();
                    x = 8; y = 24;
                }
                else
                {
                    for (int i = 0; i < 4; i++) hold[i] = (int[])mino[i].Clone();
                    for (int i=0;i<tate;i++)
                        for (int j = 0; j < yoko; j++) 
                            if(stage[i][j]==2) stage[i][j]=0;
                    Newtetrimino();
                }
                holdlock = true;
                break;
        }
        StartCoroutine(Nyuuryokutaiki());
    }

    void Screan(int[][] joutai)
    {
        for(int i = 0; i < tate; i++) for(int j = 0; j < yoko; j++) if (joutai[i][j] != 1) joutai[i][j] = 0;
        for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++)
        {
            {
                if (joutai[next_y+i-2][next_x+j-1] != 1) joutai[next_y + i - 2][next_x + j - 1] = remino[i][j];
                else if (remino[i][j] == 2){ joutai[next_y + i - 2][next_x + j - 1] = remino[i][j]; }
            }
        }
    }

    void Linecheck()//絶対2がない時しか呼ばない
    {
        for (int i = 4; i < tate; i++)
        {
            int line_checker = 0;
            for (int j = 3; j < 15; j++) { if (stage[i][j] == 1) line_checker++; }
            if (line_checker == 12) { for (int j = 4; j < 14; j++) { stage[i][j] = 0; } }
        }
        int k=3;int m = 0;
        while(true)
        {
            k++;
            while (k+m<tate)
            {
                int line_checker = 0;
                for (int g = 4; g < 14; g++) { if (stage[k + m][g] == 0) { line_checker++; } }
                if (line_checker == 10) { m++; }
                else { break; }
            }if(k+m>=tate) { break; }

            stage[k] = (int[])stage[k + m].Clone();
        }
        for (int atoshori = 0; atoshori < m; atoshori++) { for (int i = 4; i < 14; i++) stage[k+atoshori][i] = 0; }
    }
}


