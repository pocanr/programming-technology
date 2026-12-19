# Entity Relationship Diagram

## Каталог

```mermaid
erDiagram
    Categories ||--o{ Products : "объединяет"
    Categories {
        uuid Id PK
        string Name UK
    }
    Products {
        uuid Id PK
        uuid CategoryId FK
        string Name
        string Description
        decimal Price
        int Stock
    }
```

## Корзина

```mermaid
erDiagram
    Carts ||--o{ CartItems : "содержит"
    Carts {
        uuid Id PK
        uuid CustomerId UK
    }
    CartItems {
        uuid CartId PK, FK
        uuid ProductId PK
        int Quantity
    }
```

У каждого сервиса своя база данных. По `ProductId` корзина получает из каталога название, текущую цену и остаток товара. Пара `CartId` и `ProductId` однозначно определяет позицию.
