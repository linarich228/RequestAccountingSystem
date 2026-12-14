Согласование интерфейсов модулей

Проект «Информационная система учёта заявок»

1. Общие сведения

Проект разработан на языке C# с использованием Windows Forms и .NET Framework 4.7.2. Для хранения данных предусмотрена база данных SQLite.

В проекте выделено шесть основных модулей: Core, DataAccess, RequestManagement, Search, Reporting и UI.

Все модули взаимодействуют между собой через согласованные интерфейсы. Это позволяет разрабатывать и проверять отдельные части системы независимо друг от друга.
2. Модуль Core — общее ядро

Назначение: хранение основных моделей данных и общих типов проекта.

Основные элементы:

Request — модель заявки.

RequestStatus — перечисление статусов заявки.

Result — результат выполнения операции.

Пример модели заявки:

public class Request
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public RequestStatus Status { get; set; }
}

Статусы заявки:

New — новая;

InProgress — в обработке;

Completed — выполнена.

Формат данных: объекты C# и стандартные типы данных.

Возможные ошибки: отсутствие обязательного названия заявки, некорректный идентификатор, неизвестный статус.

3. Модуль DataAccess — работа с данными

Назначение: взаимодействие с базой данных SQLite.

Открытый интерфейс:

public interface IRequestRepository
{
    void Add(Request request);
    void Update(Request request);
    void Delete(int id);
    Request GetById(int id);
    List<Request> GetAll();
}

Формат данных: объекты Request, списки заявок и целочисленные идентификаторы.

Возможные ошибки: ошибка подключения к базе данных, отсутствие записи, ошибка SQL-запроса, нарушение целостности данных.

4. Модуль RequestManagement — управление заявками

Назначение: создание, редактирование, удаление и получение заявок.

Открытый интерфейс:

public interface IRequestService
{
    void CreateRequest(Request request);
    void UpdateRequest(Request request);
    void DeleteRequest(int id);
    Request GetRequest(int id);
}

Формат данных: объекты Request и целочисленные идентификаторы.

Возможные ошибки: пустое название заявки, отрицательный идентификатор, заявка не найдена, ошибка сохранения.

5. Модуль Search — поиск и фильтрация

Назначение: поиск заявок по названию и фильтрация по статусу.

Открытый интерфейс:

public interface ISearchService
{
    List<Request> SearchRequests(string query);
    List<Request> FilterByStatus(RequestStatus status);
}

Формат данных: строка поиска, статус заявки и список объектов Request.

Возможные ошибки: пустой поисковый запрос, некорректный статус, ошибка получения данных.

6. Модуль Reporting — отчёты и статистика

Назначение: получение статистики и формирование отчётов по заявкам.

Открытый интерфейс:

public interface IReportService
{
    int GetTotalRequests();
    int GetRequestsByStatus(RequestStatus status);
    string GenerateReport();
}

Формат данных: целые числа, перечисление RequestStatus, текстовый отчёт.

Возможные ошибки: ошибка получения статистики, отсутствие данных, ошибка формирования отчёта.

7. Модуль UI — пользовательский интерфейс

Назначение: отображение информации и взаимодействие пользователя с системой.

Основные операции:

public interface IRequestView
{
    void ShowRequests(List<Request> requests);
    void OpenRequestForm();
    void ShowMessage(string message);
}

Формат данных: списки заявок и текстовые сообщения.

Возможные ошибки: некорректное отображение данных, ошибка ввода пользователя, ошибка взаимодействия с сервисами.

8. Общие правила взаимодействия

Модули используют согласованные интерфейсы для обмена данными.

Модуль Core не зависит от остальных модулей.

DataAccess отвечает только за работу с базой данных.

RequestManagement использует Core и DataAccess.

Search использует Core и DataAccess.

Reporting использует Core и DataAccess.

UI взаимодействует с функциональными модулями.

Ошибки операций должны обрабатываться и передаваться вызывающему модулю в понятном виде.