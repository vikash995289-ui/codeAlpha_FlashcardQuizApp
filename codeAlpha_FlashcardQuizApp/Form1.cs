using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace codeAlpha_FlashcardQuizApp
{
    public partial class Form1 : Form
    {
        class Flashcard
        {
            public string Question { get; set; }
            public string Answer { get; set; }
        }

        List<Flashcard> cards = new List<Flashcard>()
        {
            new Flashcard { Question = "What is the capital of Tamil Nadu?", Answer = "Chennai" },
            new Flashcard { Question = "What is 10 + 15?", Answer = "25" },
            new Flashcard { Question = "What is the primary color of the sky?", Answer = "Blue" }
        };

        int currentIndex = 0;
        Label lblQuestion;
        Label lblAnswer;
        Button btnShow;
        Button btnNext;
        Button btnPrev;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            ShowCard();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        void SetupUI()
        {
            this.Text = "Flashcard Quiz App";
            this.Size = new System.Drawing.Size(400, 300);

            lblQuestion = new Label { Location = new System.Drawing.Point(30, 30), AutoSize = true, Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold) };
            lblAnswer = new Label { Location = new System.Drawing.Point(30, 80), AutoSize = true, Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Italic) };

            btnShow = new Button { Text = "Show Answer", Location = new System.Drawing.Point(30, 140), Size = new System.Drawing.Size(100, 35) };
            btnPrev = new Button { Text = "Previous", Location = new System.Drawing.Point(140, 140), Size = new System.Drawing.Size(80, 35) };
            btnNext = new Button { Text = "Next", Location = new System.Drawing.Point(230, 140), Size = new System.Drawing.Size(80, 35) };

            btnShow.Click += (s, e) => { lblAnswer.Text = cards[currentIndex].Answer; };
            btnNext.Click += (s, e) => { if (currentIndex < cards.Count - 1) { currentIndex++; ShowCard(); } };
            btnPrev.Click += (s, e) => { if (currentIndex > 0) { currentIndex--; ShowCard(); } };

            this.Controls.Add(lblQuestion);
            this.Controls.Add(lblAnswer);
            this.Controls.Add(btnShow);
            this.Controls.Add(btnPrev);
            this.Controls.Add(btnNext);
        }

        void ShowCard()
        {
            lblQuestion.Text = "Q: " + cards[currentIndex].Question;
            lblAnswer.Text = "";
        }
    }
}