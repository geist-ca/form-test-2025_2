using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form_Test
{
    public partial class Form1 : Form
    {
        // constをつけると初期化時にのみ値の変更が可能になる
        
        /// <summary>
        /// ボタンの横幅
        /// </summary>
        const int BUTTON_SIZE_X = 100;
        /// <summary>
        /// ボタンの縦
        /// </summary>
        const int BUTTON_SIZE_Y = 100;

        /// <summary>
        /// ボタンが横に何個並ぶか
        /// </summary>
        const int BOARD_SIZE_X = 3;
        /// <summary>
        /// ボタンが縦に何個並ぶか
        /// </summary>
        const int BOARD_SIZE_Y = 3;

        /// <summary>
        /// TestButtonの二次元配列
        /// </summary>
        private TestButton[,] _buttonArray;
        
        public Form1()
        {
            InitializeComponent();
            
            //_buttonArrayの初期化
            _buttonArray = new TestButton[BOARD_SIZE_Y, BOARD_SIZE_X];

            for (int i = 0; i < BOARD_SIZE_X; i++)
            {
                for (int j = 0; j < BOARD_SIZE_Y; j++)
                {
                    // インスタンスの生成
                    TestButton testButton =
                        new TestButton(
                            this,
                            i, j,
                            new Size(BUTTON_SIZE_X, BUTTON_SIZE_Y),
                            "");

                    // 配列にボタンの参照を追加
                    _buttonArray[j, i] = testButton;

                    // コントロールにボタンを追加
                    Controls.Add(testButton);
                }
            }
            RandomizeButtons();
        }
        /// <summary>
        /// TestButtonを取得する関数
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public TestButton GetTestButton(int x, int y)
        {
            // 配列外参照対策
            if (x < 0 || x >= BOARD_SIZE_X) return null;
            if (y < 0 || y >= BOARD_SIZE_Y) return null;

            return _buttonArray[y, x];
        }

       
        // Form1.cs のクラスフィールド
        private readonly Random _rand = new Random();

        // ランダム化メソッド
        public void RandomizeButtons()
        {
            for (int y = 0; y < BOARD_SIZE_Y; y++)
            {
                for (int x = 0; x < BOARD_SIZE_X; x++)
                {
                    bool on = _rand.Next(2) == 0; // 50% の確率で true
                    _buttonArray[x, y].SetEnable(on);
                }
            }
        }

        /// <summary>
        /// 🔹 クリア判定：全てのボタンが同じ状態ならクリア
        /// </summary>
        public void CheckClear()
        {
            bool firstState = _buttonArray[0, 0].IsOn;

            for (int y = 0; y < BOARD_SIZE_Y; y++)
            {
                for (int x = 0; x < BOARD_SIZE_X; x++)
                {
                    if (_buttonArray[y, x].IsOn != firstState)
                    {
                        return; // 一つでも違えば未クリア
                    }
                }
            }
            MessageBox.Show(" クリア！ ", "おめでとう", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 自動生成
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("クリック");
        }
    }
}
