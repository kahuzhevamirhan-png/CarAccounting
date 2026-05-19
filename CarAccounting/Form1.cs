using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CarAccounting
{
    public partial class Form1 : Form
    {
        // База данных в оперативной памяти
        private List<Car> cars = new List<Car>();
        private BindingSource bindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();

            // Связываем таблицу с нашим списком
            bindingSource.DataSource = cars;
            dgvCars.DataSource = bindingSource;
        }

        // --- КНОПКА ДОБАВИТЬ ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var car = new Car
                {
                    Brand = txtBrand.Text,
                    Model = txtModel.Text,
                    Year = int.Parse(txtYear.Text),     // Превращаем текст в число
                    Price = decimal.Parse(txtPrice.Text) // Превращаем текст в число
                };

                cars.Add(car);
                UpdateGrid();

                // Очищаем поля после добавления
                txtBrand.Clear(); txtModel.Clear(); txtYear.Clear(); txtPrice.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите числа в поля 'Год выпуска' и 'Цена'.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- КНОПКА РЕДАКТИРОВАТЬ ---
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow != null) // Проверяем, что в таблице выбрана строка
            {
                try
                {
                    var car = (Car)dgvCars.CurrentRow.DataBoundItem;

                    car.Brand = txtBrand.Text;
                    car.Model = txtModel.Text;
                    car.Year = int.Parse(txtYear.Text);
                    car.Price = decimal.Parse(txtPrice.Text);

                    UpdateGrid();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Пожалуйста, введите числа в поля 'Год выпуска' и 'Цена'.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // --- КНОПКА УДАЛИТЬ ---
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow != null)
            {
                var car = (Car)dgvCars.CurrentRow.DataBoundItem;
                cars.Remove(car);
                UpdateGrid();
            }
        }

        // Метод для обновления таблицы
        private void UpdateGrid()
        {
            bindingSource.ResetBindings(false);
        }
    }
}