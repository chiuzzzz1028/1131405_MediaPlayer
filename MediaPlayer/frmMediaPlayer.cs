using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaPlayer
{
    public partial class frmMediaPlayer : Form
    {
        public frmMediaPlayer()
        {
            InitializeComponent();
        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "WMV files (*.wmv)|*.wmv|MP4 files(*.mp4) | *.mp4 | AVI files(*.avi) | *.avi | All files(*.*) | *.* ";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                wmpVideo.URL = ofd.FileName;
                wmpVideo.Ctlcontrols.stop();//stop

                this.btnPlay.Enabled = true;
                this.btnPause.Enabled = true;
                this.btnStop.Enabled = true;

                // 顯示成功載入與檔案名稱的提示視窗
                string message = $"影片載入成功！\n檔案名稱：{ofd.SafeFileName}\n\n勇者啊，請按下「播放」鍵開始觀看吧！";
                MessageBox.Show(message, "系統提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.play();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.pause();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.stop();
        }

        private void frmMediaPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("勇者確定要離開媒體播放器嗎？", "確認離開", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
