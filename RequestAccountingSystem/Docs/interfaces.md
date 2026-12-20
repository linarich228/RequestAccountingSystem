# Контракты Search и RequestFile

- SearchService(List<Request> requests[, Action<string,string> log]) — ArgumentNullException при отсутствии списка или обработчика. В списке ожидаются непустые объекты Request. Поля Title и Description допускают null.
- SearchRequests(string query) — новый список совпадений без учёта регистра. Пустой запрос возвращает копию списка. При соблюдении условий конструктора ожидаемых исключений нет.
- FilterByStatus(RequestStatus status) — ArgumentOutOfRangeException при неизвестном статусе.
- RequestFile() — читает UTF-8. RequestFile(Func<string,TextReader>, Action<int>) — InputError при отсутствии зависимости. Функция открытия предоставляет новый reader или выбрасывает ошибку файлового ввода. Функция паузы принимает миллисекунды.
- Load(string path) — список из строк ID;Название;Описание без заголовка. Статус New. InputError для пустого пути, FileError для проблем пути, чтения или доступа, DataError для нарушения формата, повторного ID, кодировки либо отсутствующего reader. Для ошибок ввода-вывода исходная причина сохранена в InnerException.
- Find(string path, string query) — ошибки Load и InputError при пустом запросе. В отличие от интерактивного журнала, поиск в файле требует явного фильтра.
- Percent(int found, int total) — доля в процентах. DataError при total <= 0, found < 0 или found > total.
