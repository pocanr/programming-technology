# Use-case diagram

## Каталог

```mermaid
usecase-beta
direction LR
actor Buyer("Покупатель")
actor Manager("Менеджер")
systemBoundary "Сервис каталога"
  Browse("Выбрать категорию")
  Search("Найти товар по названию")
  Details("Открыть карточку товара")
  Category("Создать категорию")
  Create("Добавить товар")
  Edit("Изменить данные товара")
end
Buyer -- Browse
Buyer -- Search
Buyer -- Details
Manager -- Category
Manager -- Create
Manager -- Edit
```

## Корзина

```mermaid
usecase-beta
direction LR
actor Buyer("Покупатель")
actor Catalog("Каталог")
systemBoundary "Сервис корзины"
  Add("Добавить товар")
  Change("Изменить количество")
  View("Посмотреть корзину и итог")
  Remove("Удалить позицию")
  Clear("Очистить корзину")
  Check("Проверить остаток")
  Prices("Получить актуальные цены")
end
Buyer -- Add
Buyer -- Change
Buyer -- View
Buyer -- Remove
Buyer -- Clear
Add ..> : include Check
Change ..> : include Check
View ..> : include Prices
Check -- Catalog
Prices -- Catalog
```
