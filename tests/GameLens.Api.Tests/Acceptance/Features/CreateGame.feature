Feature: Create Game

Scenario: Successfully create a game
  Given the following game data
    | Title      | Description                                     | Genres               | Platforms | Year |
    | Dark Souls | Challenging action RPG set in a decaying world. | action rpg, soulslike | pc, ps4   | 2011 |
  When I create the game
  Then the game should be created
  And the created game details should be returned

Scenario Outline: Fail to create game due to validation errors
  Given the following game data
    | Title   | Description   | Genres   | Platforms   | Year   |
    | <Title> | <Description> | <Genres> | <Platforms> | <Year> |
  When I create the game
  Then a validation error should occur for "<Field>"

Examples:
| Title      | Description        | Genres     | Platforms | Year | Field       |
|            | An action RPG.     | action rpg | pc        | 2011 | Title       |
| Dark Souls |                    | action rpg | pc        | 2011 | Description |
| Dark Souls | An action RPG.     |            | pc        | 2011 | Genres      |
| Dark Souls | An action RPG.     | action rpg |           | 2011 | Platforms   |
| Dark Souls | An action RPG.     | action rpg | pc        |      | Year        |
