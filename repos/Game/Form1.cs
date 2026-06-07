using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using System.Reflection;
using System.IO;


namespace Game
{
    public partial class Form1 : Form
    {
        PictureBox player = new PictureBox();
        List<PictureBox> bananas = new List<PictureBox>();
        List<PictureBox> barrels = new List<PictureBox>();

        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        Random rand = new Random();

        bool jumping = false;
        int velocityY = 0;
        int gravity = 2;

        bool goLeft = false;
        bool goRight = false;

        int score = 0;
        int bananaCooldown = 0;

        Image LoadImage(string fileName)
        {
            var asm = Assembly.GetExecutingAssembly();
            var resourceName = "Game." + fileName;

            using (Stream stream = asm.GetManifestResourceStream(resourceName))
            {
                return Image.FromStream(stream);
            }
        }

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            this.DoubleBuffered = true;
            this.BackColor = Color.ForestGreen;
            this.KeyPreview = true;

            this.BackgroundImage = LoadImage("background.png");
            this.BackgroundImageLayout = ImageLayout.Stretch;

            this.KeyDown += KeyDownEvent;
            this.KeyUp += KeyUpEvent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.Icon = new Icon(
    Assembly.GetExecutingAssembly()
        .GetManifestResourceStream("Game.monkey.ico")
);



            //vypalovacka
            InitializeComponent();
            var asm = Assembly.GetExecutingAssembly();

            Stream stream = asm.GetManifestResourceStream("Game.ost.wav");

            SoundPlayer music = new SoundPlayer(stream);
            music.PlayLooping();



            
      

            music.PlayLooping();

            InitGame();
        }





        

        void InitGame()
        {
            // hrač
            player = new PictureBox();
            player.Image = LoadImage("monkey.png");



            player.SizeMode = PictureBoxSizeMode.StretchImage;
            player.Width = 100;
            player.Height = 100;
            player.Left = 100;
            player.Top = 300;
            player.BackColor = Color.Transparent;
            player.Parent = this;
            player.SizeMode = PictureBoxSizeMode.StretchImage;

            this.Controls.Add(player);
            player.BringToFront();
            this.Controls.Add(player);

            // interval
            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        void GameLoop(object sender, EventArgs e)
        {



            //strany
            if (goLeft) player.Left -= 5;
            if (goRight) player.Left += 5;

            // skok
            player.Top += velocityY;

            if (jumping)
                velocityY += gravity;

            if (player.Top >= 300)
            {
                player.Top = 300;
                jumping = false;
                velocityY = 0;
            }

            // banan počet
            bananaCooldown--;

            if (bananaCooldown <= 0)
            {
                SpawnBanana();
                bananaCooldown = 80; 
            }

            // banan dopad
            for (int i = bananas.Count - 1; i >= 0; i--)
            {
                bananas[i].Top += 5;

                if (bananas[i].Bounds.IntersectsWith(player.Bounds))
                {
                    score++;
                    this.Controls.Remove(bananas[i]);
                    bananas.RemoveAt(i);
                }
                else if (bananas[i].Top > 450)
                {
                    this.Controls.Remove(bananas[i]);
                    bananas.RemoveAt(i);
                }
            }

           

            this.Text = "banánků: " + score;
        }

        void SpawnBanana()
        {
            PictureBox b = new PictureBox();

            b.Image = LoadImage("banana.png");

            b.BackColor = Color.Transparent;
            b.SizeMode = PictureBoxSizeMode.StretchImage;
            b.Parent = this;

            b.Width = 60;
            b.Height = 60;
            b.Left = rand.Next(50, 700);
            b.Top = 0;

            bananas.Add(b);
            this.Controls.Add(b);
        }





        //zmačknuti klavesy
        void KeyDownEvent(object sender, KeyEventArgs e)
        {
            // skok klavesa
            if (e.KeyCode == Keys.Space && !jumping)
            {
                jumping = true;
                velocityY = -15;
            }

            // strany klavesa
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
                goLeft = true;

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
                goRight = true;
        }




        //pusteni klavesy
        void KeyUpEvent(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
                goLeft = false;

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
                goRight = false;
        }

     





        
    }
}