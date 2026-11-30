Feature: List Games

Scenario: Successfully list games page by page
  Given 3 games exist
  When I list the games with page size 2
  Then a page of 2 games should be returned with more games available

Scenario: Fail to list games due to validation errors
  When I list the games with page size 0
  Then a validation error should occur for "PageSize"
