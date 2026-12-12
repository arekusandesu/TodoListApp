using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TodoListApp.Model;

namespace TodoListApp.Forms
{
    public partial class TaskEditForm : Form
    {
        public TodoTask TaskItem { get; private set; }
        public TaskEditForm(TodoTask? existingTask = null)
        {
            InitializeComponent();

            chkHasDueDate.CheckedChanged += (s, e) =>
dtpDueDate.Enabled = chkHasDueDate.Checked;
            if (existingTask != null)
            {
                Text = "Редактирование задачи";
                TaskItem = existingTask;
                txtTitle.Text = existingTask.Title;
                txtDescription.Text = existingTask.Description;
                if (existingTask.DueDate.HasValue)
                {
                    chkHasDueDate.Checked = true;
                    dtpDueDate.Value = existingTask.DueDate.Value;
                }
            }
            else
            {
                Text = "Новая задача";
                TaskItem = new TodoTask();
            }
            btnSave.Click += BtnSave_Click;
        }
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка валидации",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaskItem.Title = txtTitle.Text.Trim();
            TaskItem.Description = txtDescription.Text.Trim();
            TaskItem.DueDate = chkHasDueDate.Checked ?
            dtpDueDate.Value.Date : null;
            DialogResult = DialogResult.OK;
            Close();
        }

    }
}

