Feature: CRUD operations of the restful-booker API
  As a client of the booking service
  I want the documented operations over bookings to work as the contract promises
  So that I can create, read, change and delete bookings safely

  @health
  Scenario: The health check endpoint reports that the service is running
    When I ping the service
    Then the response status code is 201

  @crud @create
  Scenario: Creating a booking returns an identifier and a copy of the stored data
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    When I send the booking to the service
    Then the response status code is 200
    And the response contains a booking identifier
    And the returned booking matches the payload

  @crud @create @read
  Scenario: A created booking can be read back by its identifier
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I request the booking by its identifier
    Then the response status code is 200
    And the returned booking matches the payload

  @crud @read
  Scenario: The list of all bookings contains the newly created booking
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I request the list of all booking identifiers
    Then the response status code is 200
    And the list contains the identifier of the created booking

  @crud @read @filter
  Scenario: Bookings can be filtered by the name of the guest
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    When I search for bookings of the guest "Nazar" "Vykovych"
    Then the response status code is 200
    And the list contains the identifier of the created booking

  @crud @read @filter
  Scenario: Filtering by a name that nobody has returns an empty list
    When I search for bookings of the guest "Qwertyuiop" "Zxcvbnmasd"
    Then the response status code is 200
    And the list of found bookings is empty


  @crud @update
  Scenario: A full update replaces every field of the booking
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


  @crud @update
  Scenario: A partial update changes only the fields that were sent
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

  @crud @delete
  Scenario: A deleted booking is no longer available
    Given a booking payload:
      | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
      | Nazar     | Vykovych | 120        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
    And the booking has been created
    And I am authorised as the administrator
    When I delete the booking
    Then the response status code is 201
    When I request the booking by its identifier
    Then the response status code is 404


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

  @auth
  Scenario: Valid credentials return a token
    When I request a token for "admin" and "password123"
    Then the response status code is 200
    And the response contains a non-empty token

  @auth @defect
  Scenario: A wrong password is answered with an authentication error
    When I request a token for "admin" and "definitely-not-the-password"
    Then the response status code is 401
    And the response contains no token

  @validation @defect
  Scenario: A booking without the mandatory first name is rejected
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
    Given a booking payload:
      | firstname | lastname | totalprice   | depositpaid | checkin   | checkout   | additionalneeds |
      | Nazar     | Vykovych | <totalprice> | true        | <checkin> | <checkout> | Breakfast       |
    When I send the booking to the service
    Then the response status code is in the client error range

    Examples:
      | case                    | totalprice | checkin    | checkout   |
      | negative total price    | -500       | 2026-11-01 | 2026-11-05 |
      | checkout before checkin | 120        | 2026-11-10 | 2026-11-02 |
