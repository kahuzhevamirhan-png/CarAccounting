using System;

namespace CarAccounting
{
    public class Car
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Уникальный идентификатор (создается сам)
        public string Brand { get; set; }   // Марка авто
        public string Model { get; set; }   // Модель авто
        public int Year { get; set; }       // Год выпуска
        public decimal Price { get; set; }  // Стоимость
    }
}