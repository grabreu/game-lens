Feature: List Games

Scenario: Successfully list games page by page
  Given 3 games exist
  When I list the games with page size 2
  Then a page of 2 games should be returned with more games available

Scenario: Successfully get the next page of games
  Given 3 games exist
  When I list the games with page size 2
  And I list the next page
  Then the next page of games should be returned

Scenario: Fail to list games due to validation errors
  When I list the games with page size 0
  Then a validation error should occur for "PageSize"

Scenario Outline: Fail to list games due to an invalid cursor
  When I list the games with cursor "<Cursor>"
  Then a validation error should occur for "Cursor"

Examples:
| Cursor              |
| not a valid cursor! |
| Z2FyYmFnZQ          |
| _w                  |
