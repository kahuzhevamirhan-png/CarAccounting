using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CarAccounting
{
    public partial class Form1 : Form
    {
        private List<Car> cars = new List<Car>();
        private BindingSource bindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            bindingSource.DataSource = cars;
            dgvCars.DataSource = bindingSource;
        }

        // --- КНОПКИ CRUD ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var car = new Car
                {
                    Brand = txtBrand.Text,
                    Model = txtModel.Text,
                    Year = int.Parse(txtYear.Text),
                    Price = decimal.Parse(txtPrice.Text)
                };

                cars.Add(car);
                ApplyFiltersAndSort(); // Теперь при добавлении сразу применяется сортировка

                txtBrand.Clear(); txtModel.Clear(); txtYear.Clear(); txtPrice.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите числа в поля 'Год выпуска' и 'Цена'.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow != null)
            {
                try
                {
                    var car = (Car)dgvCars.CurrentRow.DataBoundItem;
                    car.Brand = txtBrand.Text;
                    car.Model = txtModel.Text;
                    car.Year = int.Parse(txtYear.Text);
                    car.Price = decimal.Parse(txtPrice.Text);

                    ApplyFiltersAndSort();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Пожалуйста, введите числа в поля 'Год выпуска' и 'Цена'.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow != null)
            {
                // Спрашиваем пользователя
                DialogResult dialogResult = MessageBox.Show(
                    "Вы уверены, что хотите удалить выбранный автомобиль?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                // Если нажал "Да" (Yes) - удаляем
                if (dialogResult == DialogResult.Yes)
                {
                    var car = (Car)dgvCars.CurrentRow.DataBoundItem;
                    cars.Remove(car);
                    ApplyFiltersAndSort();
                }
            }
        }

        // --- ПОИСК И СОРТИРОВКА (ЭТАП 5) ---

        private void ApplyFiltersAndSort()
        {
            var query = cars.AsQueryable();

            // 1. Поиск (по марке или модели)
            string searchText = txtSearch.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(c => c.Brand.ToLower().Contains(searchText) || c.Model.ToLower().Contains(searchText));
            }

            // 2. Сортировка по цене
            if (cmbSort.SelectedIndex == 0) // Сначала дешевые
            {
                query = query.OrderBy(c => c.Price);
            }
            else if (cmbSort.SelectedIndex == 1) // Сначала дорогие
            {
                query = query.OrderByDescending(c => c.Price);
            }

            // Обновляем таблицу с учетом фильтров
            bindingSource.DataSource = query.ToList();
            bindingSource.ResetBindings(false);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }
    }
}