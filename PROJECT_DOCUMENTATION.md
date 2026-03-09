# LogiFlow — Информационная система логистики готовой продукции

## 1. Обзор проекта

### Назначение системы

LogiFlow — десктопное приложение для автоматизации управления логистикой готовой продукции промышленного предприятия. Система охватывает полный цикл движения продукции: от учёта на складе до отгрузки и доставки конечному получателю.

Приложение решает задачи оперативного учёта складских остатков, формирования заказов на отгрузку, планирования маршрутов доставки, контроля транспортных средств и ведения базы контрагентов. Встроенная отчётность в формате PDF позволяет анализировать логистические процессы и принимать управленческие решения.

### Цель разработки

Разработка информационной системы, обеспечивающей прозрачный учёт и контроль движения готовой продукции от склада предприятия до конечного получателя с разграничением доступа по ролям.

### Целевая аудитория

Сотрудники промышленного предприятия: администраторы системы, логисты (менеджеры по доставке) и кладовщики (складской персонал).

---

## 2. Техническое задание

### 2.1 Роли пользователей

| Роль | Описание | Права доступа |
|------|----------|---------------|
| **Администратор** | Полный контроль системы | Управление пользователями, просмотр всех данных, все отчёты, настройки системы |
| **Логист** | Управление доставками и маршрутами | Создание/редактирование заказов на отгрузку, планирование маршрутов, назначение транспорта, отчёты по доставкам |
| **Кладовщик** | Складской учёт продукции | Приём/отпуск продукции, инвентаризация, просмотр остатков, отчёты по складу |

### 2.2 Функциональные требования

**Администратор:**
- Управление учётными записями пользователей (CRUD)
- Назначение ролей и разграничение прав доступа
- Просмотр журнала действий пользователей
- Управление справочниками (категории продукции, единицы измерения)
- Формирование сводных отчётов по всем модулям

**Логист:**
- Создание и управление заказами на отгрузку
- Назначение маршрутов доставки
- Привязка транспортного средства к маршруту
- Управление базой контрагентов (получателей)
- Отслеживание статусов доставки (Новый → В обработке → Отгружен → В пути → Доставлен)
- Формирование отчётов по доставкам и маршрутам

**Кладовщик:**
- Оформление прихода продукции на склад
- Оформление отпуска продукции со склада (по заказу на отгрузку)
- Просмотр текущих остатков по складам
- Проведение инвентаризации
- Формирование отчётов по складским остаткам и движению продукции

### 2.3 Нефункциональные требования

- **Производительность:** отклик интерфейса не более 2 секунд при загрузке данных до 10 000 записей
- **Безопасность:** хеширование паролей BCrypt, защита от SQL-инъекций через параметризованные запросы EF Core, валидация вводимых данных на уровне ViewModel и модели
- **Надёжность:** транзакционная целостность операций со складом, логирование критических действий
- **Интерфейс:** русский язык, светлая тема с тёмной навигационной панелью, палитра Blue Athracite / Alaska Gray / Cinereous / Cloudy Sky / Concerto

---

## 3. Архитектура

### 3.1 Паттерн и стек

| Компонент | Технология |
|-----------|------------|
| Архитектурный паттерн | MVVM |
| Язык | C# (.NET 8) |
| UI-фреймворк | WPF |
| ORM | Entity Framework Core |
| СУБД | PostgreSQL |
| UI-библиотека | MaterialDesignThemes |
| Хеширование | BCrypt.Net-Next |
| PDF-отчёты | QuestPDF |
| Графики | LiveCharts2 |
| DI-контейнер | Microsoft.Extensions.DependencyInjection |

### 3.2 Структура проекта

