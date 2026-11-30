using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CorrezioneEsame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<Thread> commissari = new List<Thread>() { };
        List<int> compitoStudenti = new List<int>() { };
        List<int> votoStudente = new List<int>() { };

        private void btnStart_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            for(int i = 0; i < nudStudenti.Value; i++)
            {
                compitoStudenti.Add(0);
            }

            for (int i = 0; i < nudCommisari.Value; i++)
            {
                commissari.Add(new Thread(() => Correggi(rnd)));
            }

            foreach(var i in commissari)
            {
                i.Start();
            }


            Thread t = new Thread(() => DisplayMedia());
            t.Start();


        }
        
        void DisplayMedia()
        {
            float media = 0;
            Thread t = new Thread(() => { media = CalcoloMedia(); });
            t.Start();
            t.Join();
            Invoke(new Action(() =>
            {
                lblMedia.Text = Math.Round(media,2).ToString();
            }
            ));
            
        }

        void Correggi(Random randomizer)
        {
            while(compitoStudenti.Count > 0)
            {
                compitoStudenti.Remove(compitoStudenti[compitoStudenti.Count - 1]);
                Thread.Sleep(randomizer.Next(100, 500));
                int voto = randomizer.Next(0, 21);
                votoStudente.Add(voto);
                Invoke(new Action(() => 
                {
                    lstView.Items.Add(voto);
                }
                ));
            }
        }

        float CalcoloMedia()
        {
            foreach (var i in commissari)
            {
                i.Join();
            }

            return (float)votoStudente.Average();
            
        }


    }
}
