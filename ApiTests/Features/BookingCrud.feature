# ============================================================================
#  Завдання 1 ЛР3: тестування CRUD-операцій API restful-booker
#
#  ДЖЕРЕЛО ОЧІКУВАНИХ РЕЗУЛЬТАТІВ
#  Кожне очікування в цьому файлі взято з вимоги, а не з того, як сервіс
#  поводиться зараз. Вимоги брали з трьох джерел, у такому порядку:
#
#   1) Власна документація сервісу (apidoc/index.html). Вона є контрактом:
#      там прямо вказані коди відповідей і типи полів. Саме тому сценарій
#      створення очікує 200, а не 201, і сценарій видалення очікує 201,
#      а не 204: документація описує саме такі коди. Ці коди розходяться
#      з рекомендаціями RFC 9110 (створення ресурсу — 201, успішне
#      видалення без тіла — 204), але контракт сильніший за рекомендацію,
#      тому тест слідує документації. Саме розходження зафіксовано у звіті
#      як зауваження до документації, а не як дефект реалізації.
#
#   2) Семантика HTTP (RFC 9110) там, де документація мовчить. Документація
#      не описує, що буде при неправильному паролі або при некоректному
#      тілі запиту, тому очікування беруться зі стандарту.
#
#   3) Загальні вимоги предметної області — для правил, яких немає ні в
#      документації, ні у стандарті: ціна бронювання не може бути
#      від'ємною, виїзд не може бути раніше заїзду.
#
#  Сценарії згруповані за предметом перевірки (створення, читання, зміна,
#  видалення, захист, авторизація, перевірка вхідних даних), а не за тим,
#  зелені вони чи червоні. Тег @defect — це позначка стану, а не спосіб
#  групування: він означає, що сценарій червоний через дефект сервісу.
# ============================================================================