```
LogiFlow/
├── App.xaml
├── App.xaml.cs
├── Models/
│   ├── User.cs
│   ├── Role.cs
│   ├── Product.cs
│   ├── Category.cs
│   ├── Warehouse.cs
│   ├── WarehouseStock.cs
│   ├── Contractor.cs
│   ├── ShipmentOrder.cs
│   ├── ShipmentOrderItem.cs
│   ├── DeliveryRoute.cs
│   ├── Vehicle.cs
│   └── AuditLog.cs
├── ViewModels/
│   ├── Base/
│   │   ├── BaseViewModel.cs
│   │   └── RelayCommand.cs
│   ├── LoginViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── UsersViewModel.cs
│   ├── ProductsViewModel.cs
│   ├── WarehouseViewModel.cs
│   ├── OrdersViewModel.cs
│   ├── RoutesViewModel.cs
│   ├── VehiclesViewModel.cs
│   ├── ContractorsViewModel.cs
│   └── ReportsViewModel.cs
├── Views/
│   ├── LoginView.xaml
│   ├── MainWindow.xaml
│   ├── DashboardView.xaml
│   ├── UsersView.xaml
│   ├── ProductsView.xaml
│   ├── WarehouseView.xaml
│   ├── OrdersView.xaml
│   ├── RoutesView.xaml
│   ├── VehiclesView.xaml
│   ├── ContractorsView.xaml
│   ├── ReportsView.xaml
│   └── Dialogs/
│       ├── AddEditUserDialog.xaml
│       ├── AddEditProductDialog.xaml
│       ├── AddEditOrderDialog.xaml
│       ├── AddEditRouteDialog.xaml
│       ├── AddEditVehicleDialog.xaml
│       └── AddEditContractorDialog.xaml
├── Services/
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── IUserService.cs
│   ├── UserService.cs
│   ├── IProductService.cs
│   ├── ProductService.cs
│   ├── IWarehouseService.cs
│   ├── WarehouseService.cs
│   ├── IOrderService.cs
│   ├── OrderService.cs
│   ├── IRouteService.cs
│   ├── RouteService.cs
│   ├── IVehicleService.cs
│   ├── VehicleService.cs
│   ├── IContractorService.cs
│   ├── ContractorService.cs
│   ├── IReportService.cs
│   ├── ReportService.cs
│   └── INavigationService.cs
├── Data/
│   ├── AppDbContext.cs
│   └── DesignTimeDbContextFactory.cs
└── Helpers/
    ├── PasswordHasher.cs
    └── PdfReportGenerator.cs
```

### 3.3 Схема взаимодействия

```
View (XAML) → привязки данных → ViewModel (команды, свойства)
    → Service (бизнес-логика, валидация)
    → AppDbContext (EF Core)
    → PostgreSQL (данные, триггеры, хранимые процедуры, представления)
```

Навигация: `MainWindow` содержит `Frame` для переключения `UserControl`-ов через `INavigationService`. Диалоги добавления/редактирования открываются через `MaterialDesign DialogHost`.

---

## 4. База данных

### 4.1 Таблицы

**roles** — справочник ролей пользователей

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор роли |
| name | VARCHAR(50) | NOT NULL, UNIQUE | Название роли |
| description | VARCHAR(255) | | Описание роли |

---

**users** — пользователи системы

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор пользователя |
| login | VARCHAR(100) | NOT NULL, UNIQUE | Логин |
| password_hash | VARCHAR(255) | NOT NULL | BCrypt-хеш пароля |
| full_name | VARCHAR(200) | NOT NULL | ФИО |
| role_id | INT | FK → roles(id), NOT NULL | Роль пользователя |
| is_active | BOOLEAN | DEFAULT TRUE | Активен ли аккаунт |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |
| updated_at | TIMESTAMP | DEFAULT NOW() | Дата обновления |

Связи: users →(N:1)→ roles

---

**categories** — категории продукции

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор категории |
| name | VARCHAR(100) | NOT NULL, UNIQUE | Название категории |
| description | VARCHAR(255) | | Описание |

---

**products** — готовая продукция

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор продукции |
| name | VARCHAR(200) | NOT NULL | Наименование |
| sku | VARCHAR(50) | NOT NULL, UNIQUE | Артикул |
| category_id | INT | FK → categories(id), NOT NULL | Категория |
| unit | VARCHAR(20) | NOT NULL, DEFAULT 'шт' | Единица измерения |
| weight_kg | DECIMAL(10,2) | | Вес единицы (кг) |
| description | TEXT | | Описание продукции |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |
| updated_at | TIMESTAMP | DEFAULT NOW() | Дата обновления |

Связи: products →(N:1)→ categories

---

