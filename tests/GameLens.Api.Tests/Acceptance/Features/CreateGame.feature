Feature: Create Game

Scenario: Successfully create a game
  Given the following game data
    | Title      |
    | Dark Souls |
  When I create the game
  Then the game should be created
  And the created game details should be returned

Scenario Outline: Fail to create game due to validation errors
  Given the following game data
    | Title   |
    | <Title> |
  When I create the game
  Then a validation error should occur for "<Field>"

Examples:
| Title | Field |
|       | Title |
