using CartService.Domain;
using CartService.Domain.Exceptions;
using CatalogService.Domain;
using Domain.ValueObjects;

var dishes = new Category(Guid.NewGuid(), new Name("Посуда"));
var mug = dishes.CreateProduct(new Name("Кружка"), new Description("Керамика, 300 мл"), new Price(350m), new Stock(3));
var plate = dishes.CreateProduct(new Name("Тарелка"), new Description("Фарфор, 24 см"), new Price(480m), new Stock(5));

Console.WriteLine($"В категории «{dishes.Name}» товаров — {dishes.Products.Count}.");
Console.WriteLine("Поиск по названию «круж»");
foreach (var product in dishes.FindProducts("круж"))
    Console.WriteLine($"{product.Name}. {product.Description}. Цена {product.Price.Value:F2} ₽, остаток {product.Stock} шт.");

var products = dishes.Products.ToDictionary(product => product.Id);
var cart = new Cart(Guid.NewGuid(), Guid.NewGuid());

void ShowCart()
{
    foreach (var item in cart.Items)
    {
        var product = products[item.ProductId];
        Console.WriteLine($"{product.Name} × {item.Quantity} = {item.Subtotal(product.Price):F2} ₽");
    }
    Console.WriteLine($"Итого {cart.Total(id => products[id].Price):F2} ₽");
}

Console.WriteLine("Добавляем кружку, тарелку и ещё две кружки.");
cart.Add(mug.Id, new Quantity(1), mug.Stock);
cart.Add(plate.Id, new Quantity(1), plate.Stock);
cart.Add(mug.Id, new Quantity(2), mug.Stock);
ShowCart();

Console.WriteLine("Пробуем добавить четвёртую кружку.");
try
{
    cart.Add(mug.Id, new Quantity(1), mug.Stock);
}
catch (InsufficientStockException exception)
{
    Console.WriteLine(exception.Message);
}
ShowCart();

Console.WriteLine("Меняем количество кружек на две.");
cart.ChangeQuantity(mug.Id, new Quantity(2), mug.Stock);
ShowCart();

Console.WriteLine("Снижаем цену кружки в каталоге до 320 ₽.");
mug.ChangeDetails(mug.Name, mug.Description, new Price(320m), mug.Stock);
ShowCart();

Console.WriteLine("Удаляем тарелку из корзины.");
cart.Remove(plate.Id);
ShowCart();

Console.WriteLine("Очищаем корзину.");
cart.Clear();
ShowCart();