**warehouses** — склады предприятия

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор склада |
| name | VARCHAR(100) | NOT NULL | Название склада |
| address | VARCHAR(300) | NOT NULL | Адрес |
| capacity | INT | | Вместимость (условных единиц) |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |

---

**warehouse_stock** — складские остатки

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор записи |
| warehouse_id | INT | FK → warehouses(id), NOT NULL | Склад |
| product_id | INT | FK → products(id), NOT NULL | Продукция |
| quantity | INT | NOT NULL, CHECK >= 0 | Количество на складе |
| updated_at | TIMESTAMP | DEFAULT NOW() | Дата обновления |

Связи: warehouse_stock →(N:1)→ warehouses, warehouse_stock →(N:1)→ products
Ограничение: UNIQUE(warehouse_id, product_id)

---

**contractors** — контрагенты (получатели продукции)

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор контрагента |
| name | VARCHAR(200) | NOT NULL | Наименование организации |
| contact_person | VARCHAR(200) | | Контактное лицо |
| phone | VARCHAR(20) | | Телефон |
| email | VARCHAR(100) | | Электронная почта |
| address | VARCHAR(300) | NOT NULL | Адрес доставки |
| inn | VARCHAR(12) | UNIQUE | ИНН |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |
| updated_at | TIMESTAMP | DEFAULT NOW() | Дата обновления |

---

**vehicles** — транспортные средства

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор ТС |
| plate_number | VARCHAR(20) | NOT NULL, UNIQUE | Гос. номер |
| model | VARCHAR(100) | NOT NULL | Марка и модель |
| capacity_kg | DECIMAL(10,2) | NOT NULL | Грузоподъёмность (кг) |
| is_available | BOOLEAN | DEFAULT TRUE | Доступен ли |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |

---

**shipment_orders** — заказы на отгрузку

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор заказа |
| order_number | VARCHAR(20) | NOT NULL, UNIQUE | Номер заказа |
| contractor_id | INT | FK → contractors(id), NOT NULL | Получатель |
| warehouse_id | INT | FK → warehouses(id), NOT NULL | Склад отгрузки |
| status | VARCHAR(20) | NOT NULL, DEFAULT 'new' | Статус: new, processing, shipped, in_transit, delivered, cancelled |
| created_by | INT | FK → users(id), NOT NULL | Кто создал |
| total_weight_kg | DECIMAL(12,2) | DEFAULT 0 | Общий вес заказа |
| notes | TEXT | | Примечания |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |
| updated_at | TIMESTAMP | DEFAULT NOW() | Дата обновления |

Связи: shipment_orders →(N:1)→ contractors, shipment_orders →(N:1)→ warehouses, shipment_orders →(N:1)→ users

---

**shipment_order_items** — позиции заказа на отгрузку

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор позиции |
| order_id | INT | FK → shipment_orders(id) ON DELETE CASCADE, NOT NULL | Заказ |
| product_id | INT | FK → products(id), NOT NULL | Продукция |
| quantity | INT | NOT NULL, CHECK > 0 | Количество |

Связи: shipment_order_items →(N:1)→ shipment_orders, shipment_order_items →(N:1)→ products

---

**delivery_routes** — маршруты доставки

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор маршрута |
| order_id | INT | FK → shipment_orders(id), NOT NULL | Заказ на отгрузку |
| vehicle_id | INT | FK → vehicles(id), NOT NULL | Транспортное средство |
| driver_name | VARCHAR(200) | NOT NULL | ФИО водителя |
| departure_date | TIMESTAMP | NOT NULL | Дата отправления |
| arrival_date | TIMESTAMP | | Фактическая дата прибытия |
| distance_km | DECIMAL(10,2) | | Расстояние (км) |
| status | VARCHAR(20) | NOT NULL, DEFAULT 'planned' | Статус: planned, in_transit, completed, cancelled |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата создания |
| updated_at | TIMESTAMP | DEFAULT NOW() | Дата обновления |

Связи: delivery_routes →(N:1)→ shipment_orders, delivery_routes →(N:1)→ vehicles

---

**audit_log** — журнал действий пользователей

