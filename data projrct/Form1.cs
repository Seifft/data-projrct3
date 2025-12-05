using data_projrct;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace data_projrct
{
    public partial class form1 : Form
    {
        int total = 0;
       
        

        private List<Word> wordsList = new List<Word>();
        
        Queue<Word> revisionQueue = new Queue<Word>();

       public Stack<operation> undoStack = new Stack<operation>();
        public Stack<Word> redoStack = new Stack<Word>();
        public form1()
        {
            InitializeComponent();
            dgvword.AutoGenerateColumns = false;

        }

        private void btnaddword_Click(object sender, EventArgs e)
        {

            DataGridViewEvents.AddDataGridView(wordsList, txtwordadd, txtdefinition, dgvword, undoStack);
             total = wordsList.Count;
            //lbltotalwords.Text = $"Total Words: {total}";
            txttotalwords.Text = total.ToString();

        }

        private void form1_Load(object sender, EventArgs e)
        {
            dgvword.AutoGenerateColumns = false;
            dgvword.CellValueChanged += dgvword_CellValueChanged;
            dgvword.CurrentCellDirtyStateChanged += dgvword_CurrentCellDirtyStateChanged;

        }

        private void btndeleteword_Click(object sender, EventArgs e)
        {



            DataGridViewEvents.DeleteDataGridView(wordsList, dgvword, redoStack);
             total = wordsList.Count;
            //lbltotalwords.Text = $"Total Words: {total}";
            txttotalwords.Text = total.ToString();

        }




        private void dgvword_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            DataGridViewEvents.CellClickDataGridView(wordsList, txtwordadd, txtdefinition, dgvword, e);
        }

        private void btneditword_Click(object sender, EventArgs e)
        {


            DataGridViewEvents.EditDataGridView(wordsList, txtwordadd, txtdefinition, dgvword, undoStack);
        }

        private void btnsearchword_Click(object sender, EventArgs e)
        {

            DataGridViewEvents.SearchDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);


        }

        private void dgvword_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvword.IsCurrentCellDirty)
                dgvword.EndEdit();
        }

        private void dgvword_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // الحصول على الكلمة
            string wordText = dgvword.Rows[e.RowIndex].Cells["colword"].Value.ToString();

            // ===== Favorite Column =====
            if (dgvword.Columns[e.ColumnIndex].Name == "colfavorite")
            {
                bool isFav = (bool)dgvword.Rows[e.RowIndex].Cells["colfavorite"].Value;

                if (isFav)
                {
                    if (!listBoxFavorites.Items.Contains(wordText))
                        listBoxFavorites.Items.Add(wordText);
                }
                else
                {
                    listBoxFavorites.Items.Remove(wordText);
                }
            }

            // ===== Review Column =====
            if (dgvword.Columns[e.ColumnIndex].Name == "colreview")
            {
                bool isReview = (bool)dgvword.Rows[e.RowIndex].Cells["colreview"].Value;

                if (isReview)
                {
                    if (!listBoxReviewQueue.Items.Contains(wordText))
                        listBoxReviewQueue.Items.Add(wordText);
                }
                else
                {
                    listBoxReviewQueue.Items.Remove(wordText);
                }
            }
        }

        private void btnremovefav_Click(object sender, EventArgs e)
        {
            if (listBoxFavorites.SelectedItem != null)
            {
                string selectedWord = listBoxFavorites.SelectedItem.ToString();
                
                foreach (DataGridViewRow row in dgvword.Rows)
                {
                    if (row.Cells["colword"].Value.ToString() == selectedWord)
                    {
                        row.Cells["colfavorite"].Value = false;
                        break;
                    }
                }
            }
        }

        private void btnclearfev_Click(object sender, EventArgs e)
        {


            foreach (DataGridViewRow row in dgvword.Rows)
            {

                var value = row.Cells["colfavorite"].Value;
                if (value is bool && (bool)value == true)
                {
                    row.Cells["colfavorite"].Value = false;
                }

            }

        }

        private void btnstart_Click(object sender, EventArgs e)
        {


            revisionQueue.Clear();
            dgvReview.Rows.Clear();

            foreach (var item in listBoxReviewQueue.Items)
            {
                string wordText = item.ToString();

                Word wordToReview = wordsList.FirstOrDefault(w => w.Text == wordText);

                if (wordToReview != null)
                {
                    revisionQueue.Enqueue(wordToReview);
                }
            }

            MessageBox.Show($"Revision queue prepared successfully. Total words: {revisionQueue.Count}", "Start Revision");

            // btnNextWord.Enabled = true;
            // btnStartRevision.Enabled = false;



        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (revisionQueue.Count > 0)
            {
                Word currentWord = revisionQueue.Dequeue();

                int rowIndex = dgvReview.Rows.Add();

                dgvReview.Rows[rowIndex].Cells["colwordrev"].Value = currentWord.Text;
                dgvReview.Rows[rowIndex].Cells["coldefrev"].Value = currentWord.Definition;

                if (dgvReview.Rows.Count > 0)
                {
                    dgvReview.FirstDisplayedScrollingRowIndex = dgvReview.Rows.Count - 1;
                }

                listBoxReviewQueue.Items.Remove(currentWord.Text);

            }
            else
            {
                MessageBox.Show("All words in the revision queue have been reviewed. Session ended.", "Review Ended");

                // btnNextWord.Enabled = false;
                // btnStartRevision.Enabled = true;
            }
        }

        

        

        private void btnundo_Click(object sender, EventArgs e)
        {
            if (undoStack.Count > 0)
            {
                operation lastAdded = undoStack.Pop();
                Word lastAddedd = lastAdded.wordData;

                if (lastAdded.operatn == "Add")
                {
                    wordsList.Remove(lastAddedd);
                    dgvword.DataSource = null;
                    dgvword.DataSource = wordsList;
                    Console.WriteLine($"\nتم التراجع عن: {lastAddedd.Text}");
                }
                if (lastAdded.operatn == "Edit")
                {

                    
                    Word newWord = lastAdded.wordData;
                    Word oldword = lastAdded.OldValue;
                    wordsList.Remove(newWord);
                    functions.InsertWordSorted(wordsList, oldword);
                    
                    dgvword.DataSource = null;
                    dgvword.DataSource = wordsList;

                }
            }
        }

        private void btnredo_Click(object sender, EventArgs e)
        {
            Word lastdelete = redoStack.Pop();
            functions.InsertWordSorted(wordsList, lastdelete);

            dgvword.DataSource = null;
            dgvword.DataSource = wordsList;

        }
    }

}
