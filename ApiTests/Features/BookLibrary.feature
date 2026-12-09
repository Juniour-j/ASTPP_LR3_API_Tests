

Feature: Searching the Open Library catalogue
  As a client of the book catalogue
  I want search, pagination and lookup by ISBN to behave as documented
  So that I can build a reliable book search on top of the service

  @search
  Scenario: Searching by title returns books with the requested fields filled in
    When I search the library for books titled "The Hobbit"
    Then the response status code is 200
    And at least one book was found
    And at least one of the found titles contains "Hobbit"
    And every found record has a key and a title
    And the records contain only the requested fields

  @search
  Scenario: Searching for a title that does not exist returns an empty result
    When I search the library for books titled "Zzzqqqxyw Nonexistent Book"
    Then the response status code is 200
    And no books were found

  @pagination
  Scenario Outline: The catalogue returns the requested page of results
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
    When I search the library for books titled "The Hobbit" with limit "5" and offset "0"
    And I remember the result as the first page
    And I search the library for books titled "The Hobbit" with limit "5" and offset "5"
    Then the response status code is 200
    And the current page contains none of the records of the first page

  @pagination @validation
  Scenario: A negative page size is rejected as a client error
    When I search the library for books titled "The Hobbit" with limit "-5" and offset "0"
    Then the response status code is in the client error range


  @isbn
  Scenario: A book can be read by its ISBN
    When I request the book with the ISBN "9780140328721"
    Then the response status code is 200
    And the response is in JSON format
    And the found book has a title

  @isbn
  Scenario: A request for an unknown ISBN is answered with 404 Not Found
  # Вимога RFC 9110, розділ 15.5.5 але тут все гуд
    When I request the book with the ISBN "0000000000000"
    Then the response status code is 404