| Поле | Тип | Ограничения | Описание |
|------|-----|-------------|----------|
| id | SERIAL | PK | Идентификатор записи |
| user_id | INT | FK → users(id) | Пользователь |
| action | VARCHAR(50) | NOT NULL | Тип действия (INSERT, UPDATE, DELETE) |
| table_name | VARCHAR(50) | NOT NULL | Таблица |
| record_id | INT | | ID записи |
| details | TEXT | | Подробности изменения |
| created_at | TIMESTAMP | DEFAULT NOW() | Дата и время |

Связи: audit_log →(N:1)→ users

---

### 4.2 Индексы

| Индекс | Таблица | Поля | Обоснование |
|--------|---------|------|-------------|
| idx_users_role | users | role_id | Фильтрация пользователей по роли |
| idx_users_login | users | login | Быстрый поиск при авторизации |
| idx_products_category | products | category_id | Фильтрация продукции по категории |
| idx_products_sku | products | sku | Поиск по артикулу |
| idx_warehouse_stock_wh | warehouse_stock | warehouse_id | Остатки по складу |
| idx_warehouse_stock_prod | warehouse_stock | product_id | Остатки по продукции |
| idx_orders_status | shipment_orders | status | Фильтрация заказов по статусу |
| idx_orders_contractor | shipment_orders | contractor_id | Заказы по контрагенту |
| idx_orders_created_by | shipment_orders | created_by | Заказы по автору |
| idx_order_items_order | shipment_order_items | order_id | Позиции заказа |
| idx_routes_order | delivery_routes | order_id | Маршрут по заказу |
| idx_routes_vehicle | delivery_routes | vehicle_id | Маршруты по ТС |
| idx_audit_user | audit_log | user_id | Журнал по пользователю |
| idx_audit_table | audit_log | table_name | Журнал по таблице |

---

## 5. Экраны и формы