Feature: CRUD operations of the restful-booker API
  As a client of the booking service
  I want the documented operations over bookings to work as the contract promises
  So that I can create, read, change and delete bookings safely

  # --------------------------------------------------------------------------
  # Предмет перевірки: доступність сервісу
  # --------------------------------------------------------------------------

  @health
  Scenario: The health check endpoint reports that the service is running
  # Документація: "Ping - HealthCheck", Response: HTTP/1.1 201 Created.
  # Код 201 для GET суперечить RFC 9110, але він задокументований,
  # тому очікуємо саме його. Зауваження винесено у звіт.
    When I ping the service
    Then the response status code is 201

  # --------------------------------------------------------------------------
  # Предмет перевірки: створення бронювання
  # --------------------------------------------------------------------------

  @crud @create
  Scenario: Creating a booking returns an identifier and a copy of the stored data
  # Документація CreateBooking: Success 200, тіло містить bookingid і booking.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    When I send the booking to the service
    Then the response status code is 200
    And the response contains a booking identifier
    And the returned booking matches the payload

  @crud @create @read
  Scenario: A created booking can be read back by its identifier
  # Документація GetBooking: Success 200 з усіма полями бронювання.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I request the booking by its identifier
    Then the response status code is 200
    And the returned booking matches the payload

  # --------------------------------------------------------------------------
  # Предмет перевірки: читання та пошук
  # --------------------------------------------------------------------------

  @crud @read
  Scenario: The list of all bookings contains the newly created booking
  # Документація GetBookingIds: Success 200, масив об'єктів з полем bookingid.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I request the list of all booking identifiers
    Then the response status code is 200
    And the list contains the identifier of the created booking

  @crud @read @filter
  Scenario: Bookings can be filtered by the name of the guest
  # Документація GetBookingIds: необов'язкові параметри firstname і lastname
  # повертають підмножину бронювань із вказаним іменем.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I search for bookings of the guest "Nazar" "Vykovych"
    Then the response status code is 200
    And the list contains the identifier of the created booking

  @crud @read @filter
  Scenario: Filtering by a name that nobody has returns an empty list
  # Та сама вимога з іншого боку: якщо збігів немає, підмножина порожня.
    When I search for bookings of the guest "Qwertyuiop" "Zxcvbnmasd"
    Then the response status code is 200
    And the list of found bookings is empty

  # --------------------------------------------------------------------------
  # Предмет перевірки: повна заміна бронювання
  # --------------------------------------------------------------------------

  @crud @update
  Scenario: A full update replaces every field of the booking
  # Документація UpdateBooking: Success 200, у тілі — оновлене бронювання.
  # Перевіряємо не лише відповідь, а й повторне читання: відповідь могла б
  # показати нові дані, не зберігши їх.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    And I am authorised as the administrator
    When I replace the booking with:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Ostap     | Shevchuk | 450        | false       | 2026-12-10 | 2026-12-20 | Late check-in   |
    Then the response status code is 200
    And the returned booking matches the replacement
    And reading the booking again returns the replacement

  # --------------------------------------------------------------------------
  # Предмет перевірки: часткова зміна бронювання
  # --------------------------------------------------------------------------

  @crud @update
  Scenario: A partial update changes only the fields that were sent
  # Документація PartialUpdateBooking: усі поля тіла необов'язкові.
  # Отже, поля, яких у запиті не було, мають залишитися без змін.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    And I am authorised as the administrator
    When I change only the following fields of the booking:
      | field     | value   |
      | firstname | Patched |
    Then the response status code is 200
    And the returned booking field "firstname" is "Patched"
    And the returned booking keeps the other fields of the payload

  # --------------------------------------------------------------------------
  # Предмет перевірки: видалення бронювання
  # --------------------------------------------------------------------------

  @crud @delete
  Scenario: A deleted booking is no longer available
  # Документація DeleteBooking: Response HTTP/1.1 201 Created.
  # Код 201 на видалення суперечить RFC 9110, але задокументований.
  # Відсутність ресурсу після видалення — вимога зі семантики HTTP: 404.
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    And I am authorised as the administrator
    When I delete the booking
    Then the response status code is 201
    When I request the booking by its identifier
    Then the response status code is 404

  # --------------------------------------------------------------------------
  # Предмет перевірки: захист операцій зміни та видалення
  #
  # Документація не вказує код відмови, тому сценарії перевіряють саму
  # вимогу: операція має бути відхилена як помилка клієнта, а дані —
  # залишитися незмінними. Конкретний код сервіс повертає 403; за RFC 9110
  # на відсутні облікові дані правильніше 401. Це зауваження у звіті,
  # а не дефект, бо документація коду не обіцяла.
  # --------------------------------------------------------------------------

  @security
  Scenario: Replacing a booking without a token is rejected and changes nothing
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I try to replace the booking without a token with:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Hacked    | Hacked   | 1          | false       | 2020-01-01 | 2020-01-02 | None            |
    Then the response status code is in the client error range
    And reading the booking again returns the original payload

  @security
  Scenario: Deleting a booking without a token is rejected and the booking survives
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I try to delete the booking without a token
    Then the response status code is in the client error range
    And reading the booking again returns the original payload

  # --------------------------------------------------------------------------
  # Предмет перевірки: авторизація
  # --------------------------------------------------------------------------

  @auth
  Scenario: Valid credentials return a token
  # Документація CreateToken: Success 200, поле token.
    When I request a token for "admin" and "password123"
    Then the response status code is 200
    And the response contains a non-empty token

  @auth @defect
  Scenario: A wrong password is answered with an authentication error
  # Джерело вимоги подвійне.
  #  1) Документація: єдина описана відповідь — 200 з полем token. Отже,
  #     код 200 зобов'язує сервіс віддати токен.
  #  2) RFC 9110, 15.5.2: запит без дійсних облікових даних — 401.
  # Сервіс натомість повертає 200 з {"reason":"Bad credentials"}, тобто
  # код успіху без обіцяного токена. Клієнт, який перевіряє лише код,
  # вважатиме, що вхід удався. Дефект Д1.
    When I request a token for "admin" and "definitely-not-the-password"
    Then the response status code is 401
    And the response contains no token

  # --------------------------------------------------------------------------
  # Предмет перевірки: перевірка вхідних даних
  #
  # Усі сценарії цієї групи очікують код із діапазону 4xx. Вимога
  # формулюється як «некоректні дані мають бути відхилені з вини клієнта»,
  # і саме це означає клас 4xx. Точніший код документація не обіцяє, тому
  # тест його і не вимагає — щоб не вимагати більше за вимогу.
  # --------------------------------------------------------------------------

  @validation @defect
  Scenario: A booking without the mandatory first name is rejected
  # Документація CreateBooking перелічує firstname серед полів тіла і не
  # позначає його як optional — на відміну від PartialUpdateBooking, де
  # optional стоїть у кожного поля. Отже, поле обов'язкове, і запит без
  # нього — помилка клієнта: 400. Сервіс повертає 500, тобто повідомляє
  # про власну поломку замість помилки у запиті. Дефект Д2.
    Given the raw booking body:
      """
      {
        "lastname": "Vykovych",
        "totalprice": 120,
        "depositpaid": true,
        "bookingdates": { "checkin": "2026-11-01", "checkout": "2026-11-05" },
        "additionalneeds": "Breakfast"
      }
      """
    When I send the raw booking body to the service
    Then the response status code is in the client error range

  @validation @defect
  Scenario: A booking with a text value instead of the total price is rejected
  # Документація CreateBooking: тип totalprice — Number. Рядок "abc" цьому
  # типу не відповідає, тому запит має бути відхилений. Сервіс натомість
  # повертає 200 і зберігає totalprice як null, хоча в документованій
  # успішній відповіді це поле має тип Number. Дефект Д3.
    Given the raw booking body:
      """
      {
        "firstname": "Nazar",
        "lastname": "Vykovych",
        "totalprice": "abc",
        "depositpaid": true,
        "bookingdates": { "checkin": "2026-11-01", "checkout": "2026-11-05" },
        "additionalneeds": "Breakfast"
      }
      """
    When I send the raw booking body to the service
    Then the response status code is in the client error range

  @validation @defect
  Scenario Outline: A booking with impossible values is rejected: <case>
  # Джерело вимоги — предметна область готельного бронювання:
  #  * ціна за проживання не може бути від'ємною, бо тоді готель мав би
  #    заплатити гостю;
  #  * виїзд не може бути раніше заїзду, бо такого проміжку не існує.
  # Сервіс приймає обидва варіанти з кодом 200 і зберігає їх.
  # Дефекти Д4 і Д5.
    Given a booking payload:
      | firstname | lastname | totalprice   | depositpaid | checkin   | checkout   | additionalneeds |
      | Nazar     | Vykovych | <totalprice> | true        | <checkin> | <checkout> | Breakfast       |
    When I send the booking to the service
    Then the response status code is in the client error range

    Examples:
      | case                    | totalprice | checkin    | checkout   |
      | negative total price    | -500       | 2026-11-01 | 2026-11-05 |
      | checkout before checkin | 120        | 2026-11-10 | 2026-11-02 |
