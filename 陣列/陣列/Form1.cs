using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 陣列
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
  
        }
        string[] song = new string[] { "残酷な天使のテーゼ", "Stay With Me", "千本桜", "Loveit", "ラブ・ドラマティック" };
        string[] singer = new string[] { "高橋洋子", "松原美紀", "黑兔P", "LOLUET", "鈴木雅之" };
        string[] no = new string[] { "一", "二", "三", "四", "五" };
        private void button1_Click(object sender, EventArgs e)
        {
            string[] no2 = new string[5];
            no.CopyTo(no2, 0); // 將song陣列的資料 全部複製一份到song2陣列
            Array.Sort(no, song);
            Array.Sort(no2, singer);
            string msg = "排名\t歌手\t歌曲" + Environment.NewLine;
            for (int i = 0; i < song.Length; i++)
            {
                msg += $"{no[i]}\t{singer[i]}\t{song[i]}" + Environment.NewLine;
            }
            textBox1.Text = msg;
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[] song2 = new string[song.Length];
            song.CopyTo(song2, 0); // 將song陣列的資料 全部複製一份到song2陣列
            Array.Sort(song, no);
            Array.Sort(song2, singer);
            string msg = "排名\t歌手\t歌曲" + Environment.NewLine;
            for (int i = 0; i < song.Length; i++)
            {
                msg += $"{no[i]}\t{singer[i]}\t{song[i]}" + Environment.NewLine;
            }
            textBox1.Text = msg;
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string search = textBox2.Text;
            string msg = $"找不到{search}";
            int index = Array.IndexOf(no, search);
            //當index找不到時 為-1
            if (index >= 0)
            {
                msg = "排名\t歌手\t歌曲" + Environment.NewLine;
                while (index >= 0) //只要index>=0就一直執行此迴圈
                {
                    msg += $"{no[index]}\t{singer[index]}\t{song[index]}" + Environment.NewLine;
                    index = Array.IndexOf(no, search, index + 1);
                }
            }
            MessageBox.Show(msg, "查詢結果"); //查詢結果為msgbox的title
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            string[] singer2 = new string[singer.Length];
            singer.CopyTo(singer2, 0); // 將song陣列的資料 全部複製一份到song2陣列
            Array.Sort(singer, no);
            Array.Sort(singer2, song);
            string msg = "排名\t歌手\t歌曲" + Environment.NewLine;
            for (int i = 0; i < song.Length; i++)
            {
                msg += $"{no[i]}\t{singer[i]}\t{song[i]}" + Environment.NewLine;
            }
            textBox1.Text = msg;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text ="";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string search = textBox2.Text;
            string msg = $"找不到{search}";
            int index = Array.IndexOf(song, search);
            //當index找不到時 為-1
            if (index >= 0)
            {
                msg = "排名\t歌手\t歌曲" + Environment.NewLine;
                while (index >= 0) //只要index>=0就一直執行此迴圈
                {
                    msg += $"{no[index]}\t{singer[index]}\t{song[index]}" + Environment.NewLine;
                    index = Array.IndexOf(song, search, index + 1);
                }
            }
            MessageBox.Show(msg, "查詢結果"); //查詢結果為msgbox的title
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string search = textBox2.Text;
            string msg = $"找不到{search}";
            int index = Array.IndexOf(singer, search);
            //當index找不到時 為-1
            if (index >= 0)
            {
                msg = "排名\t歌手\t歌曲" + Environment.NewLine;
                while (index >= 0) //只要index>=0就一直執行此迴圈
                {
                    msg += $"{no[index]}\t{singer[index]}\t{song[index]}" + Environment.NewLine;
                    index = Array.IndexOf(singer, search, index + 1);
                }
            }
            MessageBox.Show(msg, "查詢結果"); //查詢結果為msgbox的title
        }
    }
}