### Экран авторизации (LoginView)
- **Назначение:** вход в систему
- **Доступно для:** все (неавторизованные)
- **Элементы:** поле логина, поле пароля, кнопка «Войти»
- **Валидация:** обязательность полей, проверка учётных данных, сообщение об ошибке
- **Навигация:** → Дашборд (при успехе)
- **Дизайн:** тёмный фон (#272B36), по центру карточка (#D7D7D6) с логотипом, кнопка (#A08A81)

### Главное окно (MainWindow)
- **Назначение:** контейнер с навигацией
- **Элементы:** шапка (#272B36) с логотипом и именем пользователя, боковое меню (#595D66) с иконками PackIcon, область контента, кнопка выхода
- **Поведение:** пункты меню фильтруются по роли текущего пользователя

### Дашборд (DashboardView)
- **Назначение:** сводная информация
- **Доступно для:** Администратор, Логист, Кладовщик
- **Элементы:** 4 карточки (Card) — «На складе», «Активные заказы», «В пути», «Доставлено сегодня»; таблица последних заказов (5 шт); график отгрузок за неделю (LiveCharts2)
- **Навигация:** клик по карточке → соответствующий раздел

### Управление пользователями (UsersView)
- **Назначение:** CRUD пользователей
- **Доступно для:** Администратор
- **Элементы:** DataGrid (логин, ФИО, роль, статус), панель поиска (#B7B8BB), кнопки «Добавить», «Изменить», «Деактивировать»
- **Диалог:** AddEditUserDialog — поля: логин, пароль, ФИО, выбор роли
- **Валидация:** уникальность логина, обязательность полей, минимальная длина пароля

### Продукция (ProductsView)
- **Назначение:** справочник готовой продукции
- **Доступно для:** Администратор, Логист, Кладовщик
- **Элементы:** DataGrid (артикул, наименование, категория, ед. изм., вес), фильтр по категории, поиск по наименованию/артикулу
- **Диалог:** AddEditProductDialog — все поля продукции
- **Валидация:** уникальность артикула, обязательность наименования и категории

### Склад (WarehouseView)
- **Назначение:** учёт складских остатков, приход/расход
- **Доступно для:** Администратор, Кладовщик
- **Элементы:** выбор склада (ComboBox), DataGrid остатков (продукция, количество, дата обновления), кнопки «Приход», «Расход»
- **Поведение:** при расходе проверяется достаточность остатка; нельзя отпустить больше, чем есть
- **Валидация:** количество > 0, проверка остатка при расходе

### Заказы на отгрузку (OrdersView)
- **Назначение:** управление заказами
- **Доступно для:** Администратор, Логист
- **Элементы:** DataGrid (номер, контрагент, склад, статус, вес, дата), фильтры по статусу и контрагенту, кнопки «Создать», «Изменить», «Отменить»
- **Диалог:** AddEditOrderDialog — выбор контрагента, склада, добавление позиций (продукция + количество)
- **Поведение:** статусы переключаются последовательно (new → processing → shipped → in_transit → delivered); отмена возможна до статуса shipped

### Маршруты доставки (RoutesView)
- **Назначение:** планирование и отслеживание доставок
- **Доступно для:** Администратор, Логист
- **Элементы:** DataGrid (заказ, ТС, водитель, дата отправки, дата прибытия, расстояние, статус), кнопки «Назначить маршрут», «Завершить доставку»
- **Диалог:** AddEditRouteDialog — выбор заказа (со статусом shipped), ТС, водитель, дата
- **Поведение:** при назначении маршрута статус заказа → in_transit; при завершении → delivered

### Транспорт (VehiclesView)
- **Назначение:** справочник транспортных средств
- **Доступно для:** Администратор, Логист
- **Элементы:** DataGrid (гос. номер, модель, грузоподъёмность, доступность), кнопки CRUD
- **Диалог:** AddEditVehicleDialog — все поля ТС

### Контрагенты (ContractorsView)
- **Назначение:** справочник получателей продукции
- **Доступно для:** Администратор, Логист
- **Элементы:** DataGrid (наименование, контактное лицо, телефон, адрес, ИНН), поиск, кнопки CRUD
- **Диалог:** AddEditContractorDialog — все поля контрагента
- **Валидация:** уникальность ИНН, обязательность наименования и адреса

### Отчёты (ReportsView)
- **Назначение:** формирование и экспорт отчётов в PDF
- **Доступно для:** Администратор, Логист, Кладовщик (каждый видит свои отчёты)
- **Элементы:** выбор типа отчёта (ComboBox), фильтры по дате, кнопка «Сформировать», предпросмотр, кнопка «Экспорт PDF»
- **Типы отчётов:**
  - Складские остатки (Кладовщик, Администратор)
  - Движение продукции за период (Кладовщик, Администратор)
  - Заказы на отгрузку за период (Логист, Администратор)
  - Маршруты и доставки за период (Логист, Администратор)
  - Сводный отчёт по контрагентам (Администратор)

### Настройки (только Администратор)
- **Назначение:** управление справочниками
- **Элементы:** вкладки — «Категории продукции», «Склады»
- **Поведение:** CRUD для каждого справочника

---

## 6. UML-диаграммы (описание)

### 6.1 Use Case диаграмма

**Акторы:**
- Администратор
- Логист
- Кладовщик

**Варианты использования:**

Администратор:
- Управление пользователями
- Управление справочниками (категории, склады)
- Просмотр журнала действий
- Формирование сводных отчётов
- (include) Авторизация

Логист:
- Создание заказа на отгрузку
- Управление статусами заказа
- Назначение маршрута доставки
- Управление контрагентами
- Управление транспортом
- Формирование отчётов по доставкам
- (include) Авторизация

Кладовщик:
- Оформление прихода продукции
- Оформление расхода продукции
- Просмотр складских остатков
- Инвентаризация
- Формирование складских отчётов
- (include) Авторизация

Общие:
- Авторизация (extend) → Блокировка при неверном пароле

### 6.2 Sequence диаграмма — Создание заказа на отгрузку

**Участники:** Логист, OrdersView, OrdersViewModel, OrderService, AppDbContext, PostgreSQL

1. Логист нажимает «Создать заказ»
2. OrdersView → OrdersViewModel: команда CreateOrder
3. OrdersViewModel открывает AddEditOrderDialog
4. Логист выбирает контрагента, склад, добавляет позиции
5. Логист нажимает «Сохранить»
6. OrdersViewModel → OrderService.CreateOrderAsync(order, items)
7. OrderService проверяет остатки на складе для каждой позиции
8. OrderService → AppDbContext: Begin Transaction
9. AppDbContext → PostgreSQL: INSERT INTO shipment_orders
10. AppDbContext → PostgreSQL: INSERT INTO shipment_order_items (для каждой позиции)
11. AppDbContext → PostgreSQL: UPDATE warehouse_stock (уменьшение остатков)
12. AppDbContext → PostgreSQL: Commit Transaction
13. PostgreSQL → триггер trg_update_order_weight: пересчёт total_weight_kg
14. OrderService → OrdersViewModel: результат
15. OrdersViewModel обновляет DataGrid
16. Snackbar: «Заказ успешно создан»

### 6.3 Activity диаграмма — Жизненный цикл заказа на отгрузку

**Swimlanes:** Логист | Кладовщик | Система

1. [Логист] Создаёт заказ → статус: «Новый»
2. [Логист] Подтверждает заказ → статус: «В обработке»
3. [Кладовщик] Проверяет наличие на складе
4. {Решение} Достаточно продукции?
   - Нет → [Кладовщик] Сообщает о нехватке → [Логист] Корректирует заказ → п.3
   - Да → [Кладовщик] Выполняет отпуск со склада
5. [Система] Уменьшает остатки на складе
6. [Логист] Меняет статус → «Отгружен»
7. [Логист] Назначает маршрут и транспорт → статус: «В пути»
8. [Система] Помечает ТС как занятое
9. {Решение} Доставлено?
   - Нет → Ожидание
   - Да → [Логист] Подтверждает доставку → статус: «Доставлен»
10. [Система] Освобождает ТС
11. Конец

### 6.4 ER-диаграмма

**Сущности и связи:**

```
roles (PK: id) ──1:N──→ users (PK: id, FK: role_id)
categories (PK: id) ──1:N──→ products (PK: id, FK: category_id)
warehouses (PK: id) ──1:N──→ warehouse_stock (PK: id, FK: warehouse_id)
products (PK: id) ──1:N──→ warehouse_stock (PK: id, FK: product_id)
contractors (PK: id) ──1:N──→ shipment_orders (PK: id, FK: contractor_id)
warehouses (PK: id) ──1:N──→ shipment_orders (FK: warehouse_id)
users (PK: id) ──1:N──→ shipment_orders (FK: created_by)
shipment_orders (PK: id) ──1:N──→ shipment_order_items (PK: id, FK: order_id)
products (PK: id) ──1:N──→ shipment_order_items (FK: product_id)
shipment_orders (PK: id) ──1:N──→ delivery_routes (PK: id, FK: order_id)
vehicles (PK: id) ──1:N──→ delivery_routes (FK: vehicle_id)
users (PK: id) ──1:N──→ audit_log (PK: id, FK: user_id)
```

### 6.5 Диаграмма классов

**Пакет Models:**
- User: Id, Login, PasswordHash, FullName, RoleId, IsActive, CreatedAt, UpdatedAt; Role (навигация)
- Role: Id, Name, Description; Users (коллекция)
- Product: Id, Name, Sku, CategoryId, Unit, WeightKg, Description, CreatedAt, UpdatedAt; Category (навигация)
- Category: Id, Name, Description; Products (коллекция)
- Warehouse: Id, Name, Address, Capacity, CreatedAt; Stocks (коллекция)
- WarehouseStock: Id, WarehouseId, ProductId, Quantity, UpdatedAt; Warehouse, Product (навигация)
- Contractor: Id, Name, ContactPerson, Phone, Email, Address, Inn, CreatedAt, UpdatedAt
- ShipmentOrder: Id, OrderNumber, ContractorId, WarehouseId, Status, CreatedBy, TotalWeightKg, Notes, CreatedAt, UpdatedAt; Contractor, Warehouse, Creator (навигация), Items (коллекция)
- ShipmentOrderItem: Id, OrderId, ProductId, Quantity; Order, Product (навигация)
- DeliveryRoute: Id, OrderId, VehicleId, DriverName, DepartureDate, ArrivalDate, DistanceKm, Status, CreatedAt, UpdatedAt; Order, Vehicle (навигация)
- Vehicle: Id, PlateNumber, Model, CapacityKg, IsAvailable, CreatedAt
- AuditLog: Id, UserId, Action, TableName, RecordId, Details, CreatedAt; User (навигация)

**Пакет Services (интерфейсы + реализации):**
- IAuthService: LoginAsync(login, password) → User?
- IUserService: GetAllAsync(), CreateAsync(), UpdateAsync(), DeactivateAsync()
- IProductService: GetAllAsync(), GetByCategoryAsync(), CreateAsync(), UpdateAsync(), DeleteAsync()
- IWarehouseService: GetStockAsync(), AddStockAsync(), RemoveStockAsync()
- IOrderService: GetAllAsync(), CreateOrderAsync(), UpdateStatusAsync(), CancelAsync()
- IRouteService: GetAllAsync(), AssignRouteAsync(), CompleteDeliveryAsync()
- IVehicleService, IContractorService: стандартный CRUD
- IReportService: GenerateStockReportAsync(), GenerateOrdersReportAsync(), GenerateDeliveryReportAsync()

**Пакет ViewModels:**
- BaseViewModel: OnPropertyChanged(), SetProperty()
- RelayCommand: ICommand реализация
- Каждый ViewModel: ObservableCollection данных, SelectedItem, команды CRUD, SearchText, фильтры

**Пакет Data:**
- AppDbContext: DbSet для каждой модели, OnModelCreating (конфигурация связей, индексов)

---

## 7. Список скриншотов

| № | Файл | Что снять | Под какой ролью | Примечание |
|---|------|-----------|-----------------|------------|
| 1 | login.png | Форма авторизации | — | Пустая форма |
| 2 | login_error.png | Ошибка авторизации | — | Неверный пароль |
| 3 | dashboard_admin.png | Дашборд | Администратор | Все карточки и график |
| 4 | dashboard_logist.png | Дашборд | Логист | |
| 5 | dashboard_kladov.png | Дашборд | Кладовщик | |
| 6 | users_list.png | Список пользователей | Администратор | DataGrid с данными |
| 7 | users_add.png | Добавление пользователя | Администратор | Диалог |
| 8 | users_edit.png | Редактирование пользователя | Администратор | Диалог с заполненными данными |
| 9 | products_list.png | Список продукции | Логист | С фильтром по категории |
| 10 | products_add.png | Добавление продукции | Администратор | Диалог |
| 11 | warehouse_stock.png | Складские остатки | Кладовщик | Выбран склад |
| 12 | warehouse_income.png | Приход продукции | Кладовщик | Диалог |
| 13 | warehouse_expense.png | Расход продукции | Кладовщик | Диалог |
| 14 | orders_list.png | Список заказов | Логист | Разные статусы |
| 15 | orders_create.png | Создание заказа | Логист | Диалог с позициями |
| 16 | orders_edit.png | Редактирование заказа | Логист | |
| 17 | routes_list.png | Список маршрутов | Логист | |
| 18 | routes_assign.png | Назначение маршрута | Логист | Диалог |
| 19 | vehicles_list.png | Список транспорта | Логист | |
| 20 | vehicles_add.png | Добавление ТС | Логист | Диалог |
| 21 | contractors_list.png | Список контрагентов | Логист | |
| 22 | contractors_add.png | Добавление контрагента | Логист | Диалог |
| 23 | reports_stock.png | Отчёт по остаткам | Кладовщик | Предпросмотр |
| 24 | reports_orders.png | Отчёт по заказам | Логист | Предпросмотр |
| 25 | reports_delivery.png | Отчёт по доставкам | Логист | Предпросмотр |
| 26 | reports_pdf.png | Экспортированный PDF | — | Открытый файл |
| 27 | settings_categories.png | Справочник категорий | Администратор | |
| 28 | settings_warehouses.png | Справочник складов | Администратор | |

---

## 8. Команды запуска

### Создание БД

```bash
psql -U postgres -h localhost -f schema.sql
```

### Запуск приложения

```bash
cd LogiFlow
dotnet restore
dotnet run
```

### Сборка Release

```bash
dotnet publish -c Release -r win-x64 --self-contained false -o ./publish
```
