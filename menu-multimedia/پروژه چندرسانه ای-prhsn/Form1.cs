using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace پروژه_چندرسانه_ای_prhsn
{
    public partial class Form1 : Form
    {
        System.Media.SoundPlayer player;
        int h, w;
        public Form1()
        {
            InitializeComponent();
        }

        private void حیواناتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox9.Visible = false;
            panel1.Visible = true;
            pictureBox1.Image = Image.FromFile(@"images\panda.jpg");
            pictureBox2.Image = Image.FromFile(@"images\peacock.jpg");
            pictureBox3.Image = Image.FromFile(@"images\koala.jpeg");
            pictureBox4.Image = Image.FromFile(@"images\fox.jpg");
            pictureBox5.Image = Image.FromFile(@"images\lion.jpg");
            pictureBox6.Image = Image.FromFile(@"images\penguin.jpg");
            pictureBox7.Image = Image.FromFile(@"images\whale.jpg");
            pictureBox8.Image = Image.FromFile(@"images\tighi.jpg");
            lblTitle.Text = حیواناتToolStripMenuItem.Text;
            textBox1.Text = "زیست‌بوم یا زیمان به مناطق زندگی تمام گیاهان، جانوران و سایر موجودات با شرایط طبیعی محیط در یک منطقه ویژه گفته می‌شود یک زیمان با انواع حیات جانوری مشخص با توجه به موقعیت، شرایط آب وهوایی، عرض جغرافیایی و ارتفاع تعیین می‌شود.";
        }

        private void رنگزمینهToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            panel1.BackColor = colorDialog1.Color;
        }

        private void رنگکادرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            label1.BackColor = colorDialog1.Color;
            label2.BackColor = colorDialog1.Color;
            label3.BackColor = colorDialog1.Color;
            label4.BackColor  = colorDialog1.Color;
        }

        private void طبیعتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox9.Visible = false;
            panel1.Visible = true;
            pictureBox1.Image = Image.FromFile(@"images\fire.jpg");
            pictureBox2.Image = Image.FromFile(@"images\jungle.jpg");
            pictureBox3.Image = Image.FromFile(@"images\lake.jpg");
            pictureBox4.Image = Image.FromFile(@"images\thunder.jpg");
            pictureBox5.Image = Image.FromFile(@"images\gol.jpg");
            pictureBox6.Visible = false;
            pictureBox7.Image = Image.FromFile(@"images\tofan.jpg");
            pictureBox8.Visible = false;
            lblTitle.Text = طبیعتToolStripMenuItem.Text ;
            textBox1.Text = "سطح کرهٔ زمین به ۴ بخش تقسیم می‌شود که عبارت‌اند از : سنگ‌کره (لیتوسفر)، آب‌کره (هیدروسفر)، هواکره (اتمسفر) و بیوسفر. بعضی از دانشمندان یخ‌کره را نیز جزء این تقسیم‌بندی می‌دانند. هر کدام شامل اکوسیستم‌هایی هستند";
            
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            PictureBox p=(PictureBox)sender;
            p.Width*= 2;
            p.Height*= 2;
            p.BringToFront();
        }

        private void محیطزیستToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox9.Image =Image .FromFile (@"images\pic1.jpg");
        }

        private void music1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\song1.wav");
            player.Play();
            music1ToolStripMenuItem.Checked = true;
            music2ToolStripMenuItem.Checked = false;
            music3ToolStripMenuItem.Checked = false;
            music4ToolStripMenuItem.Checked = false;

        }

        private void music2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\song2.wav");
            player.Play();
            music1ToolStripMenuItem.Checked = false;
            music2ToolStripMenuItem.Checked = true ;
            music3ToolStripMenuItem.Checked = false;
            music4ToolStripMenuItem.Checked = false;
        }

        private void music3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\song3.wav");
            player.Play();
            music1ToolStripMenuItem.Checked = false;
            music2ToolStripMenuItem.Checked = false;
            music3ToolStripMenuItem.Checked = true ;
            music4ToolStripMenuItem.Checked = false;
        }

        private void music4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\song4.wav");
            player.Play();
            music1ToolStripMenuItem.Checked = false;
            music2ToolStripMenuItem.Checked = false;
            music3ToolStripMenuItem.Checked = false;
            music4ToolStripMenuItem.Checked = true ;
        }

        private void توقفموسیقیToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player.Stop();
        }

        private void خروجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ارتباطباماToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = false ;
            pictureBox9.Visible = true;
            pictureBox9.Image = Image.FromFile(@"images\ارتباط با ما.jpg");
            pictureBox9.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            w = pictureBox1.Width;
            h = pictureBox1.Height;
        }

        private void آبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox9.Visible = false;
            panel1.Visible = true;
            pictureBox1.Image = Image.FromFile(@"images\water1.jpg");
            pictureBox2.Image = Image.FromFile(@"images\water2.jpg");
            pictureBox3.Image = Image.FromFile(@"images\water3.jpg");
            pictureBox4.Image = Image.FromFile(@"images\water4.jpg");
            pictureBox5.Image = Image.FromFile(@"images\water5.jpg");
            pictureBox6.Image = Image.FromFile(@"images\water6.jpg");
            pictureBox7.Image = Image.FromFile(@"images\water7.jpg");
            pictureBox8.Image = Image.FromFile(@"images\water8.jpg");
            lblTitle.Text = آبToolStripMenuItem.Text;
            textBox1.Text = "آلودگی توسط فلزات سنگین چون جیوه، آرسنیک، سرب و روی نیز که حاصل از فعالیت کارخانه‌هامیباشد و جان بسیاری از جانوران و نیز انسان را تهدید می‌کند. ";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void فونتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            textBox1 .Font = fontDialog1.Font;
            label5.Font = fontDialog1.Font;
        }

        private void خاکToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            pictureBox9.Visible = true;
            pictureBox9.Image = Image.FromFile(@"images\khak.jpg");
        }

        private void هواToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            pictureBox9.Visible = true;
            pictureBox9.Image = Image.FromFile(@"images\hava.jpg");
        }

        private void زیستبومToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            pictureBox9.Visible = true;
            pictureBox9.Image = Image.FromFile(@"images\zistbom.jpg");
        }

        private void عواملتخریبToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            panel1.Visible = false;
            pictureBox9.Visible = true;
            pictureBox9.Image = Image.FromFile(@"images\takhrib.jpg");
        }

        private void سوزاندنوقطعدرختانToolStripMenuItem_MouseEnter(object sender, EventArgs e)
        {
            pictureBox9.Image = Image.FromFile(@"images\تخریب محیط.jpg");

        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            //if ( حیواناتToolStripMenuItem.Selected)
            //{
            //    player = new System.Media.SoundPlayer(@"musics\panda.wav");
            //    player.Play();
            //}
        }

        private void چالشهاToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox9.Visible = false;
            panel1.Visible = true;
            pictureBox1.Image = Image.FromFile(@"images\chalesh1.jpg");
            pictureBox2.Image = Image.FromFile(@"images\chalesh2.jpg");
            pictureBox3.Image = Image.FromFile(@"images\chalesh3.jpg");
            pictureBox4.Image = Image.FromFile(@"images\chalesh4.jpg");
            pictureBox5.Image = Image.FromFile(@"images\chalesh5.jpg");
            pictureBox6.Image = Image.FromFile(@"images\chalesh6.jpg");
            pictureBox7.Image = Image.FromFile(@"images\chalesh7.jpg");
            pictureBox8.Image = Image.FromFile(@"images\chalesh8.jpg");
            lblTitle.Text = چالشهاToolStripMenuItem .Text;
            textBox1.Text = "و اندک جایی سبز ...  برای تنفس ذهن";
        }

        private void دربارهماToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void pandaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\panda.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = true;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void peacockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\peacock.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = true;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void koalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\koala.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = true;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void foxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\fox.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void lionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\lion.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = true;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void penguinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\penguin.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = true;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void whaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\whale.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = true;
            joojeTiqiToolStripMenuItem.Checked = false;
        }

        private void joojeTiqiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\tighi.wav");
            player.Play();
            pandaToolStripMenuItem.Checked = false;
            peacockToolStripMenuItem.Checked = false;
            koalaToolStripMenuItem.Checked = false;
            foxToolStripMenuItem.Checked = false;
            lionToolStripMenuItem.Checked = false;
            penguinToolStripMenuItem.Checked = false;
            whaleToolStripMenuItem.Checked = false;
            joojeTiqiToolStripMenuItem.Checked = true;
        }

        private void fireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\fire.wav");
            player.Play();
            fireToolStripMenuItem.Checked = true;
            jungleToolStripMenuItem.Checked = false;
            lakeToolStripMenuItem.Checked = false;
            thunderToolStripMenuItem.Checked = false;
        }

        private void jungleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\jungle.wav");
            player.Play();
            fireToolStripMenuItem.Checked = false;
            jungleToolStripMenuItem.Checked = true;
            lakeToolStripMenuItem.Checked = false;
            thunderToolStripMenuItem.Checked = false;
        }

        private void lakeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\lake.wav");
            player.Play();
            fireToolStripMenuItem.Checked = false;
            jungleToolStripMenuItem.Checked = false;
            lakeToolStripMenuItem.Checked = true;
            thunderToolStripMenuItem.Checked = false;
        }

        private void thunderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            player = new System.Media.SoundPlayer(@"musics\thunder.wav");
            player.Play();
            fireToolStripMenuItem.Checked = false;
            jungleToolStripMenuItem.Checked = false;
            lakeToolStripMenuItem.Checked = false;
            thunderToolStripMenuItem.Checked = true;
        }

        private void informatinUsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label5.BackColor = Color.LightCyan;
            label5.Visible = true;
            panel1.Visible = false;
            pictureBox9.Visible = false;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            PictureBox p=(PictureBox )sender;
            p.Width = w;
            p.Height = h;
        }
    }
}
