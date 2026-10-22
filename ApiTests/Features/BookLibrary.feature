# ============================================================================
#  Завдання 2 ЛР3: тестування відкритого API зі списку public-api-lists
#
#  Категорія: Books. Обраний сервіс — Open Library Search API
#  (https://openlibrary.org/dev/docs/api/search). Працює без реєстрації
#  та без ключа, тому перевіряються операції читання: пошук, посторінковий
#  вивід і отримання книги за номером ISBN.
#
#  ДЖЕРЕЛО ОЧІКУВАНИХ РЕЗУЛЬТАТІВ
#   1) Документація Search API: параметри q (сам запит), fields (перелік
#      потрібних полів), offset і limit ("Use for pagination"). Усі запити
#      цього файлу використовують лише задокументовані параметри.
#   2) Семантика HTTP там, де документація мовчить: некоректне значення
#      параметра — помилка клієнта, 4xx; відповідь із розширенням .json і
#      заголовком Accept: application/json має бути у форматі JSON.
# ============================================================================

Feature: Searching the Open Library catalogue
  As a client of the book catalogue
  I want search, pagination and lookup by ISBN to behave as documented
  So that I can build a reliable book search on top of the service

  # --------------------------------------------------------------------------
  # Предмет перевірки: пошук за назвою
  # --------------------------------------------------------------------------

  @search
  Scenario: Searching by title returns books with the requested fields filled in
  # Вимога з документації: fields задає, які поля повернути. Отже, кожен
  # запис у відповіді має містити саме ці поля заповненими.
    When I search the library for books titled "The Hobbit"
    Then the response status code is 200
    And at least one book was found
    And at least one of the found titles contains "Hobbit"
    And every found record has a key and a title
    And the records contain only the requested fields

  @search
  Scenario: Searching for a title that does not exist returns an empty result
  # Та сама вимога з іншого боку: якщо збігів немає, сервіс має відповісти
  # успішно і повернути нуль записів, а не помилку.
    When I search the library for books titled "Zzzqqqxyw Nonexistent Book"
    Then the response status code is 200
    And no books were found

  # --------------------------------------------------------------------------
  # Предмет перевірки: посторінковий вивід
  # --------------------------------------------------------------------------

  @pagination
  Scenario Outline: The catalogue returns the requested page of results
  # Документація: "offset / limit — Use for pagination". Отже, limit задає
  # розмір сторінки, а offset — її початок, і відповідь має це підтвердити
  # полем start.
    When I search the library for books titled "The Hobbit" with limit "<limit>" and offset "<offset>"
    Then the response status code is 200
    And exactly <limit> records are returned
    And the reported offset is <offset>

    Examples:
      | limit | offset |
      | 5     | 0      |
      | 5     | 5      |
      | 10    | 20     |

  @pagination
  Scenario: Consecutive pages do not repeat the same records
  # Якщо offset справді зсуває вікно результатів, друга сторінка не може
  # містити записів першої. Без цієї перевірки сервіс міг би повертати
  # той самий набір і правильне значення start.
    When I search the library for books titled "The Hobbit" with limit "5" and offset "0"
    And I remember the result as the first page
    And I search the library for books titled "The Hobbit" with limit "5" and offset "5"
    Then the response status code is 200
    And the current page contains none of the records of the first page

  @pagination @validation
  Scenario: A negative page size is rejected as a client error
  # Розмір сторінки не може бути від'ємним, тому таке значення — помилка
  # клієнта, 4xx. Сервіс повертає 422 з описом проблеми, що вимогу
  # задовольняє.
    When I search the library for books titled "The Hobbit" with limit "-5" and offset "0"
    Then the response status code is in the client error range

  # --------------------------------------------------------------------------
  # Предмет перевірки: пошук книги за номером ISBN
  # --------------------------------------------------------------------------

  @isbn
  Scenario: A book can be read by its ISBN
    When I request the book with the ISBN "9780140328721"
    Then the response status code is 200
    And the response is in JSON format
    And the found book has a title

  @isbn @defect
  Scenario: A request for an unknown ISBN answers in JSON, not in HTML
  # Вимога: адреса закінчується на .json, а запит надсилає заголовок
  # Accept: application/json — тому відповідь, зокрема й повідомлення про
  # помилку, має бути у форматі JSON. Сервіс натомість повертає 404 з
  # Content-Type: text/html і сторінкою сайту розміром близько 50 кілобайтів.
  # Клієнт не може розібрати таку відповідь і не дізнається причини відмови,
  # а трафік витрачається даремно. Дефект Д6.
    When I request the book with the ISBN "0000000000000"
    Then the response status code is 404
    And the response is in JSON format
