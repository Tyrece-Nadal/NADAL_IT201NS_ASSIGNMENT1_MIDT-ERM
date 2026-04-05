using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NADAL_IT201NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
       
        private readonly Dictionary<string, TextBox> _scoreBoxes = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, TextBox> _totalBoxes = new Dictionary<string, TextBox>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            BuildPrelimOrMidtermLayout(grpPrelim, "Prelim");
            BuildPrelimOrMidtermLayout(grpMidterm, "Midterm");
            BuildFinalsLayout(grpFinals, "Finals");
        }

        private void BuildPrelimOrMidtermLayout(GroupBox container, string prefix)
        {
            

            var sections = new[]
            {
                new { Title = "Class Performance (6)", Key = "Class" , Count = 6 },
                new { Title = "Laboratory Exercise (4)", Key = "LabEx", Count = 4 },
                new { Title = "Quizzes (3)", Key = "Quiz", Count = 3 },
                new { Title = "Lab Exam (2)", Key = "LabExam", Count = 2 },
                new { Title = "Written Exam (1)", Key = "Written", Count = 1 }
            };

            int startX = 10;
            int startY = 20;
            int grpWidth = 140;
            int gap = 6;

            for (int s = 0; s < sections.Length; s++)
            {
                var sec = sections[s];
                var gb = new GroupBox
                {
                    Text = sec.Title,
                    Location = new Point(startX + s * (grpWidth + gap), startY),
                    Size = new Size(grpWidth, container.Height - 40)
                };

                
                for (int i = 0; i < sec.Count; i++)
                {
                    string assessName = $"{prefix}_{sec.Key}_{i + 1}";
                    var lbl = new Label
                    {
                        Text = $"A{i + 1}",
                        Location = new Point(6, 18 + i * 26),
                        Size = new Size(28, 20)
                    };

                    var txtScore = new TextBox
                    {
                        Name = $"txt{assessName}_Score",
                        Location = new Point(36, 16 + i * 26),
                        Size = new Size(40, 20)
                    };

                    var txtTotal = new TextBox
                    {
                        Name = $"txt{assessName}_Total",
                        Location = new Point(82, 16 + i * 26),
                        Size = new Size(40, 20)
                    };
    
                    gb.Controls.Add(lbl);
                    gb.Controls.Add(txtScore);
                    gb.Controls.Add(txtTotal);

                    _scoreBoxes.Add(txtScore.Name, txtScore);
                    _totalBoxes.Add(txtTotal.Name, txtTotal);
                }

                container.Controls.Add(gb);
            }
        }

        private void BuildFinalsLayout(GroupBox container, string prefix)
        {
            
            var sections = new[]
            {
                new { Title = "Class Performance (6)", Key = "Class" , Count = 6 },
                new { Title = "Laboratory Exercise (4)", Key = "LabEx", Count = 4 },
                new { Title = "Quizzes (3)", Key = "Quiz", Count = 3 },
                new { Title = "Final Project (2)", Key = "FinalProject", Count = 2 }, 
                new { Title = "Written Exam (1)", Key = "Written", Count = 1 }
            };

            int startX = 10;
            int startY = 20;
            int grpWidth = 140;
            int gap = 6;

            for (int s = 0; s < sections.Length; s++)
            {
                var sec = sections[s];
                var gb = new GroupBox
                {
                    Text = sec.Title,
                    Location = new Point(startX + s * (grpWidth + gap), startY),
                    Size = new Size(grpWidth, container.Height - 40)
                };

                for (int i = 0; i < sec.Count; i++)
                {
                    string assessName = $"{prefix}_{sec.Key}_{i + 1}";
                    var lbl = new Label
                    {
                        Text = $"A{i + 1}",
                        Location = new Point(6, 18 + i * 26),
                        Size = new Size(28, 20)
                    };

                    var txtScore = new TextBox
                    {
                        Name = $"txt{assessName}_Score",
                        Location = new Point(36, 16 + i * 26),
                        Size = new Size(40, 20)
                    };

                    var txtTotal = new TextBox
                    {
                        Name = $"txt{assessName}_Total",
                        Location = new Point(82, 16 + i * 26),
                        Size = new Size(40, 20)
                    };

                    gb.Controls.Add(lbl);
                    gb.Controls.Add(txtScore);
                    gb.Controls.Add(txtTotal);

                    _scoreBoxes.Add(txtScore.Name, txtScore);
                    _totalBoxes.Add(txtTotal.Name, txtTotal);
                }

                container.Controls.Add(gb);
            }
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                // Compute Prelim
                double prelim = ComputePeriod("Prelim",
                    new[]
                    {
                        new { Key = "Class", Weight = 0.10, Count = 6 },
                        new { Key = "LabEx", Weight = 0.10, Count = 4 },
                        new { Key = "Quiz", Weight = 0.20, Count = 3 },
                        new { Key = "LabExam", Weight = 0.20, Count = 2 },
                        new { Key = "Written", Weight = 0.40, Count = 1 }
                    });

                txtPrelimTotal.Text = prelim.ToString("F2");

                // Compute Midterm 
                double midterm = ComputePeriod("Midterm",
                    new[]
                    {
                        new { Key = "Class", Weight = 0.10, Count = 6 },
                        new { Key = "LabEx", Weight = 0.10, Count = 4 },
                        new { Key = "Quiz", Weight = 0.20, Count = 3 },
                        new { Key = "LabExam", Weight = 0.20, Count = 2 },
                        new { Key = "Written", Weight = 0.40, Count = 1 }
                    });

                txtMidtermTotal.Text = midterm.ToString("F2");

                // Compute Finals 
                double finals = ComputePeriod("Finals",
                    new[]
                    {
                        new { Key = "Class", Weight = 0.05, Count = 6 },
                        new { Key = "LabEx", Weight = 0.10, Count = 4 },
                        new { Key = "Quiz", Weight = 0.20, Count = 3 },
                        new { Key = "FinalProject", Weight = 0.25, Count = 2 }, 
                        new { Key = "Written", Weight = 0.40, Count = 1 }
                    });

                txtFinalsTotal.Text = finals.ToString("F2");

                // Final grade average of three periods
                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for scores and totals.");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total cannot be zero.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        
        private double ComputePeriod(string periodPrefix, dynamic[] groups)
        {
            double periodTotal = 0.0;

            
            for (int g = 0; g < groups.Length; g++)
            {
                string key = groups[g].Key;
                int count = groups[g].Count;
                double weight = (double)groups[g].Weight;

                double groupSum = 0.0;

                for (int i = 0; i < count; i++)
                {
                    string scoreName = $"txt{periodPrefix}_{key}_{i + 1}_Score";
                    string totalName = $"txt{periodPrefix}_{key}_{i + 1}_Total";

                    
                    if (!_scoreBoxes.ContainsKey(scoreName) || !_totalBoxes.ContainsKey(totalName))
                    {
                        
                        continue;
                    }

                    string sScore = _scoreBoxes[scoreName].Text.Trim();
                    string sTotal = _totalBoxes[totalName].Text.Trim();

                   
                    if (string.IsNullOrEmpty(sScore) || string.IsNullOrEmpty(sTotal))
                    {
                        throw new FormatException("Empty score or total detected. Please fill all fields.");
                    }

                    double score;
                    double total;
                    
                    try
                    {
                        score = double.Parse(sScore);
                        total = double.Parse(sTotal);
                    }
                    catch (FormatException)
                    {
                        throw; 
                    }

                    
                    if (score < 0 || total < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        throw new FormatException("Negative values not allowed.");
                    }

                    if (total == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        throw new DivideByZeroException();
                    }

                    if (score > total)
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        throw new FormatException("Score greater than total.");
                    }

                    
                    double percentage = (score / total) * 60.0 + 40.0;
                    groupSum += percentage;
                }

                
                if (count > 0)
                {
                    double groupAverage = groupSum / count;
                    periodTotal += groupAverage * weight;
                }
            }

            return periodTotal;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all textboxes
            foreach (var tb in _scoreBoxes.Values)
            {
                tb.Text = string.Empty;
            }

            foreach (var tb in _totalBoxes.Values)
            {
                tb.Text = string.Empty;
            }

            txtPrelimTotal.Text = string.Empty;
            txtMidtermTotal.Text = string.Empty;
            txtFinalsTotal.Text = string.Empty;
            txtFinalGrade.Text = string.Empty;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Confirm exit 
            if (MessageBox.Show("Are you sure you want to exit?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (this.Parent == null)
                {
                    Application.Exit();
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}
